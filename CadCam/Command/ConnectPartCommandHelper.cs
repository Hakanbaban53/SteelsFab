using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class ConnectPartCommandHelper
{
	[CompilerGenerated]
	private sealed class Class1919
	{
		public WPFCamCanvas camCanvas;
	}

	[CompilerGenerated]
	private sealed class Class1920
	{
		public Class1919 class1919_0;

		public ConnectedPartInfo connectedPartInfo_0;

		public void method_0()
		{
			class1919_0.camCanvas.PartsCollection.Add(connectedPartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1921
	{
		public List<UnitPoint> list_0;

		public LineParameter lineParam;

		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(lineParam.StartPoint, unitPoint_1);
		}

		public double method_1(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_0, unitPoint_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class1922
	{
		public Class1921 class1921_0;

		public List<UnitPoint> list_0;

		public void method_0(int int_0)
		{
			UnitPoint unitPoint_ = UnitPoint.Empty;
			LineHelper.LinesIntersect(list_0[int_0], list_0[int_0 + 1], class1921_0.lineParam.StartPoint, class1921_0.lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
			if (!unitPoint_.IsEmpty)
			{
				class1921_0.list_0.Add(unitPoint_);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1923
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id.Equals(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1924
	{
		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public bool method_0(IDrawObject idrawObject_2)
		{
			return idrawObject_2.Id.Equals(idrawObject_0.Id);
		}

		public bool method_1(IDrawObject idrawObject_2)
		{
			return idrawObject_2.Id.Equals(idrawObject_1.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1925
	{
		private sealed class Class1926
		{
			public Class1925 class1925_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.Id.Equals(idrawObject_0.Id);
			}
		}

		private sealed class Class1927
		{
			public Class1925 class1925_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.Id.Equals(idrawObject_0.Id);
			}
		}

		public ConnectionData connectionData_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return connectionData_0.ShapeData1.ListOfRemovedObjects.Any((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id));
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return connectionData_0.ShapeData2.ListOfRemovedObjects.Any((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id));
		}
	}

	[CompilerGenerated]
	private sealed class Class1928
	{
		public Class1925 class1925_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id.Equals(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1929
	{
		public Class1925 class1925_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id.Equals(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1930
	{
		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance);
		}
	}

	[CompilerGenerated]
	private sealed class Class1931
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id.Equals(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1932
	{
		public List<IShapeParameter> shapeParameters;

		public void method_0(IDrawObject idrawObject_0)
		{
			shapeParameters.Add(idrawObject_0.ShapeParam);
		}
	}

	[CompilerGenerated]
	private sealed class Class1933
	{
		public List<IShapeParameter> shapeParameters;

		public void method_0(IDrawObject idrawObject_0)
		{
			shapeParameters.Add(idrawObject_0.ShapeParam);
		}
	}

	[CompilerGenerated]
	private sealed class Class1934
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return object.Equals(ipartInfo_0.Data, camshapeTool_0.Data);
		}
	}

	[CompilerGenerated]
	private sealed class Class1935
	{
		public double double_0;

		public List<CAMShapeTool> parts;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<LineTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			parts.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_3(LineTool lineTool_0)
		{
			list_0.Add(lineTool_0.Clone() as LineTool);
		}

		public void method_4(LineTool lineTool_0)
		{
			lineTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_5(LineTool lineTool_0)
		{
			lineTool_0.Move(unitPoint_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class1936
	{
		public double double_0;

		public List<CAMShapeTool> list_0;

		public List<IDrawObject> list_1;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		private static Func<IDrawObject, bool> func_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop));
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_3(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_1);
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
		}
	}

	[CompilerGenerated]
	private sealed class Class1937
	{
		public double double_0;

		public List<CAMShapeTool> list_0;

		public List<IDrawObject> list_1;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		private static Func<IDrawObject, bool> func_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop));
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_3(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_1);
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
		}
	}

	[CompilerGenerated]
	private sealed class Class1938
	{
		private sealed class Class1939
		{
			public Class1938 class1938_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1 == idrawObject_0;
			}
		}

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<IDrawObject> list_0;

		public CAMShapeTool camshapeTool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_1);
		}

		public bool method_2(IDrawObject idrawObject_0)
		{
			return list_0.Any((IDrawObject drawObject) => drawObject == idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1940
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public CAMShapeTool camshapeTool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class1941
	{
		public double double_0;

		public WPFCommonCanvas camCanvas;

		public void method_0()
		{
			double_0 = camCanvas.CoOrdinateSys.GetHitWidth();
		}
	}

	[CompilerGenerated]
	private sealed class Class1942
	{
		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public CAMShapeTool camshapeTool_2;

		public void method_0(CAMShapeTool camshapeTool_3)
		{
			camshapeTool_3.CommoncutGroupId = camshapeTool_0.CommoncutGroupId;
		}

		public bool method_1(CAMShapeTool camshapeTool_3)
		{
			if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
			{
				if (camshapeTool_3.CommoncutGroupId != camshapeTool_1.CommoncutGroupId)
				{
					return camshapeTool_3.CommoncutGroupId == camshapeTool_2.CommoncutGroupId;
				}
				return true;
			}
			return false;
		}
	}

	private double double_0 = Configuration.GetConfiguration().ConnectPartOffset;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_3;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_5;

	[CompilerGenerated]
	private static Func<LineTool, IDrawObject> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<LineTool, IDrawObject> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[LocalizedDisplayName("CONNECT_WIDTH")]
	[LocalizedDescription("CONNECTION_LINE_WIDTH")]
	public double ConnectWidth
	{
		get
		{
			return double_0;
		}
		set
		{
			double_0 = ((value <= 0.0) ? Configuration.GetConfiguration().ConnectPartOffset : value);
		}
	}

	public static double GetLineOffset(WPFCommonCanvas wpfcommonCanvas_0, NestingTaskContext nestingTaskContext_0 = null)
	{
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.ConnectPartManually, new ConnectPartCommandHelper());
		if (!frmPropertyGridDialog.ShowModal())
		{
			return -1.0;
		}
		ConnectPartCommandHelper connectPartCommandHelper = (ConnectPartCommandHelper)frmPropertyGridDialog.GetModifiedData();
		if (connectPartCommandHelper == null)
		{
			return -1.0;
		}
		double connectWidth = connectPartCommandHelper.ConnectWidth;
		wpfcommonCanvas_0.ConfigurationSettings.ConnectPartOffset = connectWidth;
		Configuration.Save(wpfcommonCanvas_0.ConfigurationSettings);
		Configuration.ReadAndUpdateLastJobConfig();
		return connectWidth;
	}

	public static void ConnectPartManually_OnPartConnected(WPFCamCanvas wpfcamCanvas_0, PartConnectionEventArgs partConnectionEventArgs_0)
	{
		if (partConnectionEventArgs_0 == null || partConnectionEventArgs_0.ConnectedShape == null || partConnectionEventArgs_0.PartData == null || partConnectionEventArgs_0.PartData.Count == 0)
		{
			return;
		}
		if (partConnectionEventArgs_0.IsNewPart)
		{
			CAMShapeTool camshapeTool_ = partConnectionEventArgs_0.ConnectedShape.Clone() as CAMShapeTool;
			ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_, partConnectionEventArgs_0.RealShapesToConnect, partConnectionEventArgs_0.ConnectingLines, wpfcamCanvas_0);
			connectedPartInfo_0.NestedParts = 1;
			wpfcamCanvas_0.Dispatcher.EnsureUIThread(() =>
			{
				wpfcamCanvas_0.PartsCollection.Add(connectedPartInfo_0);
			});
		}
		else
		{
			int num = wpfcamCanvas_0.PartsCollection.Count - 1;
			while (num >= 0)
			{
				if (!(wpfcamCanvas_0.PartsCollection[num] is ConnectedPartInfo connectedPartInfo))
				{
					num--;
					continue;
				}
				ConnectedPartInfo connectedPartInfo2 = connectedPartInfo;
				connectedPartInfo2.UpdateTotalPartsQuantity();
				break;
			}
		}
		double connectPartOffset = wpfcamCanvas_0.ConfigurationSettings.ConnectPartOffset;
		ConnectPartsManuallyCommand connectPartsManuallyCommand = new ConnectPartsManuallyCommand();
		connectPartsManuallyCommand.LineOffset = connectPartOffset;
		connectPartsManuallyCommand.CurrentCanvas = wpfcamCanvas_0;
		connectPartsManuallyCommand.CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1;
		ConnectPartsManuallyCommand connectPartsManuallyCommand2 = connectPartsManuallyCommand;
		wpfcamCanvas_0.SetCommand(connectPartsManuallyCommand2);
		connectPartsManuallyCommand2.Execute();
	}

	public static LineParameter GetLineToConnect(IDrawObject drawObject1, IDrawObject drawObject2, LineParameter lineParameter, UnitPoint pointOnShape1, UnitPoint pointOnShape2, ref double offsetValue)
	{
		UnitPoint intersectionPoint = UnitPoint.Empty;
		UnitPoint intersectionPoint2 = UnitPoint.Empty;
		if (!GetIntersectingPoint(drawObject1, lineParameter, pointOnShape1, ref intersectionPoint) || !GetIntersectingPoint(drawObject2, lineParameter, pointOnShape2, ref intersectionPoint2))
		{
			intersectionPoint = pointOnShape1;
			intersectionPoint2 = pointOnShape2;
		}
		return new LineParameter(intersectionPoint, intersectionPoint2);
	}

	public static bool GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam, UnitPoint clickedPoint, ref UnitPoint intersectionPoint)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		LightLineParameter lightLineParameter = new LightLineParameter(lineParam.StartPoint, lineParam.EndPoint);
		switch (drawObject.ObjectType)
		{
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
			UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, bool_0: false, bool_1: true);
			if (!(unitPoint3 == UnitPoint.Empty))
			{
				list_0.Add(unitPoint3);
			}
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
			int num3 = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref double_, ref double_2, ref double_3, ref double_4);
			if (num3 > 0)
			{
				list_0.Add(new UnitPoint(double_, double_2));
				list_0.Add(new UnitPoint(double_3, double_4));
			}
			break;
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Curve:
		{
			LightCurveParameter curve;
			if (drawObject.ObjectType == CommonEnums.eShape.Arc)
			{
				curve = (drawObject as ArcTool).ArcParam.GetLightCurveParameter();
			}
			else
			{
				CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
				curve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
			}
			UnitPoint iP = UnitPoint.Empty;
			UnitPoint iP2 = UnitPoint.Empty;
			double num = LineHelper.LineAngleR(lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, 0.0);
			UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, 10000.0, bool_0: false);
			UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, 10000.0, bool_0: false);
			LightLineParameter line = new LightLineParameter(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole);
			int num2 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
			if (num2 > 0)
			{
				list_0.Add(iP);
				list_0.Add(iP2);
			}
			break;
		}
		case CommonEnums.eShape.Ellipse:
		{
			EllipseTool ellipseTool_ = drawObject as EllipseTool;
			List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(ellipseTool_, LineTool.GetLine(lineParam), bool_0: true, bool_1: true);
			if (intersectionPoint2.Count > 0)
			{
				UnitPoint item = intersectionPoint2.OrderBy((UnitPoint unitPoint_1) => PointHelper.Distance(lineParam.StartPoint, unitPoint_1)).First();
				list_0.Add(item);
			}
			break;
		}
		case CommonEnums.eShape.PolyLine:
		{
			PolyLineTool polyLineTool = drawObject as PolyLineTool;
			List<UnitPoint> list_1 = polyLineTool.PolyLineParam.PolylinePoints;
			Parallel.For(0, list_1.Count - 1, (int int_0) =>
			{
				UnitPoint unitPoint_ = UnitPoint.Empty;
				LineHelper.LinesIntersect(list_1[int_0], list_1[int_0 + 1], lineParam.StartPoint, lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
				if (!unitPoint_.IsEmpty)
				{
					list_0.Add(unitPoint_);
				}
			});
			break;
		}
		}
		if (list_0.Count == 1)
		{
			intersectionPoint = list_0.First();
			return true;
		}
		if (list_0.Count > 1)
		{
			intersectionPoint = list_0.OrderBy((UnitPoint unitPoint_1) => PointHelper.Distance(clickedPoint, unitPoint_1)).First();
			return true;
		}
		return false;
	}

	public static List<IDrawObject> UpdateShape(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		return smethod_0(closeShapeTool_0, idrawObject_0, lineTool_0, lineTool_1, 0.01);
	}

	public static List<IDrawObject> DividePolyline(PolyLineTool polyLineTool_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		for (int i = 0; i < polylinePoints.Count - 1; i++)
		{
			if (!LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.StartPoint, 0.001))
			{
				if (LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.EndPoint, 0.001))
				{
					flag2 = true;
					num = i;
					break;
				}
				continue;
			}
			flag = true;
			num = i;
			break;
		}
		bool flag3 = false;
		bool flag4 = false;
		int num2 = -1;
		for (int j = 0; j < polylinePoints.Count - 1; j++)
		{
			if (!LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.StartPoint, 0.001))
			{
				if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.EndPoint, 0.001))
				{
					flag4 = true;
					num2 = j;
					break;
				}
				continue;
			}
			flag3 = true;
			num2 = j;
			break;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		if ((flag || flag2) && (flag3 || flag4))
		{
			List<UnitPoint> list2 = new List<UnitPoint>();
			List<UnitPoint> list3 = new List<UnitPoint>();
			if (num < num2)
			{
				list2.AddRange(polylinePoints.Take(num));
				list3.AddRange(polylinePoints.Skip(num2 + 1));
				if (list2.Count > 0)
				{
					list2.Add(flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
					IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
					list.Add(item);
				}
				if (list3.Count > 0)
				{
					list3.Insert(0, flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
					IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
					list.Add(item2);
				}
				return list;
			}
			list2.AddRange(polylinePoints.Take(num2));
			list3.AddRange(polylinePoints.Skip(num + 1));
			if (list2.Count > 0)
			{
				list2.Add(flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
				IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
				list.Add(item3);
			}
			if (list3.Count > 0)
			{
				list3.Insert(0, flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
				IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
				list.Add(item4);
			}
		}
		return list;
	}

	public static List<IDrawObject> DivideEllipse(EllipseTool ellipseTool_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		double num = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_0.LineParam.StartPoint);
		double num2 = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_1.LineParam.EndPoint);
		UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
		UnitPoint endPoint = lineTool_1.LineParam.EndPoint;
		List<UnitPoint> list = new List<UnitPoint>();
		if (num > num2)
		{
			if (num - num2 > 90.0)
			{
				for (double num3 = 5.0 - num2 % 5.0 + num2; num3 < num; num3 += 5.0)
				{
					UnitPoint pointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num3);
					list.Add(pointOnEllipse);
				}
				list.Insert(0, endPoint);
				list.Add(startPoint);
			}
			else
			{
				double num4 = num2 + 360.0;
				for (double num5 = 5.0 - num % 5.0 + num; num5 < num4; num5 += 5.0)
				{
					UnitPoint pointOnEllipse2 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num5);
					list.Add(pointOnEllipse2);
				}
				list.Insert(0, startPoint);
				list.Add(endPoint);
			}
		}
		else if (num2 - num > 90.0)
		{
			for (double num6 = 5.0 - num % 5.0 + num; num6 < num2; num6 += 5.0)
			{
				UnitPoint pointOnEllipse3 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num6);
				list.Add(pointOnEllipse3);
			}
			list.Insert(0, startPoint);
			list.Add(endPoint);
		}
		else
		{
			double num7 = num + 360.0;
			for (double num8 = 5.0 - num2 % 5.0 + num2; num8 < num7; num8 += 5.0)
			{
				UnitPoint pointOnEllipse4 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num8);
				list.Add(pointOnEllipse4);
			}
			list.Insert(0, endPoint);
			list.Add(startPoint);
		}
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list));
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(item);
		return list2;
	}

	public static List<IDrawObject> DivideCircle(CircleTool circleTool_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		CircleParameter circleParam = circleTool_0.CircleParam;
		double startAngle = LineHelper.LineAngle(circleParam.CenterPoint, lineTool_1.LineParam.EndPoint);
		double endAngle = LineHelper.LineAngle(circleParam.CenterPoint, lineTool_0.LineParam.StartPoint);
		CurveParameter curveParameter = new CurveParameter(circleParam.CenterPoint, circleParam.Radius, startAngle, endAngle);
		curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter));
		return list;
	}

	public static List<IDrawObject> DivideCurve(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		CurveParameter curveParam = curveTool_0.CurveParam;
		if (curveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
		{
			double endAngle = curveParam.EndAngle;
			double startAngle = LineHelper.LineAngle(curveParam.CenterPoint, lineTool_0.LineParam.StartPoint);
			CurveParameter shapeParam = new CurveParameter(curveParam.CenterPoint, curveParam.Radius, startAngle, endAngle);
			endAngle = LineHelper.LineAngle(curveParam.CenterPoint, lineTool_1.LineParam.EndPoint);
			startAngle = curveParam.StartAngle;
			CurveParameter shapeParam2 = new CurveParameter(curveParam.CenterPoint, curveParam.Radius, startAngle, endAngle);
			IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam);
			IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2);
			list.Add(item);
			list.Add(item2);
			return list;
		}
		double startAngle2 = curveParam.StartAngle;
		double endAngle2 = LineHelper.LineAngle(curveParam.CenterPoint, lineTool_0.LineParam.StartPoint);
		CurveParameter shapeParam3 = new CurveParameter(curveParam.CenterPoint, curveParam.Radius, startAngle2, endAngle2);
		startAngle2 = LineHelper.LineAngle(curveParam.CenterPoint, lineTool_1.LineParam.EndPoint);
		endAngle2 = curveParam.EndAngle;
		CurveParameter shapeParam4 = new CurveParameter(curveParam.CenterPoint, curveParam.Radius, startAngle2, endAngle2);
		IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam3);
		IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4);
		list.Add(item3);
		list.Add(item4);
		return list;
	}

	public static List<IDrawObject> DivideArc(ArcTool arcTool_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		ArcParameter arcParam = arcTool_0.ArcParam;
		if (arcParam.Direction == CommonEnums.eArc3PDirection.kCCW)
		{
			double endAngle = arcParam.EndAngle;
			double startAngle = LineHelper.LineAngle(arcParam.CenterPoint, lineTool_0.LineParam.StartPoint);
			CurveParameter curveParameter = new CurveParameter(arcParam.CenterPoint, arcParam.Radius, startAngle, endAngle);
			curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
			endAngle = LineHelper.LineAngle(arcParam.CenterPoint, lineTool_1.LineParam.EndPoint);
			startAngle = arcParam.StartAngle;
			CurveParameter curveParameter2 = new CurveParameter(arcParam.CenterPoint, arcParam.Radius, startAngle, endAngle);
			curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
			if (curveParameter.IsAngleOnCurve(curveParameter2.StartAngle, 0.01) && curveParameter2.IsAngleOnCurve(curveParameter.EndAngle, 0.01))
			{
				double endAngle2 = curveParameter.EndAngle;
				curveParameter = new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter2.EndAngle);
				curveParameter2 = new CurveParameter(curveParameter2.CenterPoint, curveParameter2.Radius, endAngle2, curveParameter2.EndAngle);
			}
			else if (curveParameter.IsAngleOnCurve(curveParameter2.EndAngle, 0.01) && curveParameter2.IsAngleOnCurve(curveParameter.StartAngle, 0.01))
			{
				double startAngle2 = curveParameter.StartAngle;
				curveParameter = new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter2.EndAngle, curveParameter.EndAngle);
				curveParameter2 = new CurveParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, startAngle2);
			}
			else if (curveParameter.IsAngleOnCurve(curveParameter2.EndAngle, 0.01) && curveParameter2.IsAngleOnCurve(curveParameter.EndAngle, 0.01))
			{
				double endAngle3 = curveParameter.EndAngle;
				curveParameter = new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter2.EndAngle);
				curveParameter2 = new CurveParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, endAngle3);
			}
			else if (curveParameter.IsAngleOnCurve(curveParameter2.StartAngle, 0.01) && curveParameter2.IsAngleOnCurve(curveParameter.StartAngle, 0.01))
			{
				double startAngle3 = curveParameter.StartAngle;
				curveParameter = new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter2.StartAngle, curveParameter.EndAngle);
				curveParameter2 = new CurveParameter(curveParameter2.CenterPoint, curveParameter2.Radius, startAngle3, curveParameter2.EndAngle);
			}
			curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
			curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
			IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
			IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
			list.Add(item);
			list.Add(item2);
			return list;
		}
		double startAngle4 = arcParam.StartAngle;
		double endAngle4 = LineHelper.LineAngle(arcParam.CenterPoint, lineTool_0.LineParam.StartPoint);
		CurveParameter curveParameter3 = new CurveParameter(arcParam.CenterPoint, arcParam.Radius, startAngle4, endAngle4);
		curveParameter3.Direction = CommonEnums.eArc3PDirection.kCW;
		startAngle4 = LineHelper.LineAngle(arcParam.CenterPoint, lineTool_1.LineParam.EndPoint);
		endAngle4 = arcParam.EndAngle;
		CurveParameter curveParameter4 = new CurveParameter(arcParam.CenterPoint, arcParam.Radius, startAngle4, endAngle4);
		curveParameter4.Direction = CommonEnums.eArc3PDirection.kCW;
		IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3);
		IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
		list.Add(item3);
		list.Add(item4);
		return list;
	}

	public static List<IDrawObject> DivideLine(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2)
	{
		double num = PointHelper.Distance(lineTool_0.LineParam.StartPoint, lineTool_1.LineParam.StartPoint);
		double num2 = PointHelper.Distance(lineTool_0.LineParam.StartPoint, lineTool_2.LineParam.EndPoint);
		UnitPoint p;
		UnitPoint p2;
		if (num < num2)
		{
			p = lineTool_1.LineParam.StartPoint;
			p2 = lineTool_2.LineParam.EndPoint;
		}
		else
		{
			p = lineTool_2.LineParam.EndPoint;
			p2 = lineTool_1.LineParam.StartPoint;
		}
		LineParameter shapeParam = new LineParameter(lineTool_0.LineParam.StartPoint, p);
		LineParameter shapeParam2 = new LineParameter(p2, lineTool_0.LineParam.EndPoint);
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<IDrawObject> smethod_0(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		List<IDrawObject> collection = new List<IDrawObject>();
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			collection = smethod_5(idrawObject_0 as CurveTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Line:
			collection = smethod_11(idrawObject_0 as LineTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Circle:
			collection = smethod_4(idrawObject_0 as CircleTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Arc:
			collection = smethod_8(idrawObject_0 as ArcTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Ellipse:
			collection = smethod_3(idrawObject_0 as EllipseTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.PolyLine:
			collection = smethod_2(idrawObject_0 as PolyLineTool, lineTool_0, lineTool_1, double_1);
			break;
		}
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
		int index = list.IndexOf(idrawObject_0);
		list.RemoveAt(index);
		list.AddRange(collection);
		return list;
	}

	public static List<IDrawObject> UpdateShapeV2(List<IDrawObject> list_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, ref ConnectionData connectionData_0)
	{
		List<IDrawObject> collection = new List<IDrawObject>();
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			collection = smethod_5(idrawObject_0 as CurveTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Line:
			collection = smethod_12(idrawObject_0 as LineTool, lineTool_0, lineTool_1, double_1, ref connectionData_0);
			break;
		case CommonEnums.eShape.Circle:
			collection = smethod_4(idrawObject_0 as CircleTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Arc:
			collection = smethod_8(idrawObject_0 as ArcTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Ellipse:
			collection = smethod_3(idrawObject_0 as EllipseTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.PolyLine:
			collection = smethod_2(idrawObject_0 as PolyLineTool, lineTool_0, lineTool_1, double_1);
			break;
		}
		List<IDrawObject> list = list_0.ToList();
		int index = list.FindIndex((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id));
		list.RemoveAt(index);
		list.AddRange(collection);
		return list;
	}

	public static List<IDrawObject> UpdateCloseShape(List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LineTool lineTool_0, LineTool lineTool_1, double double_1, UnitPoint unitPoint_0, ICanvas icanvas_0, bool bool_0, ref ConnectionData connectionData_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (idrawObject_1 != null)
		{
			int num = list_0.FindIndex((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id));
			int num2 = list_0.FindIndex((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_1.Id));
			List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_0, num, num2);
			List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_0, num2, num);
			Tuple<List<IDrawObject>, List<IDrawObject>> tuple = UpdateEffectiveObjects(list_0, idrawObject_0, idrawObject_1, lineTool_0, lineTool_1, double_1, objectsBetweenIndexes, objectsBetweenIndexes2, out var unitPoint_1, out var unitPoint_2, ref connectionData_0);
			List<IDrawObject> list2 = new List<IDrawObject>(tuple.Item1);
			List<IDrawObject> list3 = new List<IDrawObject>(tuple.Item2);
			if (list2.Any() && list3.Any())
			{
				bool flag = false;
				bool flag2 = false;
				foreach (IDrawObject item in list2)
				{
					if (ShapeHelper.smethod_105(item, unitPoint_0, CommonConstants.MeetTolerance))
					{
						flag = true;
						break;
					}
				}
				foreach (IDrawObject item2 in list3)
				{
					if (ShapeHelper.smethod_105(item2, unitPoint_0, CommonConstants.MeetTolerance))
					{
						flag2 = true;
						break;
					}
				}
				if (flag)
				{
					if (bool_0)
					{
						connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
					}
					else
					{
						connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
					}
					list = list3;
				}
				else if (flag2)
				{
					if (bool_0)
					{
						connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
					}
					else
					{
						connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
					}
					list = list2;
				}
				if (!flag && !flag2)
				{
					list = (list3.Any() ? list3 : list2);
				}
			}
			else
			{
				list = (list3.Any() ? list3 : list2);
			}
			if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
			{
				ResolveMeetPoint(list, ref unitPoint_1, ref unitPoint_2, idrawObject_0, idrawObject_1);
			}
			Meet meet = new Meet();
			meet.MeetingPoint1 = unitPoint_1;
			meet.MeetingPoint2 = unitPoint_2;
			Meet revertConnectionType = meet;
			if (!string.IsNullOrEmpty(connectionData_0.ShapeData1.CamShapeId) && connectionData_0.ShapeData1.RevertConnectionType == null)
			{
				connectionData_0.ShapeData1.RevertConnectionType = revertConnectionType;
			}
			else if (!string.IsNullOrEmpty(connectionData_0.ShapeData2.CamShapeId) && connectionData_0.ShapeData2.RevertConnectionType == null)
			{
				connectionData_0.ShapeData2.RevertConnectionType = revertConnectionType;
			}
		}
		else
		{
			list = UpdateShapeV2(list_0, idrawObject_0, lineTool_0, lineTool_1, double_1, ref connectionData_0);
		}
		return list;
	}

	public static void ResolveMeetPoint(List<IDrawObject> list_0, ref UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (IDrawObject item in list_0)
		{
			if (!flag && ShapeHelper.smethod_105(item, unitPoint_0, CommonConstants.MeetTolerance))
			{
				UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
				UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
				if (endPoint.EqualsInPrecision4(unitPoint_0))
				{
					unitPoint_0 = startPoint;
					flag = true;
				}
				else if (startPoint.EqualsInPrecision4(unitPoint_0))
				{
					unitPoint_0 = endPoint;
					flag = true;
				}
			}
			if (!flag2 && ShapeHelper.smethod_105(item, unitPoint_1, CommonConstants.MeetTolerance))
			{
				UnitPoint endPoint2 = ShapeHelper.GetEndPoint(idrawObject_1);
				UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
				if (endPoint2.EqualsInPrecision4(unitPoint_1))
				{
					unitPoint_1 = startPoint2;
					flag2 = true;
				}
				else if (startPoint2.EqualsInPrecision4(unitPoint_1))
				{
					unitPoint_1 = endPoint2;
					flag2 = true;
				}
			}
		}
	}

	public static Tuple<List<IDrawObject>, List<IDrawObject>> UpdateEffectiveObjects(List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LineTool lineTool_0, LineTool lineTool_1, double double_1, List<IDrawObject> list_1, List<IDrawObject> list_2, out UnitPoint unitPoint_0, out UnitPoint unitPoint_1, ref ConnectionData connectionData_0)
	{
		List<IDrawObject> list = list_0.ToList();
		List<IDrawObject> list2 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		List<IDrawObject> list_3 = UpdateShapeV4(list, idrawObject_0, lineTool_0, lineTool_1, double_1, out unitPoint_0);
		Tuple<List<IDrawObject>, List<IDrawObject>> updatedShape = GetUpdatedShape(list_3, list_1, list_2, list, idrawObject_0);
		list2 = updatedShape.Item1;
		list3 = updatedShape.Item2;
		list_3 = UpdateShapeV4(list, idrawObject_1, lineTool_0, lineTool_1, double_1, out unitPoint_1);
		Tuple<List<IDrawObject>, List<IDrawObject>> updatedShape2 = GetUpdatedShape(list_3, list_1, list_2, list, idrawObject_1);
		List<IDrawObject> item = updatedShape2.Item1;
		List<IDrawObject> item2 = updatedShape2.Item2;
		List<IDrawObject> collection = list2.Except(updatedShape2.Item1).ToList();
		item.AddRange(collection);
		List<IDrawObject> collection2 = list3.Except(updatedShape2.Item2).ToList();
		item2.AddRange(collection2);
		return new Tuple<List<IDrawObject>, List<IDrawObject>>(item, item2);
	}

	public static Tuple<List<IDrawObject>, List<IDrawObject>> GetUpdatedShape(List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2, List<IDrawObject> list_3, IDrawObject idrawObject_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		if (list_0.Any())
		{
			IDrawObject drawObject = list_0.First();
			IDrawObject drawObject2 = list_0.Last();
			if (list_1 != null && list_1.Any())
			{
				list.AddRange(list_1);
				IDrawObject drawObject3 = list_1.First();
				IDrawObject idrawObject_1 = ((list_1.Count == 1) ? drawObject3 : list_1.Last());
				bool flag = false;
				bool flag2 = false;
				if (!(flag = ShapeHelper.IsObjectsConnected(drawObject, drawObject3)))
				{
					flag = ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1);
				}
				if (!flag && !(flag2 = ShapeHelper.IsObjectsConnected(drawObject2, drawObject3)))
				{
					flag2 = ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_1);
				}
				if (flag)
				{
					list.Add(drawObject);
				}
				if (flag2)
				{
					list.Add(drawObject2);
				}
			}
			if (list_2 != null && list_2.Any())
			{
				list2.AddRange(list_2);
				IDrawObject drawObject3 = list_2.First();
				IDrawObject idrawObject_1 = ((list_2.Count == 1) ? drawObject3 : list_2.Last());
				bool flag3 = false;
				bool flag4 = false;
				if (!(flag3 = ShapeHelper.IsObjectsConnected(drawObject, drawObject3)))
				{
					flag3 = ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1);
				}
				if (!flag3 && !(flag4 = ShapeHelper.IsObjectsConnected(drawObject2, drawObject3)))
				{
					flag4 = ShapeHelper.IsObjectsConnected(drawObject2, idrawObject_1);
				}
				if (flag3)
				{
					list2.Add(drawObject);
				}
				if (flag4)
				{
					list2.Add(drawObject2);
				}
			}
		}
		return new Tuple<List<IDrawObject>, List<IDrawObject>>(list, list2);
	}

	public static List<IDrawObject> UpdateCloseShapeForCorner(List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LineTool lineTool_0, LineTool lineTool_1, double double_1, bool bool_0, bool bool_1, List<IDrawObject> list_1, List<IDrawObject> list_2, ICanvas icanvas_0, UnitPoint unitPoint_0, ref ConnectionData connectionData_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list_3 = list_0.ToList();
		if (idrawObject_1 != null)
		{
			list = UpdateShapeV3ForCorner(list_3, idrawObject_0, lineTool_0, lineTool_1, double_1, out var unitPoint_1, bool_0, ref connectionData_0);
			if (bool_1)
			{
				List<IDrawObject> list2 = smethod_1(list_1, list_2, icanvas_0, unitPoint_0);
				if (list2 != null)
				{
					using List<IDrawObject>.Enumerator enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						Func<IDrawObject, bool> func = null;
						IDrawObject idrawObject_2 = enumerator.Current;
						List<IDrawObject> listOfRemovedObjects = connectionData_0.ShapeData1.ListOfRemovedObjects;
						func = (IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_2.Id);
						if (!listOfRemovedObjects.Any(func))
						{
							connectionData_0.ShapeData1.ListOfRemovedObjects.Add(idrawObject_2.CloneDrawingObjectWithSameId());
						}
					}
				}
			}
			else
			{
				List<IDrawObject> list3 = smethod_1(list_1, list_2, icanvas_0, unitPoint_0);
				if (list3 != null)
				{
					using List<IDrawObject>.Enumerator enumerator2 = list3.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						Func<IDrawObject, bool> func2 = null;
						IDrawObject idrawObject_3 = enumerator2.Current;
						List<IDrawObject> listOfRemovedObjects2 = connectionData_0.ShapeData2.ListOfRemovedObjects;
						func2 = (IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_3.Id);
						if (!listOfRemovedObjects2.Any(func2))
						{
							connectionData_0.ShapeData2.ListOfRemovedObjects.Add(idrawObject_3.CloneDrawingObjectWithSameId());
						}
					}
				}
			}
			Meet meet = new Meet();
			meet.MeetingPoint1 = unitPoint_1;
			Meet revertConnectionType = meet;
			if (!string.IsNullOrEmpty(connectionData_0.ShapeData1.CamShapeId) && connectionData_0.ShapeData1.RevertConnectionType == null)
			{
				connectionData_0.ShapeData1.RevertConnectionType = revertConnectionType;
			}
			else if (!string.IsNullOrEmpty(connectionData_0.ShapeData2.CamShapeId) && connectionData_0.ShapeData2.RevertConnectionType == null)
			{
				connectionData_0.ShapeData2.RevertConnectionType = revertConnectionType;
			}
			ConnectionData connectionData_1 = connectionData_0;
			list.RemoveAll((IDrawObject drawObject) => connectionData_1.ShapeData1.ListOfRemovedObjects.Any((IDrawObject drawObject2) => drawObject2.Id.Equals(drawObject.Id)));
			list.RemoveAll((IDrawObject drawObject) => connectionData_1.ShapeData2.ListOfRemovedObjects.Any((IDrawObject drawObject2) => drawObject2.Id.Equals(drawObject.Id)));
		}
		else
		{
			list = UpdateShapeV2(list_3, idrawObject_0, lineTool_0, lineTool_1, double_1, ref connectionData_0);
		}
		return list;
	}

	private static List<IDrawObject> smethod_1(List<IDrawObject> list_0, List<IDrawObject> list_1, ICanvas icanvas_0, UnitPoint unitPoint_0)
	{
		if (!list_0.IsNullOrEmpty() && !list_1.IsNullOrEmpty())
		{
			bool flag = list_0.Any((IDrawObject idrawObject_0) => ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance));
			bool flag2 = list_1.Any((IDrawObject idrawObject_0) => ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, CommonConstants.MeetTolerance));
			if (flag)
			{
				return list_0;
			}
			if (flag2)
			{
				return list_1;
			}
		}
		return null;
	}

	public static List<IDrawObject> UpdateShapeV4(List<IDrawObject> list_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0)
	{
		List<IDrawObject> result = new List<IDrawObject>();
		unitPoint_0 = UnitPoint.Null;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			result = smethod_6(idrawObject_0 as CurveTool, lineTool_0, lineTool_1, double_1, out unitPoint_0);
			break;
		case CommonEnums.eShape.Line:
			result = smethod_15(idrawObject_0 as LineTool, lineTool_0, lineTool_1, double_1, out unitPoint_0);
			break;
		case CommonEnums.eShape.Circle:
			result = smethod_4(idrawObject_0 as CircleTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Arc:
			result = smethod_9(idrawObject_0 as ArcTool, lineTool_0, lineTool_1, double_1, out unitPoint_0);
			break;
		case CommonEnums.eShape.Ellipse:
			result = smethod_3(idrawObject_0 as EllipseTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.PolyLine:
			result = smethod_2(idrawObject_0 as PolyLineTool, lineTool_0, lineTool_1, double_1);
			break;
		}
		return result;
	}

	public static List<IDrawObject> UpdateShapeV3ForCorner(List<IDrawObject> list_0, IDrawObject idrawObject_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0, bool bool_0, ref ConnectionData connectionData_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		unitPoint_0 = UnitPoint.Null;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			list = smethod_7(idrawObject_0 as CurveTool, lineTool_0, lineTool_1, double_1, out unitPoint_0, bool_0);
			break;
		case CommonEnums.eShape.Line:
			list = smethod_16(idrawObject_0 as LineTool, lineTool_0, lineTool_1, double_1, out unitPoint_0, bool_0);
			break;
		case CommonEnums.eShape.Circle:
			list = smethod_4(idrawObject_0 as CircleTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.Arc:
			list = smethod_10(idrawObject_0 as ArcTool, lineTool_0, lineTool_1, double_1, out unitPoint_0, bool_0);
			break;
		case CommonEnums.eShape.Ellipse:
			list = smethod_3(idrawObject_0 as EllipseTool, lineTool_0, lineTool_1, double_1);
			break;
		case CommonEnums.eShape.PolyLine:
			list = smethod_2(idrawObject_0 as PolyLineTool, lineTool_0, lineTool_1, double_1);
			break;
		}
		List<IDrawObject> list2 = list_0.ToList();
		if (list.IsNullOrEmpty())
		{
			return list2;
		}
		int index = list2.FindIndex((IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id));
		list2.RemoveAt(index);
		list2.AddRange(list);
		return list2;
	}

	private static List<IDrawObject> smethod_2(PolyLineTool polyLineTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		for (int i = 0; i < polylinePoints.Count - 1; i++)
		{
			if (!LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.StartPoint, 0.001))
			{
				if (LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], lineTool_0.LineParam.EndPoint, 0.001))
				{
					flag2 = true;
					num = i;
					break;
				}
				continue;
			}
			flag = true;
			num = i;
			break;
		}
		bool flag3 = false;
		bool flag4 = false;
		int num2 = -1;
		for (int j = 0; j < polylinePoints.Count - 1; j++)
		{
			if (!LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.StartPoint, 0.001))
			{
				if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], lineTool_1.LineParam.EndPoint, 0.001))
				{
					flag4 = true;
					num2 = j;
					break;
				}
				continue;
			}
			flag3 = true;
			num2 = j;
			break;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		if ((flag || flag2) && (flag3 || flag4))
		{
			List<UnitPoint> list2 = new List<UnitPoint>();
			List<UnitPoint> list3 = new List<UnitPoint>();
			if (num < num2)
			{
				list2.AddRange(polylinePoints.Take(num));
				list3.AddRange(polylinePoints.Skip(num2 + 1));
				if (list2.Count > 0)
				{
					list2.Add(flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
					IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
					list.Add(item);
				}
				if (list3.Count > 0)
				{
					list3.Insert(0, flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
					IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
					list.Add(item2);
				}
				return list;
			}
			list2.AddRange(polylinePoints.Take(num2));
			list3.AddRange(polylinePoints.Skip(num + 1));
			if (list2.Count > 0)
			{
				list2.Add(flag3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint);
				IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2));
				list.Add(item3);
			}
			if (list3.Count > 0)
			{
				list3.Insert(0, flag ? lineTool_0.LineParam.StartPoint : lineTool_0.LineParam.EndPoint);
				IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list3));
				list.Add(item4);
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_3(EllipseTool ellipseTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		double num = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_0.LineParam.StartPoint);
		double num2 = LineHelper.LineAngle(ellipseTool_0.EllipseParam.CenterPoint, lineTool_1.LineParam.EndPoint);
		UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
		UnitPoint endPoint = lineTool_1.LineParam.EndPoint;
		List<UnitPoint> list = new List<UnitPoint>();
		List<UnitPoint> list2 = new List<UnitPoint>();
		if (num > num2)
		{
			if (num - num2 > 90.0)
			{
				for (double num3 = 5.0 - num2 % 5.0 + num2; num3 < num; num3 += 5.0)
				{
					UnitPoint pointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num3);
					list.Add(pointOnEllipse);
				}
				list2.AddRange(list);
				list.Insert(0, endPoint);
				list.Add(startPoint);
			}
			else
			{
				double num4 = num2 + 360.0;
				for (double num5 = 5.0 - num % 5.0 + num; num5 < num4; num5 += 5.0)
				{
					UnitPoint pointOnEllipse2 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num5);
					list.Add(pointOnEllipse2);
				}
				list2.AddRange(list);
				list.Insert(0, startPoint);
				list.Add(endPoint);
			}
		}
		else if (num2 - num > 90.0)
		{
			for (double num6 = 5.0 - num % 5.0 + num; num6 < num2; num6 += 5.0)
			{
				UnitPoint pointOnEllipse3 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num6);
				list.Add(pointOnEllipse3);
			}
			list2.AddRange(list);
			list.Insert(0, startPoint);
			list.Add(endPoint);
		}
		else
		{
			double num7 = num + 360.0;
			for (double num8 = 5.0 - num2 % 5.0 + num2; num8 < num7; num8 += 5.0)
			{
				UnitPoint pointOnEllipse4 = EllipseHelper.GetPointOnEllipse(ellipseTool_0, num8);
				list.Add(pointOnEllipse4);
			}
			list2.AddRange(list);
			list.Insert(0, endPoint);
			list.Add(startPoint);
		}
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list));
		List<IDrawObject> list3 = new List<IDrawObject>();
		list3.Add(item);
		return list3;
	}

	private static List<IDrawObject> smethod_4(CircleTool circleTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		CircleTool circleTool = circleTool_0.Clone() as CircleTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		UnitPoint centerPoint = circleTool.CircleParam.CenterPoint;
		double radius = circleTool.CircleParam.Radius;
		empty = ((!CircleHelper.IsPointInCircle(centerPoint, radius, lineTool_0.LineParam.StartPoint, double_1)) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint);
		empty2 = ((!CircleHelper.IsPointInCircle(centerPoint, radius, lineTool_1.LineParam.StartPoint, double_1)) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint);
		CurveParameter curveParameter = new CurveParameter(centerPoint, radius, empty, empty2, CommonEnums.eArc3PDirection.kCCW);
		CurveParameter curveParameter2 = new CurveParameter(centerPoint, radius, empty, empty2, CommonEnums.eArc3PDirection.kCW);
		double curveLenght = ArcHelper.GetCurveLenght(curveParameter);
		double curveLenght2 = ArcHelper.GetCurveLenght(curveParameter2);
		if (Math.Abs(curveLenght2) < Math.Abs(curveLenght))
		{
			curveParameter2 = curveParameter;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2));
		return list;
	}

	private static List<IDrawObject> smethod_5(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		CurveTool curveTool = curveTool_0.Clone() as CurveTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		empty = ((!ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.StartPoint, double_1)) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint);
		empty2 = ((!ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1)) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint);
		UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
		double radius = curveTool.CurveParam.Radius;
		CurveParameter curveParameter = new CurveParameter(centerPoint, radius, curveTool.CurveParam.StartPoint, empty, curveTool.CurveParam.Direction);
		CurveParameter curveParameter2 = new CurveParameter(centerPoint, radius, empty2, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
		if (ArcHelper.IsPointOnCurve(curveParameter, empty2, double_1))
		{
			curveParameter.EndPoint = empty2;
			curveParameter2.StartPoint = empty;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<IDrawObject> smethod_6(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0)
	{
		CurveTool curveTool = curveTool_0.Clone() as CurveTool;
		UnitPoint empty = UnitPoint.Empty;
		unitPoint_0 = UnitPoint.Null;
		CurveParameter curveParameter = null;
		CurveParameter curveParameter2 = null;
		UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
		double radius = curveTool.CurveParam.Radius;
		double num = LineHelper.LineAngle(centerPoint, empty);
		double startAngle = curveTool.CurveParam.StartAngle;
		double endAngle = curveTool.CurveParam.EndAngle;
		if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.StartPoint, double_1))
		{
			empty = lineTool_0.LineParam.StartPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = curveTool.CurveParam.EndPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_0.LineParam.EndPoint, double_1))
		{
			empty = lineTool_0.LineParam.EndPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = curveTool.CurveParam.StartPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			empty = lineTool_1.LineParam.StartPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = curveTool.CurveParam.EndPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			empty = lineTool_1.LineParam.EndPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = curveTool.CurveParam.StartPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			curveParameter2 = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		if (curveParameter == null)
		{
			curveParameter = curveTool.CurveParam;
		}
		if (curveParameter.Direction != curveTool.CurveParam.Direction)
		{
			curveParameter.SwapDirection();
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
		if (curveParameter2 != null)
		{
			if (curveParameter2.Direction != curveParameter.Direction)
			{
				curveParameter2.SwapDirection();
			}
			IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
			list.Add(item2);
		}
		list.Add(item);
		return list;
	}

	private static List<IDrawObject> smethod_7(CurveTool curveTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0, bool bool_0)
	{
		unitPoint_0 = UnitPoint.Empty;
		CurveTool curveTool = curveTool_0.Clone() as CurveTool;
		UnitPoint unitPoint_1 = UnitPoint.Empty;
		if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			unitPoint_1 = lineTool_1.LineParam.StartPoint;
			if (bool_0)
			{
				unitPoint_0 = curveTool.CurveParam.StartPoint;
			}
			else
			{
				unitPoint_0 = curveTool.CurveParam.EndPoint;
			}
		}
		else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			unitPoint_1 = lineTool_1.LineParam.EndPoint;
			if (bool_0)
			{
				unitPoint_0 = curveTool.CurveParam.StartPoint;
			}
			else
			{
				unitPoint_0 = curveTool.CurveParam.EndPoint;
			}
		}
		UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
		double radius = curveTool.CurveParam.Radius;
		double num = LineHelper.LineAngle(centerPoint, unitPoint_1);
		double startAngle = curveTool.CurveParam.StartAngle;
		double endAngle = curveTool.CurveParam.EndAngle;
		CurveParameter curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
		curveParameter = ((!bool_0) ? new CurveParameter(centerPoint, radius, startAngle % 360.0, num) : new CurveParameter(centerPoint, radius, num, endAngle % 360.0));
		if (curveParameter.Direction != curveTool.CurveParam.Direction)
		{
			curveParameter.SwapDirection();
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
		list.Add(item);
		return list;
	}

	private static List<IDrawObject> smethod_8(ArcTool arcTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1)
	{
		ArcTool arcTool = arcTool_0.Clone() as ArcTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		empty = ((!ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_0.LineParam.StartPoint, double_1)) ? lineTool_0.LineParam.EndPoint : lineTool_0.LineParam.StartPoint);
		empty2 = ((!ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.StartPoint, double_1)) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint);
		UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
		double radius = arcTool.ArcParam.Radius;
		double num = LineHelper.LineAngle(centerPoint, empty);
		double num2 = LineHelper.LineAngle(centerPoint, empty2);
		double startAngle = arcTool.ArcParam.StartAngle;
		double endAngle = arcTool.ArcParam.EndAngle;
		if (num < startAngle % 360.0)
		{
			num += 360.0;
		}
		if (num2 > endAngle)
		{
			endAngle += 360.0;
		}
		else if (startAngle > endAngle && arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCCW)
		{
			endAngle += 360.0;
		}
		if (num2 < startAngle)
		{
			num2 += 360.0;
		}
		ArcParameter arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
		ArcParameter arcParameter2 = new ArcParameter(centerPoint, radius, num2, arcTool.ArcParam.EndAngle % 360.0);
		if (arcParameter.Direction != arcTool.ArcParam.Direction)
		{
			arcParameter.SwapDirection();
		}
		if (arcParameter2.Direction != arcTool.ArcParam.Direction)
		{
			arcParameter2.SwapDirection();
		}
		if (ArcHelper.IsPointOnArc(arcParameter, empty2, double_1))
		{
			arcParameter.EndAngle = num2;
			arcParameter2.StartAngle = num;
			if (arcParameter.Direction != arcTool.ArcParam.Direction)
			{
				arcParameter.SwapDirection();
			}
			if (arcParameter2.Direction != arcTool.ArcParam.Direction)
			{
				arcParameter2.SwapDirection();
			}
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<IDrawObject> smethod_9(ArcTool arcTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0)
	{
		ArcTool arcTool = arcTool_0.Clone() as ArcTool;
		UnitPoint empty = UnitPoint.Empty;
		unitPoint_0 = UnitPoint.Null;
		ArcParameter arcParameter = null;
		ArcParameter arcParameter2 = null;
		UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
		double radius = arcTool.ArcParam.Radius;
		double num = LineHelper.LineAngle(centerPoint, empty);
		double startAngle = arcTool.ArcParam.StartAngle;
		double endAngle = arcTool.ArcParam.EndAngle;
		if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_0.LineParam.StartPoint, double_1))
		{
			empty = lineTool_0.LineParam.StartPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = arcTool.ArcParam.EndPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			arcParameter2 = new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		else if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_0.LineParam.EndPoint, double_1))
		{
			empty = lineTool_0.LineParam.EndPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = arcTool.ArcParam.StartPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			arcParameter2 = new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			empty = lineTool_1.LineParam.StartPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = arcTool.ArcParam.EndPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			arcParameter2 = new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		else if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			empty = lineTool_1.LineParam.EndPoint;
			num = LineHelper.LineAngle(centerPoint, empty);
			arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
			unitPoint_0 = arcTool.ArcParam.StartPoint;
			LineHelper.LineAngle(centerPoint, unitPoint_0);
			arcParameter2 = new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
		}
		if (num < startAngle % 360.0)
		{
			num += 360.0;
		}
		if (arcParameter.Direction != arcTool.ArcParam.Direction)
		{
			arcParameter.SwapDirection();
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
		list.Add(item);
		if (arcParameter2 != null)
		{
			IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
			list.Add(item2);
		}
		return list;
	}

	private static List<IDrawObject> smethod_10(ArcTool arcTool_0, LineTool lineTool_0, LineTool lineTool_1, double double_1, out UnitPoint unitPoint_0, bool bool_0)
	{
		ArcTool arcTool = arcTool_0.Clone() as ArcTool;
		UnitPoint unitPoint_1 = UnitPoint.Empty;
		UnitPoint empty = UnitPoint.Empty;
		unitPoint_0 = UnitPoint.Null;
		UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
		double radius = arcTool.ArcParam.Radius;
		if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			unitPoint_1 = lineTool_1.LineParam.StartPoint;
			if (bool_0)
			{
				unitPoint_0 = arcTool.ArcParam.StartPoint;
			}
			else
			{
				unitPoint_0 = arcTool.ArcParam.EndPoint;
			}
		}
		else if (ArcHelper.IsPointOnArc(arcTool.ArcParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			unitPoint_1 = lineTool_1.LineParam.EndPoint;
			if (bool_0)
			{
				unitPoint_0 = arcTool.ArcParam.StartPoint;
			}
			else
			{
				unitPoint_0 = arcTool.ArcParam.EndPoint;
			}
		}
		double num = LineHelper.LineAngle(centerPoint, unitPoint_1);
		double num2 = LineHelper.LineAngle(centerPoint, empty);
		double startAngle = arcTool.ArcParam.StartAngle;
		double endAngle = arcTool.ArcParam.EndAngle;
		if (num < startAngle % 360.0)
		{
			num += 360.0;
		}
		if (num2 < startAngle)
		{
			num2 += 360.0;
		}
		ArcParameter arcParameter = new ArcParameter(centerPoint, radius, startAngle % 360.0, num);
		if (arcParameter.Direction != arcTool.ArcParam.Direction)
		{
			arcParameter.SwapDirection();
		}
		arcParameter = ((!bool_0) ? new ArcParameter(centerPoint, radius, startAngle % 360.0, num) : new ArcParameter(centerPoint, radius, num, endAngle % 360.0));
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
		list.Add(item);
		return list;
	}

	private static List<IDrawObject> smethod_11(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1)
	{
		LineTool lineTool = lineTool_0.Clone() as LineTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		empty = ((!LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1)) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint);
		empty2 = ((!LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1)) ? lineTool_2.LineParam.EndPoint : lineTool_2.LineParam.StartPoint);
		LineParameter lineParameter = new LineParameter(lineTool.LineParam.StartPoint, empty);
		LineParameter lineParameter2 = new LineParameter(empty2, lineTool.LineParam.EndPoint);
		if (LineHelper.IsFloatingPointInLine(lineParameter, empty2, double_1))
		{
			lineParameter.EndPoint = empty2;
			lineParameter2.StartPoint = empty;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<IDrawObject> smethod_12(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1, ref ConnectionData connectionData_0)
	{
		LineTool lineTool = lineTool_0.Clone() as LineTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		empty = ((!LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1)) ? lineTool_1.LineParam.EndPoint : lineTool_1.LineParam.StartPoint);
		empty2 = ((!LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1)) ? lineTool_2.LineParam.EndPoint : lineTool_2.LineParam.StartPoint);
		LineParameter lineParameter = new LineParameter(lineTool.LineParam.StartPoint, empty);
		LineParameter lineParameter2 = new LineParameter(empty2, lineTool.LineParam.EndPoint);
		if (LineHelper.IsFloatingPointInLine(lineParameter, empty2, double_1))
		{
			lineParameter.EndPoint = empty2;
			lineParameter2.StartPoint = empty;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static List<IDrawObject> smethod_13(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, LineTool lineTool_3, double double_1, ref ConnectionData connectionData_0)
	{
		LineTool lineTool = lineTool_0.Clone() as LineTool;
		LineTool lineTool2 = lineTool_0.Clone() as LineTool;
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		empty = smethod_14(lineTool, lineTool_2, lineTool_3, double_1);
		empty2 = smethod_14(lineTool2, lineTool_2, lineTool_3, double_1);
		LineParameter shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
		LineParameter shapeParam2 = new LineParameter(empty2, lineTool2.LineParam.EndPoint);
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
		IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private static UnitPoint smethod_14(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1)
	{
		UnitPoint result = UnitPoint.Empty;
		if (LineHelper.IsFloatingPointInLine(lineTool_0.LineParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			result = lineTool_1.LineParam.StartPoint;
		}
		else if (LineHelper.IsFloatingPointInLine(lineTool_0.LineParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			result = lineTool_1.LineParam.EndPoint;
		}
		if (LineHelper.IsFloatingPointInLine(lineTool_0.LineParam, lineTool_2.LineParam.StartPoint, double_1))
		{
			result = lineTool_2.LineParam.StartPoint;
		}
		else if (LineHelper.IsFloatingPointInLine(lineTool_0.LineParam, lineTool_2.LineParam.EndPoint, double_1))
		{
			result = lineTool_2.LineParam.EndPoint;
		}
		return result;
	}

	private static List<IDrawObject> smethod_15(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1, out UnitPoint unitPoint_0)
	{
		LineTool lineTool = lineTool_0.Clone() as LineTool;
		UnitPoint empty = UnitPoint.Empty;
		unitPoint_0 = UnitPoint.Null;
		LineParameter shapeParam = null;
		LineParameter lineParameter = null;
		if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.StartPoint, double_1))
		{
			empty = lineTool_1.LineParam.StartPoint;
			shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
			unitPoint_0 = lineTool.LineParam.EndPoint;
			lineParameter = new LineParameter(empty, unitPoint_0);
		}
		else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_1.LineParam.EndPoint, double_1))
		{
			empty = lineTool_1.LineParam.EndPoint;
			shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
			unitPoint_0 = lineTool.LineParam.StartPoint;
			lineParameter = new LineParameter(empty, unitPoint_0);
		}
		if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1))
		{
			empty = lineTool_2.LineParam.StartPoint;
			shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
			unitPoint_0 = lineTool.LineParam.EndPoint;
			lineParameter = new LineParameter(empty, unitPoint_0);
		}
		else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.EndPoint, double_1))
		{
			empty = lineTool_2.LineParam.EndPoint;
			shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
			unitPoint_0 = lineTool.LineParam.StartPoint;
			lineParameter = new LineParameter(empty, unitPoint_0);
		}
		List<IDrawObject> list = new List<IDrawObject>();
		IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
		list.Add(item);
		if (lineParameter != null)
		{
			IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
			list.Add(item2);
		}
		return list;
	}

	private static List<IDrawObject> smethod_16(LineTool lineTool_0, LineTool lineTool_1, LineTool lineTool_2, double double_1, out UnitPoint unitPoint_0, bool bool_0)
	{
		LineTool lineTool = lineTool_0.Clone() as LineTool;
		UnitPoint empty = UnitPoint.Empty;
		unitPoint_0 = UnitPoint.Null;
		LineParameter lineParameter = null;
		if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.StartPoint, double_1))
		{
			empty = lineTool_2.LineParam.StartPoint;
			if (bool_0)
			{
				lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
				unitPoint_0 = lineTool.LineParam.EndPoint;
			}
			else
			{
				lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
				unitPoint_0 = lineTool.LineParam.StartPoint;
			}
		}
		else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, lineTool_2.LineParam.EndPoint, double_1))
		{
			empty = lineTool_2.LineParam.EndPoint;
			if (bool_0)
			{
				lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
				unitPoint_0 = lineTool.LineParam.StartPoint;
			}
			else
			{
				lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
				unitPoint_0 = lineTool.LineParam.EndPoint;
			}
		}
		List<IDrawObject> list = new List<IDrawObject>();
		if (lineParameter != null)
		{
			IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
			list.Add(item);
		}
		return list;
	}

	public static void AddToCanavs(ICanvas icanvas_0, IDrawObject idrawObject_0)
	{
		icanvas_0.DataModel.UndoRedoBuffer.CanCapture = false;
		icanvas_0.DataModel.AddObject(idrawObject_0);
		icanvas_0.DataModel.UndoRedoBuffer.CanCapture = true;
	}

	public static void DeleteFromCanvas(ICanvas icanvas_0, IDrawObject idrawObject_0)
	{
		icanvas_0.DataModel.UndoRedoBuffer.CanCapture = false;
		icanvas_0.DataModel.DeleteObject(idrawObject_0);
		icanvas_0.DataModel.UndoRedoBuffer.CanCapture = true;
	}

	public static bool IsValidConnection(LineTool lineTool_0, LineTool lineTool_1, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, WPFCamCanvas wpfcamCanvas_0)
	{
		if (IsSameCommonCutGroupId(camshapeTool_0, camshapeTool_1))
		{
			return false;
		}
		IEnumerable<CAMShapeTool> enumerable = wpfcamCanvas_0.DataModel.DrawingObjects.Cast<CAMShapeTool>();
		foreach (CAMShapeTool item in enumerable)
		{
			if (!string.Equals(item.UniqueID, camshapeTool_0.UniqueID) && !string.Equals(item.UniqueID, camshapeTool_1.UniqueID) && (IsLineIntersectingWithShape(lineTool_0, item) || IsLineIntersectingWithShape(lineTool_1, item)))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsShapeSelfIntersecting(LineTool lineTool_0, LineTool lineTool_1, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, WPFCamCanvas wpfcamCanvas_0)
	{
		return false;
	}

	public static bool IsAnyObjectIntersectingWith(LineTool lineTool_0, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		if (!IsLineIntersectingWithShape(lineTool_0, list_0))
		{
			return IsLineIntersectingWithShape(lineTool_1, list_0);
		}
		return true;
	}

	public static bool IsAnyObjectIntersectingWith(LineTool lineTool_0, LineTool lineTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		LightLineParameter linePara = new LightLineParameter(lineTool_0.LineParam);
		LightLineParameter linePara2 = new LightLineParameter(lineTool_1.LineParam);
		bool result;
		if (result = CheckIntersectionForObjectWithLine(linePara, idrawObject_0.ShapeParam))
		{
			if (idrawObject_1 != null)
			{
				if (CheckIntersectionForObjectWithLine(linePara2, idrawObject_1.ShapeParam))
				{
					return true;
				}
				return false;
			}
			return result;
		}
		return false;
	}

	public static bool CheckIntersectionForObjectWithLine(LightLineParameter linePara, IShapeParameter shapeParam)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		if (shapeParam is CircleParameter)
		{
			collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(shapeParam as CircleParameter, linePara, 0.1);
		}
		else if (shapeParam is LineParameter)
		{
			LightLineParameter fixedLine = new LightLineParameter(shapeParam as LineParameter);
			collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine, linePara, 0.1);
		}
		else if (shapeParam is CurveParameter)
		{
			CurveParameter curveParameter = shapeParam as CurveParameter;
			LightCurveParameter fixedCurve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
			collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, linePara, 0.1);
		}
		if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
		{
			return true;
		}
		return false;
	}

	public static bool IsLineIntersectingWithShape(LineTool lineTool_0, CAMShapeTool camshapeTool_0)
	{
		LightLineParameter movingLine = new LightLineParameter(lineTool_0.LineParam);
		CollisionStatus collisionStatus = new CollisionStatus();
		List<IShapeParameter> shapeParameters = new List<IShapeParameter>();
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			shapeParameters.Add(idrawObject_0.ShapeParam);
		});
		foreach (IShapeParameter item in shapeParameters)
		{
			if (item is CircleParameter)
			{
				collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(item as CircleParameter, movingLine, 0.1);
			}
			else if (item is LineParameter)
			{
				LightLineParameter fixedLine = new LightLineParameter(item as LineParameter);
				collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine, movingLine, 0.1);
			}
			else if (item is CurveParameter || item is ArcParameter)
			{
				CurveParameter curveParameter = null;
				if (item is CurveParameter)
				{
					curveParameter = item as CurveParameter;
				}
				else if (item is ArcParameter)
				{
					curveParameter = (item as ArcParameter).GetCurveParameter();
				}
				if (curveParameter == null)
				{
					continue;
				}
				LightCurveParameter fixedCurve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
				collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, movingLine, 0.1);
			}
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsLineIntersectingWithShape(LineTool lineTool_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		LightLineParameter movingLine = new LightLineParameter(lineTool_0.LineParam);
		CollisionStatus collisionStatus = new CollisionStatus();
		List<IShapeParameter> shapeParameters = new List<IShapeParameter>();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			shapeParameters.Add(idrawObject_0.ShapeParam);
		});
		foreach (IShapeParameter item in shapeParameters)
		{
			if (item is CircleParameter)
			{
				collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(item as CircleParameter, movingLine, 0.1);
			}
			else if (item is LineParameter)
			{
				LightLineParameter lightLineParameter = new LightLineParameter(item as LineParameter);
				collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(lightLineParameter, movingLine, 0.1);
				if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
				{
					ShapeIntersectionHelperExtended.IsValidLineLineIntersectionExtended(lightLineParameter, new LightLineParameter(item as LineParameter), 0.01);
					if (ShapeIntersectionHelperExtended.IsValidLineLineIntersection(lineTool_0.LineParam, item as LineParameter, 0.01))
					{
						collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
					}
				}
			}
			else if (item is CurveParameter)
			{
				CurveParameter curveParameter = item as CurveParameter;
				LightCurveParameter fixedCurve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
				collisionStatus = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve, movingLine, 0.1);
			}
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				return true;
			}
		}
		return false;
	}

	public static List<CAMShapeTool> GetRealParts(ICanvas icanvas_0, CAMShapeTool camshapeTool_0, ref List<LineTool> list_0)
	{
		WPFCamCanvas wPFCamCanvas = icanvas_0 as WPFCamCanvas;
		IPartInfo partInfo = wPFCamCanvas.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => object.Equals(ipartInfo_0.Data, camshapeTool_0.Data));
		if (partInfo == null)
		{
			return new List<CAMShapeTool>();
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		if (partInfo is ConnectedPartInfo)
		{
			ConnectedPartInfo connectedPartInfo_ = partInfo as ConnectedPartInfo;
			List<LineTool> list_1 = null;
			List<CAMShapeTool> list2 = smethod_17(camshapeTool_0, connectedPartInfo_, out list_1);
			list_0.AddRange(list_1);
			foreach (CAMShapeTool item in list2)
			{
				list.AddRange(GetRealParts(wPFCamCanvas, item, ref list_0));
			}
		}
		else
		{
			list.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
		return list;
	}

	private static List<CAMShapeTool> smethod_17(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0, out List<LineTool> list_0)
	{
		double double_0 = camshapeTool_0.RotationAngle;
		_ = camshapeTool_0.BoundingBox;
		List<CAMShapeTool> parts = new List<CAMShapeTool>();
		connectedPartInfo_0.RealCamShapes.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			parts.Add(cAMShapeTool.Clone() as CAMShapeTool);
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(boundingRectangle.Left + boundingRectangle.Width / 2.0, boundingRectangle.Top + boundingRectangle.Height / 2.0);
		parts.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.RotateShape(double_0, unitPoint_0);
		});
		parts.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.UpdateMeasurementsAndLocation();
		});
		boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(camshapeTool_0.BoundingBox.Left - boundingRectangle.Left, camshapeTool_0.BoundingBox.Top - boundingRectangle.Top);
		parts.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.MoveShape(unitPoint_1);
		});
		parts.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.UpdateMeasurementsAndLocation();
		});
		List<LineTool> lines = connectedPartInfo_0.Lines;
		List<LineTool> list_1 = new List<LineTool>();
		lines.ForEach((LineTool lineTool_0) =>
		{
			list_1.Add(lineTool_0.Clone() as LineTool);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.RotateShape(double_0, unitPoint_0);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.Move(unitPoint_1);
		});
		list_0 = list_1;
		return parts;
	}

	public static List<CloseShapeTool> GetCloseShapes(List<IDrawObject> list_0)
	{
		return CloseShapeTool.GetClosedShape(list_0, 0.1, bool_0: true, bool_1: true);
	}

	public static void SetOuterCloseShapeDirection(ref CAMShapeTool camshapeTool_0)
	{
		List<IDrawObject> list_ = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_);
		if (direction != CommonEnums.eArc3PDirection.kCCW)
		{
			return;
		}
		list_ = ShapeHelperExtended.ArrangeShapesInContinuousOrder(list_, CommonEnums.eArc3PDirection.kCW);
		for (int i = 0; i < list_.Count; i++)
		{
			IDrawObject drawObject = list_[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveTool curveTool_ = (CurveTool)drawObject;
				drawObject = ArcHelper.ConvertCurveToArc(curveTool_);
			}
			list_[i] = drawObject;
		}
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
		camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(list_);
		camshapeTool_0.InvalidateOverlayGeometry();
	}

	public static List<CAMShapeTool> DeletePartConnection(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
	{
		List<IDrawObject> list_ = smethod_18(camshapeTool_0, connectedPartInfo_0);
		List<CAMShapeTool> list = smethod_20(list_);
		if (list.Count < 2)
		{
			return new List<CAMShapeTool>();
		}
		double double_0 = camshapeTool_0.RotationAngle;
		List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
		connectedPartInfo_0.RealCamShapes.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			list_2.Add(cAMShapeTool3.Clone() as CAMShapeTool);
		});
		List<IDrawObject> list_3 = new List<IDrawObject>();
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			list_3.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop));
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(boundingRectangle.Left + boundingRectangle.Width / 2.0, boundingRectangle.Top + boundingRectangle.Height / 2.0);
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.RotateShape(double_0, unitPoint_0);
		});
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.UpdateMeasurementsAndLocation();
		});
		boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList());
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(boundingRectangle2.Left - boundingRectangle.Left, boundingRectangle2.Top - boundingRectangle.Top);
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.MoveShape(unitPoint_1);
		});
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.UpdateMeasurementsAndLocation();
		});
		List<CloseShapeTool> list2 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			CAMShapeTool cAMShapeTool = list[num];
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				CloseShapeTool closeShapeTool = list2[num2];
				UnitPoint unitPoint_2 = closeShapeTool.PolylinePoints.First();
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(unitPoint_2))
				{
					cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool);
					list2.RemoveAt(num2);
					num2--;
				}
			}
			for (int num3 = 0; num3 < list_2.Count; num3++)
			{
				CAMShapeTool cAMShapeTool2 = list_2[num3];
				bool flag = false;
				UnitPoint unitPoint_3 = cAMShapeTool2.GetPolylinePoints(isAllPoints: false).First();
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(unitPoint_3))
				{
					flag = true;
				}
				if (flag)
				{
					cAMShapeTool.Data = cAMShapeTool2.Data;
					cAMShapeTool.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
					cAMShapeTool.FamilyId = cAMShapeTool2.FamilyId;
					cAMShapeTool.Id = cAMShapeTool2.Id;
					cAMShapeTool.CommoncutGroupId = cAMShapeTool2.CommoncutGroupId;
					cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.ToList());
					cAMShapeTool.CAMShapeParam.OpenShapes.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.ToList());
					cAMShapeTool.CAMShapeParam.CommonCutObjects.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.ToList());
					list_2.RemoveAt(num3);
					break;
				}
			}
			cAMShapeTool.InvalidateOverlayGeometry();
			cAMShapeTool.UpdateMeasurementsAndLocation();
		}
		return list;
	}

	public static List<CAMShapeTool> DeletePartConnectionForPDFCalculation(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
	{
		List<IDrawObject> list_ = smethod_19(camshapeTool_0, connectedPartInfo_0);
		List<CAMShapeTool> list = smethod_20(list_);
		if (list.Count < 2)
		{
			return new List<CAMShapeTool>();
		}
		double double_0 = camshapeTool_0.RotationAngle;
		List<CAMShapeTool> list_2 = new List<CAMShapeTool>();
		connectedPartInfo_0.RealCamShapes.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			list_2.Add(cAMShapeTool3.Clone() as CAMShapeTool);
		});
		List<IDrawObject> list_3 = new List<IDrawObject>();
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			list_3.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop));
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(boundingRectangle.Left + boundingRectangle.Width / 2.0, boundingRectangle.Top + boundingRectangle.Height / 2.0);
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.RotateShape(double_0, unitPoint_0);
		});
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.UpdateMeasurementsAndLocation();
		});
		boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList());
		UnitPoint unitPoint_1 = default;
		ref UnitPoint reference2 = ref unitPoint_1;
		reference2 = new UnitPoint(boundingRectangle2.Left - boundingRectangle.Left, boundingRectangle2.Top - boundingRectangle.Top);
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.MoveShape(unitPoint_1);
		});
		list_2.ForEach((CAMShapeTool cAMShapeTool3) =>
		{
			cAMShapeTool3.UpdateMeasurementsAndLocation();
		});
		List<CloseShapeTool> list2 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			CAMShapeTool cAMShapeTool = list[num];
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				CloseShapeTool closeShapeTool = list2[num2];
				UnitPoint unitPoint_2 = closeShapeTool.PolylinePoints.First();
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideExtended(unitPoint_2))
				{
					cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool);
					list2.RemoveAt(num2);
					num2--;
				}
			}
			for (int num3 = 0; num3 < list_2.Count; num3++)
			{
				CAMShapeTool cAMShapeTool2 = list_2[num3];
				bool flag = false;
				UnitPoint unitPoint_3 = cAMShapeTool2.GetPolylinePoints(isAllPoints: false).First();
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(unitPoint_3))
				{
					flag = true;
				}
				if (flag)
				{
					cAMShapeTool.Data = cAMShapeTool2.Data;
					cAMShapeTool.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
					cAMShapeTool.FamilyId = cAMShapeTool2.FamilyId;
					cAMShapeTool.Id = cAMShapeTool2.Id;
					cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.ToList());
					cAMShapeTool.CAMShapeParam.OpenShapes.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.ToList());
					cAMShapeTool.CAMShapeParam.CommonCutObjects.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.ToList());
					list_2.RemoveAt(num3);
					break;
				}
			}
			cAMShapeTool.InvalidateOverlayGeometry();
			cAMShapeTool.UpdateMeasurementsAndLocation();
		}
		return list;
	}

	private static List<IDrawObject> smethod_18(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
	{
		List<IDrawObject> list = connectedPartInfo_0.Lines.Select((LineTool lineTool_0) => lineTool_0.Clone()).ToList();
		CAMShapeTool cAMShapeTool = connectedPartInfo_0.Part.Clone() as CAMShapeTool;
		List<IDrawObject> list_ = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		List<IDrawObject> list_2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_2);
		UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
		cAMShapeTool.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		});
		UnitPoint unitPoint_1 = unitPoint - unitPoint_0;
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_1);
		});
		cAMShapeTool.Move(unitPoint_1);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_3 = ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
		list_3 = ShapeHelper.ArrangeShapesInContinuousOrder(list_3, CommonEnums.eArc3PDirection.kCW);
		double halfLineWidth = 0.001;
		List<IDrawObject> list_4 = new List<IDrawObject>();
		for (int num = 0; num < list.Count - 1; num += 2)
		{
			LineTool lineTool = list[num] as LineTool;
			LineTool lineTool2 = list[num + 1] as LineTool;
			for (int num2 = 0; num2 < list.Count - 1; num2 += 2)
			{
				if (num != num2)
				{
					IDrawObject drawObject = list[num2];
					IDrawObject drawObject2 = list[num2 + 1];
					UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
					UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
					UnitPoint startPoint2 = ShapeHelper.GetStartPoint(drawObject2);
					UnitPoint endPoint2 = ShapeHelper.GetEndPoint(drawObject2);
					bool flag;
					if (!(flag = (LineHelper.IsFloatingPointInLine(lineTool.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(lineTool.LineParam, startPoint2, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, endPoint2, halfLineWidth))))
					{
						flag = (LineHelper.IsFloatingPointInLine(lineTool2.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool2.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(lineTool2.LineParam, startPoint2, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool2.LineParam, endPoint2, halfLineWidth));
					}
					if (flag)
					{
						list_4.Add(drawObject2);
						list_4.Add(drawObject);
					}
				}
			}
		}
		list.RemoveAll((IDrawObject idrawObject_0) => list_4.Any((IDrawObject drawObject6) => drawObject6 == idrawObject_0));
		list_4.Reverse();
		list_4.AddRange(list);
		list = list_4;
		List<IDrawObject> result = new List<IDrawObject>();
		int num3 = 0;
		while (true)
		{
			if (num3 < list.Count - 1)
			{
				IDrawObject drawObject3 = list.First();
				if (drawObject3 == null)
				{
					break;
				}
				int num4 = list.IndexOf(drawObject3);
				if (num4 % 2 != 0)
				{
					num4--;
				}
				IDrawObject drawObject4 = list[num3];
				IDrawObject drawObject5 = list[num3 + 1];
				list.RemoveAt(num4);
				list.RemoveAt(num4);
				num3--;
				smethod_21(drawObject4 as LineTool, drawObject5 as LineTool, ref list_3);
				num3++;
				continue;
			}
			return ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
		}
		return result;
	}

	private static List<IDrawObject> smethod_19(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
	{
		List<IDrawObject> list = connectedPartInfo_0.Lines.Select((LineTool lineTool_0) => lineTool_0.Clone()).ToList();
		CAMShapeTool cAMShapeTool = connectedPartInfo_0.Part.Clone() as CAMShapeTool;
		List<IDrawObject> list_ = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		List<IDrawObject> list_2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_2);
		UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
		cAMShapeTool.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(camshapeTool_0.RotationAngle, unitPoint_0);
		});
		UnitPoint unitPoint_1 = unitPoint - unitPoint_0;
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_1);
		});
		cAMShapeTool.Move(unitPoint_1);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_3 = ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
		list_3 = ShapeHelper.ArrangeShapesInContinuousOrder(list_3, CommonEnums.eArc3PDirection.kCW);
		List<IDrawObject> result = new List<IDrawObject>();
		int num = 0;
		while (true)
		{
			if (num < list.Count - 1)
			{
				IDrawObject drawObject = list.First();
				if (drawObject == null)
				{
					break;
				}
				int num2 = list.IndexOf(drawObject);
				if (num2 % 2 != 0)
				{
					num2--;
				}
				IDrawObject drawObject2 = list[num];
				IDrawObject drawObject3 = list[num + 1];
				list.RemoveAt(num2);
				list.RemoveAt(num2);
				num--;
				smethod_22(drawObject2 as LineTool, drawObject3 as LineTool, ref list_3);
				num++;
				continue;
			}
			return ShapeHelper.ConvertShapesToLinesAndCurves(list_3);
		}
		return result;
	}

	private static List<CAMShapeTool> smethod_20(List<IDrawObject> list_0)
	{
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_0, Configuration.GetConfiguration().ToleranceValue, bool_0: false, bool_1: false);
		if (closedShape.Count == 0)
		{
			return new List<CAMShapeTool>();
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		for (int i = 0; i < closedShape.Count; i++)
		{
			CAMShapeTool item = CAMShapeTool.CreateCAMShape(closedShape[i]);
			list.Add(item);
		}
		return list;
	}

	private static void smethod_21(LineTool lineTool_0, LineTool lineTool_1, ref List<IDrawObject> list_0)
	{
		double connectionTolerance = CommonConstants.ConnectionTolerance;
		UnitPoint startPoint = ShapeHelper.GetStartPoint(lineTool_0);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(lineTool_0);
		UnitPoint startPoint2 = ShapeHelper.GetStartPoint(lineTool_1);
		UnitPoint endPoint2 = ShapeHelper.GetEndPoint(lineTool_1);
		IDrawObject drawObject = null;
		IDrawObject drawObject2 = null;
		IDrawObject drawObject3 = null;
		IDrawObject drawObject4 = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject5 = list_0[i];
			UnitPoint startPoint3 = ShapeHelper.GetStartPoint(drawObject5);
			UnitPoint endPoint3 = ShapeHelper.GetEndPoint(drawObject5);
			if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
			{
				if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject = drawObject5;
			}
			if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
			{
				if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject2 = drawObject5;
			}
			if (startPoint2.IsConnected(startPoint3, connectionTolerance) || startPoint2.IsConnected(endPoint3, connectionTolerance))
			{
				if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject3 = drawObject5;
			}
			if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
			{
				if (!startPoint2.IsConnected(startPoint3, connectionTolerance) && !startPoint2.IsConnected(endPoint3, connectionTolerance))
				{
					drawObject4 = drawObject5;
					continue;
				}
				list_0.RemoveAt(i);
				i--;
			}
		}
		if (drawObject != null && drawObject2 != null && drawObject3 != null && drawObject4 != null)
		{
			smethod_23(ref list_0, drawObject, drawObject4);
			smethod_23(ref list_0, drawObject3, drawObject2);
		}
	}

	private static void smethod_22(LineTool lineTool_0, LineTool lineTool_1, ref List<IDrawObject> list_0)
	{
		double connectionTolerance = CommonConstants.ConnectionTolerance;
		UnitPoint startPoint = ShapeHelper.GetStartPoint(lineTool_0);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(lineTool_0);
		UnitPoint startPoint2 = ShapeHelper.GetStartPoint(lineTool_1);
		UnitPoint endPoint2 = ShapeHelper.GetEndPoint(lineTool_1);
		IDrawObject drawObject = null;
		IDrawObject drawObject2 = null;
		IDrawObject drawObject3 = null;
		IDrawObject drawObject4 = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject5 = list_0[i];
			UnitPoint startPoint3 = ShapeHelper.GetStartPoint(drawObject5);
			UnitPoint endPoint3 = ShapeHelper.GetEndPoint(drawObject5);
			if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
			{
				if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject = drawObject5;
			}
			if (endPoint.IsConnected(startPoint3, connectionTolerance) || endPoint.IsConnected(endPoint3, connectionTolerance))
			{
				if (startPoint.IsConnected(startPoint3, connectionTolerance) || startPoint.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject2 = drawObject5;
			}
			if (startPoint2.IsConnected(startPoint3, connectionTolerance) || startPoint2.IsConnected(endPoint3, connectionTolerance))
			{
				if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
				{
					list_0.RemoveAt(i);
					i--;
					continue;
				}
				drawObject3 = drawObject5;
			}
			if (endPoint2.IsConnected(startPoint3, connectionTolerance) || endPoint2.IsConnected(endPoint3, connectionTolerance))
			{
				if (!startPoint2.IsConnected(startPoint3, connectionTolerance) && !startPoint2.IsConnected(endPoint3, connectionTolerance))
				{
					drawObject4 = drawObject5;
					continue;
				}
				list_0.RemoveAt(i);
				i--;
			}
		}
		if (drawObject != null && drawObject2 != null && drawObject3 != null && drawObject4 != null)
		{
			smethod_24(ref list_0, drawObject, drawObject4);
			smethod_24(ref list_0, drawObject3, drawObject2);
		}
	}

	private static bool smethod_23(ref List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			LineTool lineTool2 = idrawObject_1 as LineTool;
			UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
			UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_1);
			if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool2.LineParam.StartPoint).Round() == lineTool.LineParam.Angle.Round())
			{
				startPoint = lineTool.LineParam.StartPoint;
				endPoint = lineTool2.LineParam.EndPoint;
			}
			else
			{
				startPoint = lineTool2.LineParam.StartPoint;
				endPoint = lineTool.LineParam.EndPoint;
			}
			LineParameter lineParameter_ = new LineParameter(startPoint, endPoint);
			LineTool line = LineTool.GetLine(lineParameter_);
			int index = list_0.IndexOf(idrawObject_0);
			list_0.RemoveAt(index);
			list_0.Insert(index, line);
			list_0.Remove(idrawObject_1);
			return true;
		}
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			CurveTool curveTool2 = idrawObject_1 as CurveTool;
			double radius = curveTool.CurveParam.Radius;
			UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
			int num = -1;
			if (idrawObject_0 == idrawObject_1)
			{
				CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
				num = list_0.IndexOf(idrawObject_0);
				list_0.RemoveAt(num);
				list_0.Insert(num, circle);
				list_0.Remove(idrawObject_1);
				return true;
			}
			CurveParameter curveParameter_ = new CurveParameter(centerPoint, radius, curveTool.CurveParam.StartPoint, curveTool2.CurveParam.EndPoint, curveTool.CurveParam.Direction);
			CurveTool curve = CurveTool.GetCurve(curveParameter_);
			num = list_0.IndexOf(idrawObject_0);
			list_0.RemoveAt(num);
			list_0.Insert(num, curve);
			list_0.Remove(idrawObject_1);
			return true;
		}
		if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
		{
			LineTool lineTool3 = idrawObject_0 as LineTool;
			CurveTool curveTool3 = idrawObject_1 as CurveTool;
			if (lineTool3 == null)
			{
				lineTool3 = idrawObject_1 as LineTool;
			}
			if (curveTool3 == null)
			{
				curveTool3 = idrawObject_0 as CurveTool;
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CurveParameter curveParam = curveTool3.CurveParam;
			LineParameter lineParam = lineTool3.LineParam;
			if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
			{
				return false;
			}
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
			UnitPoint unitPoint3 = ((PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, unitPoint2)) ? unitPoint : unitPoint2);
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				lineTool3.LineParam.EndPoint = unitPoint3;
				curveTool3.CurveParam.StartPoint = unitPoint3;
			}
			else
			{
				curveTool3.CurveParam.EndPoint = unitPoint3;
				lineTool3.LineParam.StartPoint = unitPoint3;
			}
			return true;
		}
		return false;
	}

	public static double GetHitWidth(WPFCommonCanvas wpfcommonCanvas_0)
	{
		double double_0 = 1.0;
		wpfcommonCanvas_0.Dispatcher.EnsureUIThreadSync(() =>
		{
			double_0 = wpfcommonCanvas_0.CoOrdinateSys.GetHitWidth();
		});
		if (double_0 > 3.0)
		{
			double_0 = 3.0;
		}
		return double_0;
	}

	public static bool IsConnectionOnAnotherConnectionOnCorner(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, ConnectionDataContainer connectionDataContainer_0)
	{
		if (connectionDataContainer_0 != null && !connectionDataContainer_0.ConnectionsList.IsNullOrEmpty())
		{
			ConnectionData connectionData = null;
			foreach (ConnectionData connections in connectionDataContainer_0.ConnectionsList)
			{
				if (connections.ConnectionLine1.PointInObject(wpfcamCanvas_0, unitPoint_0) || connections.ConnectionLine2.PointInObject(wpfcamCanvas_0, unitPoint_0))
				{
					connectionData = connections;
					break;
				}
			}
			if (connectionData == null)
			{
				return false;
			}
			double hitWidth = GetHitWidth(wpfcamCanvas_0);
			if (!unitPoint_0.IsConnected(connectionData.ConnectionLine1.LineParam.StartPoint, hitWidth) && !unitPoint_0.IsConnected(connectionData.ConnectionLine1.LineParam.EndPoint, hitWidth) && !unitPoint_0.IsConnected(connectionData.ConnectionLine2.LineParam.StartPoint, hitWidth) && !unitPoint_0.IsConnected(connectionData.ConnectionLine2.LineParam.EndPoint, hitWidth))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool IsvalidConnectionToConnection(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		if (AllowMultiCornerConnectingConnection(wpfcamCanvas_0, camshapeTool_0.CAMShapeParam.ConnectionDataContainer, list_0, lineTool_0, lineTool_1))
		{
			return AllowMultiCornerConnectingConnection(wpfcamCanvas_0, camshapeTool_1.CAMShapeParam.ConnectionDataContainer, list_0, lineTool_0, lineTool_1);
		}
		return false;
	}

	public static bool AllowMultiCornerConnectingConnection(WPFCamCanvas wpfcamCanvas_0, ConnectionDataContainer connectionDataContainer_0, List<IDrawObject> list_0, LineTool lineTool_0, LineTool lineTool_1)
	{
		if (connectionDataContainer_0 != null && !connectionDataContainer_0.ConnectionsList.IsNullOrEmpty())
		{
			ConnectionData connectionData = null;
			UnitPoint startPoint = lineTool_0.LineParam.StartPoint;
			UnitPoint endPoint = lineTool_0.LineParam.EndPoint;
			UnitPoint startPoint2 = lineTool_1.LineParam.StartPoint;
			UnitPoint endPoint2 = lineTool_1.LineParam.EndPoint;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			double hitWidth = GetHitWidth(wpfcamCanvas_0);
			foreach (ConnectionData connections in connectionDataContainer_0.ConnectionsList)
			{
				if (connections.ConnectionLine1.PointInObject(wpfcamCanvas_0, startPoint))
				{
					connectionData = connections;
					flag = true;
					if (startPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine1.PointInObject(wpfcamCanvas_0, endPoint))
				{
					connectionData = connections;
					flag = true;
					if (endPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine2.PointInObject(wpfcamCanvas_0, startPoint))
				{
					connectionData = connections;
					flag3 = true;
					if (startPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine2.PointInObject(wpfcamCanvas_0, endPoint))
				{
					connectionData = connections;
					flag3 = true;
					if (endPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine1.PointInObject(wpfcamCanvas_0, startPoint2))
				{
					connectionData = connections;
					flag2 = true;
					if (startPoint2.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || startPoint2.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine1.PointInObject(wpfcamCanvas_0, endPoint2))
				{
					connectionData = connections;
					flag2 = true;
					if (endPoint2.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || endPoint2.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine2.PointInObject(wpfcamCanvas_0, startPoint2))
				{
					connectionData = connections;
					flag4 = true;
					if (startPoint2.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || startPoint2.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
				if (connections.ConnectionLine2.PointInObject(wpfcamCanvas_0, endPoint2))
				{
					connectionData = connections;
					flag4 = true;
					if (endPoint2.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || endPoint2.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
					{
						return false;
					}
				}
			}
			if (connectionData == null)
			{
				return true;
			}
			if (flag && flag2 && (!flag3 || !flag4))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool smethod_24(ref List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
			UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
			LineParameter lineParameter_ = new LineParameter(endPoint, startPoint);
			LineTool line = LineTool.GetLine(lineParameter_);
			line.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
			list_0.Add(line);
			return true;
		}
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			CurveTool curveTool2 = idrawObject_1 as CurveTool;
			double radius = curveTool.CurveParam.Radius;
			UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
			CurveParameter curveParameter_ = new CurveParameter(centerPoint, radius, curveTool.CurveParam.EndPoint, curveTool2.CurveParam.StartPoint, curveTool.CurveParam.Direction);
			CurveTool curve = CurveTool.GetCurve(curveParameter_);
			curve.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
			list_0.Add(curve);
			return true;
		}
		if ((idrawObject_0 is LineTool && idrawObject_1 is CurveTool) || (idrawObject_1 is LineTool && idrawObject_0 is CurveTool))
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			CurveTool curveTool3 = idrawObject_1 as CurveTool;
			if (lineTool == null)
			{
				lineTool = idrawObject_1 as LineTool;
			}
			if (curveTool3 == null)
			{
				curveTool3 = idrawObject_0 as CurveTool;
			}
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CurveParameter curveParam = curveTool3.CurveParam;
			LineParameter lineParam = lineTool.LineParam;
			if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4) == 0)
			{
				return false;
			}
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
			UnitPoint unitPoint3 = ((PointHelper.Distance(startPoint2, unitPoint) < PointHelper.Distance(startPoint2, unitPoint2)) ? unitPoint : unitPoint2);
			if (idrawObject_0 is LineTool && idrawObject_1 is CurveTool)
			{
				LineParameter lineParameter_2 = new LineParameter(lineTool.LineParam.EndPoint, unitPoint3);
				LineTool line2 = LineTool.GetLine(lineParameter_2);
				line2.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
				CurveParameter curveParameter_2 = new CurveParameter(curveTool3.CurveParam.CenterPoint, curveTool3.CurveParam.Radius, curveTool3.CurveParam.StartPoint, unitPoint3, curveTool3.CurveParam.Direction);
				CurveTool curve2 = CurveTool.GetCurve(curveParameter_2);
				curveTool3.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
				list_0.Add(line2);
				list_0.Add(curve2);
			}
			else
			{
				LineParameter lineParameter_3 = new LineParameter(lineTool.LineParam.StartPoint, unitPoint3);
				LineTool line3 = LineTool.GetLine(lineParameter_3);
				line3.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
				CurveParameter curveParameter_3 = new CurveParameter(curveTool3.CurveParam.CenterPoint, curveTool3.CurveParam.Radius, curveTool3.CurveParam.EndPoint, unitPoint3, curveTool3.CurveParam.Direction);
				CurveTool curve3 = CurveTool.GetCurve(curveParameter_3);
				curveTool3.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
				list_0.Add(line3);
				list_0.Add(curve3);
			}
			return true;
		}
		return false;
	}

	public static void UpdateCommonCutGroupId(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, CAMShapeTool camshapeTool_2)
	{
		camshapeTool_0.CommoncutGroupId = ((camshapeTool_1.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? camshapeTool_1.CommoncutGroupId : camshapeTool_2.CommoncutGroupId);
		if (camshapeTool_2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId)
		{
			(from CAMShapeTool cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects
				where cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && (cAMShapeTool.CommoncutGroupId == camshapeTool_1.CommoncutGroupId || cAMShapeTool.CommoncutGroupId == camshapeTool_2.CommoncutGroupId)
				select cAMShapeTool).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				cAMShapeTool.CommoncutGroupId = camshapeTool_0.CommoncutGroupId;
			});
		}
	}

	public static bool IsSameCommonCutGroupId(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		if (camshapeTool_0.CommoncutGroupId == camshapeTool_1.CommoncutGroupId)
		{
			return camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
		}
		return false;
	}

	public static List<IDrawObject> GetEffectingAndCornerShapes(ConnectingResult connectingResult_0, UnitPoint unitPoint_0, double double_1)
	{
		int objectIndex = connectingResult_0.ObjectIndex;
		if (objectIndex.Equals(-1))
		{
			return null;
		}
		if (!connectingResult_0.OuterCloseShapeDrawObjects.Any())
		{
			return null;
		}
		List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_0.OuterCloseShapeDrawObjects;
		IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
		List<IDrawObject> result = null;
		if (drawObject.ShapeParam.IsGeneratedObject())
		{
			int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (previousIndex < 0)
			{
				return null;
			}
			int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (nextIndex < 0)
			{
				return null;
			}
			IDrawObject drawObject2 = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
			IDrawObject drawObject3 = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
			if (drawObject2 != null && drawObject3 != null)
			{
				List<IDrawObject> list = new List<IDrawObject>();
				list.Add(drawObject2);
				list.Add(drawObject3);
				result = list;
			}
		}
		else
		{
			UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
			UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
			IDrawObject drawObject4 = null;
			IDrawObject drawObject5 = null;
			bool flag = false;
			if (startPoint.IsConnected(unitPoint_0, double_1))
			{
				flag = true;
				int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
				if (previousIndex2 < 0)
				{
					return null;
				}
				IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
				if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint, double_1))
				{
					drawObject4 = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
					drawObject5 = drawObject.CloneDrawingObjectWithSameId();
				}
			}
			else if (!flag && endPoint.IsConnected(unitPoint_0, double_1))
			{
				flag = true;
				int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
				IDrawObject idrawObject_2 = outerCloseShapeDrawObjects[nextIndex2];
				if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, double_1))
				{
					drawObject5 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
					drawObject4 = drawObject.CloneDrawingObjectWithSameId();
				}
			}
			if (!flag)
			{
				return null;
			}
			if (drawObject4 != null && drawObject5 != null)
			{
				List<IDrawObject> list2 = new List<IDrawObject>();
				list2.Add(drawObject4);
				list2.Add(drawObject5);
				result = list2;
			}
		}
		return result;
	}

	public static List<CAMShapeTool> DeletePartConnectionV2(CAMShapeTool camshapeTool_0, ConnectionData connectionData_0)
	{
		List<CloseShapeTool> list = connectionData_0.RemoveConnection(camshapeTool_0);
		if (!list.IsNullOrEmpty() && list.Count >= 2)
		{
			if (list[0] != null && list[1] != null)
			{
				CAMShapeTool camshapeTool_1 = CAMShapeTool.CreateDirectCAMShape(list[0]);
				CAMShapeTool camshapeTool_2 = CAMShapeTool.CreateDirectCAMShape(list[1]);
				if (camshapeTool_1 != null && camshapeTool_2 != null)
				{
					List<ConnectionData> list2 = camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList();
					list2.Remove(connectionData_0);
					smethod_27(camshapeTool_1, camshapeTool_2, list2);
					List<CAMShapeTool> list_ = smethod_29(camshapeTool_0);
					if (!smethod_25(list_, ref camshapeTool_1, ref camshapeTool_2))
					{
						return null;
					}
					camshapeTool_1.InvalidateOverlayGeometry();
					camshapeTool_1.UpdateMeasurementsAndLocation();
					camshapeTool_2.InvalidateOverlayGeometry();
					camshapeTool_2.UpdateMeasurementsAndLocation();
					smethod_26(camshapeTool_1);
					smethod_26(camshapeTool_2);
					List<CAMShapeTool> list3 = new List<CAMShapeTool>();
					list3.Add(camshapeTool_1);
					list3.Add(camshapeTool_2);
					return list3;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static bool smethod_25(List<CAMShapeTool> list_0, ref CAMShapeTool camshapeTool_0, ref CAMShapeTool camshapeTool_1)
	{
		if (list_0.Count == 0)
		{
			return false;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_0)
		{
			UnitPoint unitPoint_ = item.CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First();
			UnitPoint unitPoint_2 = RectangleHelper.RectangleCenterPoint(item.CurrentLocation);
			double num = LineHelper.LineAngleR(unitPoint_, unitPoint_2, 0.0);
			double mMScan = CommonConstants.MMScan;
			UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, num, mMScan, bool_0: false);
			if (!item.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_3))
			{
				unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, num + Math.PI, mMScan, bool_0: false);
			}
			if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_3))
			{
				smethod_28(camshapeTool_0, item);
				list.Add(item);
			}
			else
			{
				smethod_28(camshapeTool_1, item);
				list2.Add(item);
			}
		}
		if (!list.IsNullOrEmpty() && !list2.IsNullOrEmpty())
		{
			if (camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				CloseShapeTool closedShapeOuterLayer = list[0].CAMShapeParam.ClosedShapeOuterLayer;
				CloseShapeTool closedShapeOuterLayer2 = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
				closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
				closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(closedShapeOuterLayer2.CloseShapeParam.DrawingObjects.ToList());
				camshapeTool_0 = list[0];
			}
			else
			{
				camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = list;
			}
			if (camshapeTool_1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				CloseShapeTool closedShapeOuterLayer3 = list2[0].CAMShapeParam.ClosedShapeOuterLayer;
				CloseShapeTool closedShapeOuterLayer4 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
				closedShapeOuterLayer3.CloseShapeParam.DrawingObjects.Clear();
				closedShapeOuterLayer3.CloseShapeParam.DrawingObjects.AddRange(closedShapeOuterLayer4.CloseShapeParam.DrawingObjects.ToList());
				camshapeTool_1 = list2[0];
			}
			else
			{
				camshapeTool_1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = list2;
			}
			return true;
		}
		return false;
	}

	private static void smethod_26(CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0.Data == null)
		{
			camshapeTool_0.Data = ApplicationExtensions.GetUniqueGroupPartFileName();
			new CCAImportExport().Save(new List<IDrawObject> { camshapeTool_0 }, camshapeTool_0.Data.ToString());
		}
	}

	private static void smethod_27(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<ConnectionData> list_0)
	{
		foreach (ConnectionData item in list_0)
		{
			UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(item.ConnectionLine1.LineParam.StartPoint, item.ConnectionLine1.LineParam.EndPoint);
			if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(unitPoint_, bool_0: true))
			{
				if (camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
				{
					camshapeTool_0.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
				}
				camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
			}
			else
			{
				if (camshapeTool_1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
				{
					camshapeTool_1.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
				}
				camshapeTool_1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
			}
		}
	}

	private static void smethod_28(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange(camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects);
		camshapeTool_0.CAMShapeParam.MarkingShapes.AddRange(camshapeTool_1.CAMShapeParam.MarkingShapes);
		camshapeTool_0.CAMShapeParam.OpenShapes.AddRange(camshapeTool_1.CAMShapeParam.OpenShapes);
		camshapeTool_0.CAMShapeParam.CommonCutObjects.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects);
		camshapeTool_0.DrawingFillColor = camshapeTool_1.DrawingFillColor;
	}

	private static List<CAMShapeTool> smethod_29(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes;
	}

	[CompilerGenerated]
	private static void smethod_30(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_31(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_32(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static bool smethod_33(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static void smethod_34(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_35(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static bool smethod_36(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static void smethod_37(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_38(LineTool lineTool_0)
	{
		return lineTool_0.Clone();
	}

	[CompilerGenerated]
	private static bool smethod_39(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_40(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_41(LineTool lineTool_0)
	{
		return lineTool_0.Clone();
	}

	[CompilerGenerated]
	private static bool smethod_42(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_43(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop;
	}
}
