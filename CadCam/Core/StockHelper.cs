using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam;

public class StockHelper
{
	public class DummyUsedSheetInfo
	{
		[CompilerGenerated]
		private RectangleF rectangleF_0;

		[CompilerGenerated]
		private List<CloseShapeTool> list_0;

		[CompilerGenerated]
		private List<StockUsedSheetInfo> list_1;

		[CompilerGenerated]
		private StockUsedSheetInfo stockUsedSheetInfo_0;

		[CompilerGenerated]
		private Geometry geometry_0;

		[CompilerGenerated]
		private List<TextMarkTool> list_2;

		public RectangleF SheetRectangle
		{
			[CompilerGenerated]
			get
			{
				return rectangleF_0;
			}
			[CompilerGenerated]
			set
			{
				rectangleF_0 = value;
			}
		}

		public List<CloseShapeTool> ReusableCloseShapes
		{
			[CompilerGenerated]
			get
			{
				return list_0;
			}
			[CompilerGenerated]
			set
			{
				list_0 = value;
			}
		}

		public List<StockUsedSheetInfo> LatestStockUsedSheetInfos
		{
			[CompilerGenerated]
			get
			{
				return list_1;
			}
			[CompilerGenerated]
			set
			{
				list_1 = value;
			}
		}

		public StockUsedSheetInfo OldStockUsedSheetInfo
		{
			[CompilerGenerated]
			get
			{
				return stockUsedSheetInfo_0;
			}
			[CompilerGenerated]
			set
			{
				stockUsedSheetInfo_0 = value;
			}
		}

		public Geometry TotalUsedSheetGeometry
		{
			[CompilerGenerated]
			get
			{
				return geometry_0;
			}
			[CompilerGenerated]
			set
			{
				geometry_0 = value;
			}
		}

		public List<TextMarkTool> RemnantMarkingTextInfos
		{
			[CompilerGenerated]
			get
			{
				return list_2;
			}
			[CompilerGenerated]
			set
			{
				list_2 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1848
	{
		public RectangleF rectangleF_0;

		public double double_0;

		public bool method_0(UsedPortionTool usedPortionTool_0)
		{
			return rectangleF_0.Contains(usedPortionTool_0.BoundingBox);
		}

		public bool method_1(UsedPortionTool usedPortionTool_0)
		{
			return usedPortionTool_0.BoundingBox.IntersectsWith(rectangleF_0);
		}

		public UnitPoint method_2(UnitPoint unitPoint_0)
		{
			if (unitPoint_0.YWhole < double_0)
			{
				unitPoint_0.YWhole = double_0;
			}
			return unitPoint_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1849
	{
		public RectangleF rectangleF_0;

		public double double_0;

		public bool method_0(UsedPortionTool usedPortionTool_0)
		{
			return rectangleF_0.Contains(usedPortionTool_0.BoundingBox);
		}

		public bool method_1(UsedPortionTool usedPortionTool_0)
		{
			return usedPortionTool_0.BoundingBox.IntersectsWith(rectangleF_0);
		}

		public UnitPoint method_2(UnitPoint unitPoint_0)
		{
			if (unitPoint_0.XWhole < double_0)
			{
				unitPoint_0.XWhole = double_0;
			}
			return unitPoint_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1850
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public bool method_0(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_1(LineTool lineTool_0)
		{
			return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}
	}

	[CompilerGenerated]
	private sealed class Class1851
	{
		public List<RemnantHelper.Class2260> list_0;

		public void method_0(RemnantHelper.Class2260 class2260_0)
		{
			list_0.Remove(class2260_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1852
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1853
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1854
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision4(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private static Func<UsedPortionTool, IEnumerable<IDrawObject>> func_0;

	[CompilerGenerated]
	private static Func<UsedPortionTool, List<UnitPoint>> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_2;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IEnumerable<IDrawObject>> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_4;

	[CompilerGenerated]
	private static Func<UsedPortionTool, UsedPortionTool> func_5;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_6;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_7;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_8;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_9;

	[CompilerGenerated]
	private static Func<StockSheetInfo, int> func_10;

	[CompilerGenerated]
	private static Action<SheetInfo> action_0;

	[CompilerGenerated]
	private static Func<UsedPortionTool, UsedPortionTool> func_11;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IEnumerable<IDrawObject>> func_12;

	public static void SaveStockManager(StockManager stockManager_0)
	{
		SerializationHelper.XmlSerialize(stockManager_0, ApplicationExtensions.SheetStockHoldingFilePath());
		if (!StockManager.IsStable)
		{
			StockManager.IsStable = true;
		}
	}

	public static StockManager GetStockManager()
	{
		if (!File.Exists(ApplicationExtensions.SheetStockHoldingFilePath()))
		{
			return null;
		}
		StockManager stockManager = SerializationHelper.XmlDeserialize<StockManager>(ApplicationExtensions.SheetStockHoldingFilePath());
		if (stockManager == null)
		{
			return null;
		}
		stockManager.Validate();
		return stockManager;
	}

	public static List<UsedPortionTool> CreateUsedPortionTools(StockUsedSheetInfo stockUsedSheetInfo_0)
	{
		List<UsedPortionTool> usedPortionTools = stockUsedSheetInfo_0.UsedPortionInfo.GetUsedPortionTools();
		if (usedPortionTools != null && usedPortionTools.Count != 0)
		{
			return usedPortionTools;
		}
		return usedPortionTools;
	}

	private static void smethod_0(StockUsedSheetInfo stockUsedSheetInfo_0, ref List<UsedPortionTool> list_0, double double_0)
	{
		RectangleF rectangleF_0 = default;
		ref RectangleF reference = ref rectangleF_0;
		reference = new RectangleF(0.0, 0.0, stockUsedSheetInfo_0.Width, double_0);
		rectangleF_0.Inflate(1.0, 1.0);
		list_0.RemoveAll((UsedPortionTool usedPortionTool_0) => rectangleF_0.Contains(usedPortionTool_0.BoundingBox));
		rectangleF_0.Inflate(-1.0, -1.0);
		List<UsedPortionTool> list = list_0.Where((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.BoundingBox.IntersectsWith(rectangleF_0)).ToList();
		foreach (UsedPortionTool item in list)
		{
			IEnumerable<PolyLineTool> enumerable = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<PolyLineTool>();
			new List<List<UnitPoint>>();
			foreach (PolyLineTool item2 in enumerable)
			{
				List<UnitPoint> polylinePoints = item2.PolyLineParam.PolylinePoints;
				item2.PolyLineParam.PolylinePoints = polylinePoints.Select((UnitPoint unitPoint_0) =>
				{
					if (unitPoint_0.YWhole < double_0)
					{
						unitPoint_0.YWhole = double_0;
					}
					return unitPoint_0;
				}).ToList();
			}
		}
		foreach (UsedPortionTool item3 in list_0)
		{
			item3.MoveShape(new PointF(item3.CurrentLocation.X, item3.CurrentLocation.Y - double_0));
			item3.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
			item3.CloseShapesGeometry = null;
			item3.UpdateMeasurementsAndLocation();
		}
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), new UnitPoint(stockUsedSheetInfo_0.Width, double_0)));
		CloseShapeTool closedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle.GetPolyLine());
		UsedPortionTool usedPortionTool = new UsedPortionTool();
		usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
		usedPortionTool.MoveShape(new PointF(0.0, stockUsedSheetInfo_0.Height - double_0));
		usedPortionTool.UpdateMeasurementsAndLocation();
		list_0.Add(usedPortionTool);
	}

	private static void smethod_1(StockUsedSheetInfo stockUsedSheetInfo_0, ref List<UsedPortionTool> list_0, double double_0)
	{
		RectangleF rectangleF_0 = default;
		ref RectangleF reference = ref rectangleF_0;
		reference = new RectangleF(0.0, 0.0, double_0, stockUsedSheetInfo_0.Height);
		rectangleF_0.Inflate(1.0, 1.0);
		list_0.RemoveAll((UsedPortionTool usedPortionTool_0) => rectangleF_0.Contains(usedPortionTool_0.BoundingBox));
		rectangleF_0.Inflate(-1.0, -1.0);
		List<UsedPortionTool> list = list_0.Where((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.BoundingBox.IntersectsWith(rectangleF_0)).ToList();
		foreach (UsedPortionTool item in list)
		{
			IEnumerable<PolyLineTool> enumerable = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<PolyLineTool>();
			foreach (PolyLineTool item2 in enumerable)
			{
				List<UnitPoint> polylinePoints = item2.PolyLineParam.PolylinePoints;
				item2.PolyLineParam.PolylinePoints = polylinePoints.Select((UnitPoint unitPoint_0) =>
				{
					if (unitPoint_0.XWhole < double_0)
					{
						unitPoint_0.XWhole = double_0;
					}
					return unitPoint_0;
				}).ToList();
			}
		}
		foreach (UsedPortionTool item3 in list_0)
		{
			item3.MoveShape(new PointF(item3.CurrentLocation.X - double_0, item3.CurrentLocation.Y));
			item3.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
			item3.CloseShapesGeometry = null;
			item3.UpdateMeasurementsAndLocation();
		}
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), new UnitPoint(double_0, stockUsedSheetInfo_0.Height)));
		CloseShapeTool closedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle.GetPolyLine());
		UsedPortionTool usedPortionTool = new UsedPortionTool();
		usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
		usedPortionTool.MoveShape(new PointF(stockUsedSheetInfo_0.Width - double_0, 0.0));
		usedPortionTool.UpdateMeasurementsAndLocation();
		list_0.Add(usedPortionTool);
	}

	public static StockUsedPortionInfo CreateUsedPortionInfo(List<UsedPortionTool> list_0)
	{
		return StockUsedPortionInfo.CreateNew(list_0.SelectMany((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.UsedIDrawObjs.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone())).ToList(), list_0.Select((UsedPortionTool usedPortionTool_0) =>
		{
			List<UnitPoint> list = usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true).ToList();
			list.Reverse();
			return list;
		}).ToList());
	}

	public static StockUsedPortionInfo CreateUsedPortionInfo(List<List<UnitPoint>> list_0, List<IDrawObject> list_1)
	{
		return StockUsedPortionInfo.CreateNew(list_1, list_0);
	}

	public static StockUsedSheetInfo CreateDummyUsedSheetInfo(WPFCamCanvas wpfcamCanvas_0)
	{
		if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
		{
			return null;
		}
		UsedPortionTool usedPortionTool = new UsedPortionTool();
		List<UnitPoint> source = wpfcamCanvas_0.RemnantShape.RemnantParam.Points.ToList();
		CloseShapeTool closeShapeTool = RemnantHelper.smethod_18(wpfcamCanvas_0);
		if (closeShapeTool == null)
		{
			return null;
		}
		usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
		usedPortionTool.UsedIDrawObjs.AddRange(from idrawObject_0 in wpfcamCanvas_0.GetCamShapes().SelectMany((CAMShapeTool camshapeTool_0) => camshapeTool_0.GetDrawingObjects())
			select idrawObject_0.Clone());
		usedPortionTool.UpdateShapeLocation();
		List<UsedPortionTool> list = (from usedPortionTool_0 in wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
			select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		list.Add(usedPortionTool);
		stockUsedSheetInfo2.UsedPortionInfo = CreateUsedPortionInfo(list);
		RectangleF rectangleF = new RectangleF(0.0, 0.0 - wpfcamCanvas_0.Height, wpfcamCanvas_0.Width, wpfcamCanvas_0.Height);
		RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF.X, rectangleF.Y), new Size(rectangleF.Width, rectangleF.Height)));
		rectangleGeometry.Transform = Display.CurrentTransform as Transform;
		Geometry geometry = rectangleGeometry;
		foreach (UsedPortionTool item in list)
		{
			Geometry geometry2 = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
			geometry2.Transform = Display.CurrentTransform as Transform;
			geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
		}
		Rect bounds = geometry.Bounds;
		stockUsedSheetInfo2.Height = bounds.Height.Round(2);
		stockUsedSheetInfo2.Width = bounds.Width.Round(2);
		source.ToList();
		RectangleF rectangleF2 = new RectangleF(bounds.Left, 0.0 - bounds.Top - bounds.Height, bounds.Width, bounds.Height);
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0) - new UnitPoint(rectangleF2.Left, rectangleF2.Top);
		List<UsedPortionTool> list2 = list.ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			UsedPortionTool usedPortionTool2 = list2[num];
			if (!(usedPortionTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.FirstOrDefault() is PolyLineTool polyLineTool))
			{
				continue;
			}
			List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
			int count = polylinePoints.Count;
			for (int num2 = 0; num2 < polylinePoints.Count; num2++)
			{
				UnitPoint value = polylinePoints[num2];
				value += unitPoint;
				if (value.Y < 0.0)
				{
					value.Y = 0.0;
				}
				polylinePoints[num2] = value;
				if (value.X.LessThanInP4(0.0))
				{
					polylinePoints.RemoveAt(num2);
					num2--;
				}
				else
				{
					polylinePoints[num2] = value;
				}
			}
			if (count > polylinePoints.Count && polylinePoints.Count > 1)
			{
				UnitPoint unitPoint2 = polylinePoints.First();
				UnitPoint unitPoint3 = polylinePoints.Last();
				if (unitPoint2.X > unitPoint3.X)
				{
					polylinePoints.Reverse();
					unitPoint2 = polylinePoints.First();
					unitPoint3 = polylinePoints.Last();
				}
				if (!unitPoint2.X.EqualsInPrecision4(0.0))
				{
					polylinePoints.Insert(0, new UnitPoint(0.0, unitPoint2.YWhole));
				}
				if (!unitPoint3.X.EqualsInPrecision4(0.0))
				{
					polylinePoints.Add(new UnitPoint(0.0, unitPoint3.YWhole));
				}
				polylinePoints.Add(polylinePoints.First());
			}
			usedPortionTool2.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
			double num3 = 1.0 * CommonConstants.MMScan;
			if (usedPortionTool2.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.Area() < num3)
			{
				list2.RemoveAt(num);
				num--;
			}
		}
		stockUsedSheetInfo2.UsedPortionInfo = null;
		stockUsedSheetInfo2.UsedPortionInfo = CreateUsedPortionInfo(list2);
		return stockUsedSheetInfo2;
	}

	private static List<IDrawObject> smethod_2(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
	{
		if (list_0 != null && closeShapeTool_0 != null)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			{
				foreach (IDrawObject item in list_0.ToList())
				{
					UnitPoint unitPoint_ = item.ShapeParam.Points[0];
					if (closeShapeTool_0.IsPointInside(unitPoint_))
					{
						list.Add(item.Clone());
						list_0.Remove(item);
					}
				}
				return list;
			}
		}
		return null;
	}

	private static bool smethod_3(WPFCamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0)
	{
		StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo;
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
		MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
		Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
		int machineId = configurationSettings.MachineId;
		if (machineId <= 0)
		{
			machineId = stockUsedSheetInfo2.MachineId;
		}
		if (machineMastersMachineNames.Keys.Contains(machineId))
		{
			stockUsedSheetInfo2.MachineName = machineMastersMachineNames[machineId];
		}
		stockUsedSheetInfo2.MachineId = machineId;
		MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
		Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(machineId);
		if (materialMasterByMachineId.Keys.Contains(configurationSettings.MaterialId))
		{
			stockUsedSheetInfo2.MaterialName = materialMasterByMachineId[configurationSettings.MaterialId];
		}
		stockUsedSheetInfo2.MaterialId = configurationSettings.MaterialId;
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(configurationSettings.MaterialThicknessId);
		if (materialThicknessValue.Count > 0)
		{
			stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
		}
		stockUsedSheetInfo2.MaterialThicknessId = configurationSettings.MaterialThicknessId;
		stockUsedSheetInfo2.Code = saveRemnantInput_0.Code;
		stockUsedSheetInfo2.Date = DateTime.Now;
		stockUsedSheetInfo2.Quantity = wpfcamCanvas_0.CurrentSheetReplicateCount;
		stockUsedSheetInfo2.UserData = saveRemnantInput_0.UserData;
		stockUsedSheetInfo2.Height = saveRemnantInput_0.Height;
		stockUsedSheetInfo2.Width = saveRemnantInput_0.Width;
		StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, usedPortionInfo.UsedSheetDrawObjs.ToList());
		stockUsedPortionInfo.Save();
		stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
		stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
		stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
		stockUsedSheetInfo2.RemnantMarkingTexts = saveRemnantInput_0.RemnantMarkTextInfos;
		StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
		return true;
	}

	private static bool smethod_4(WPFCamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0, StockSheetInfo stockSheetInfo_0)
	{
		StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo;
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
		StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
		stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
		StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
		MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
		Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
		if (machineMastersMachineNames.Keys.Contains(stockSheetInfo_0.MachineId))
		{
			stockUsedSheetInfo2.MachineName = machineMastersMachineNames[stockSheetInfo_0.MachineId];
		}
		stockUsedSheetInfo2.MachineId = stockSheetInfo_0.MachineId;
		MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
		Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(stockSheetInfo_0.MachineId);
		if (materialMasterByMachineId.Keys.Contains(stockSheetInfo_0.MaterialId))
		{
			stockUsedSheetInfo2.MaterialName = materialMasterByMachineId[stockSheetInfo_0.MaterialId];
		}
		stockUsedSheetInfo2.MaterialId = stockSheetInfo_0.MaterialId;
		MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
		Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(stockSheetInfo_0.MaterialThicknessId);
		if (materialThicknessValue.Count > 0)
		{
			stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
		}
		stockUsedSheetInfo2.MaterialThicknessId = stockSheetInfo_0.MaterialThicknessId;
		stockUsedSheetInfo2.Code = saveRemnantInput_0.Code;
		stockUsedSheetInfo2.Date = DateTime.Now;
		stockUsedSheetInfo2.Quantity = wpfcamCanvas_0.CurrentSheetReplicateCount;
		stockUsedSheetInfo2.UserData = saveRemnantInput_0.UserData;
		stockUsedSheetInfo2.Height = saveRemnantInput_0.Height;
		stockUsedSheetInfo2.Width = saveRemnantInput_0.Width;
		StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, usedPortionInfo.UsedSheetDrawObjs.ToList());
		stockUsedPortionInfo.Save();
		stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
		stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
		stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
		StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
		return true;
	}

	private static RectangleF smethod_5(List<UnitPoint> list_0, double double_0, double double_1)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		list.AddRange(list_0);
		list.Add(new UnitPoint(double_0, double_1));
		UnitPoint unitPoint = new UnitPoint(list.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), list.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
		UnitPoint unitPoint2 = new UnitPoint(list.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), list.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
		double num = Math.Round(unitPoint.XWhole, 2);
		double num2 = Math.Round(unitPoint.YWhole, 2);
		double num3 = Math.Round(unitPoint2.XWhole, 2);
		double num4 = Math.Round(unitPoint2.YWhole, 2);
		return new RectangleF(num, num2, num3 - num, num4 - num2);
	}

	private static void smethod_6(List<UnitPoint> list_0, Size size_0, UnitPoint unitPoint_0)
	{
		UnitPoint unitPoint_1 = list_0.First();
		UnitPoint unitPoint_2 = list_0.Last();
		List<LineTool> list = new List<LineTool>();
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(0.0, size_0.Height))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(0.0, size_0.Height), new UnitPoint(size_0.Width, size_0.Height))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, size_0.Height), new UnitPoint(size_0.Width, 0.0))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(size_0.Width, 0.0), new UnitPoint(0.0, 0.0))));
		List<LineTool> list2 = list;
		List<UnitPoint> list3 = new List<UnitPoint>();
		LineTool lineTool = list2.FirstOrDefault((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_2, CommonConstants.IntersectionTestTolerance));
		LineTool lineTool2 = list2.FirstOrDefault((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CommonConstants.IntersectionTestTolerance));
		if (lineTool == lineTool2)
		{
			return;
		}
		List<UnitPoint> list4 = new List<UnitPoint>();
		list4.AddRange(list_0);
		list4.Add(unitPoint_0);
		if (ShapeHelper.GetDirection(list4) != CommonEnums.eArc3PDirection.kCCW)
		{
			int num = list2.IndexOf(lineTool);
			int num2 = list2.IndexOf(lineTool2);
			list3.Add(lineTool.LineParam.EndPoint);
			int num3 = (num + 1) % list2.Count;
			while (num3 != num && num3 != num2)
			{
				list3.Add(list2[num3].LineParam.EndPoint);
				num3++;
				num3 %= list2.Count;
			}
		}
		else
		{
			int num2 = list2.IndexOf(lineTool);
			int num = list2.IndexOf(lineTool2);
			list3.Add(lineTool.LineParam.StartPoint);
			int num4 = (num + 1) % list2.Count;
			while (num4 != num && num4 != num2)
			{
				list3.Add(list2[num4].LineParam.StartPoint);
				num4++;
				num4 %= list2.Count;
			}
		}
		list_0.AddRange(list3);
	}

	public static bool SaveStockUsedSheet(WPFCamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0)
	{
		if (!smethod_3(wpfcamCanvas_0, saveRemnantInput_0))
		{
			return false;
		}
		StockManager.Current.Save();
		return true;
	}

	public static bool SaveStockUsedSheet(WPFCamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0, StockSheetInfo stockSheetInfo_0)
	{
		if (!smethod_4(wpfcamCanvas_0, saveRemnantInput_0, stockSheetInfo_0))
		{
			return false;
		}
		StockManager.Current.Save();
		return true;
	}

	public static int GetNewStockSheetId()
	{
		if (!StockManager.IsStable)
		{
			return 1;
		}
		StockManager current = StockManager.Current;
		if (current.StockSheetInfos.Count == 0)
		{
			return 1;
		}
		return current.StockSheetInfos.Max((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId) + 1;
	}

	public static StockSheetInfo FindStockSheetInfo(int int_0)
	{
		if (int_0 <= 0)
		{
			return null;
		}
		return StockManager.Current.FindStockSheetInfo(int_0);
	}

	public static bool IsStockUsedSheetId(int int_0)
	{
		return FindStockSheetInfo(int_0) is StockUsedSheetInfo;
	}

	public static void UpdateSheetStock(WPFCamCanvas wpfcamCanvas_0, bool bool_0)
	{
		List<SheetInfo> list = new List<SheetInfo>();
		if (bool_0)
		{
			SheetInfo sheetInfo_ = new SheetInfo();
			if (!SheetHelper.LoadSheet(wpfcamCanvas_0.CurrentSheetName, out sheetInfo_))
			{
				return;
			}
			if (sheetInfo_.StockSheetId > -1 && !sheetInfo_.IsStockSheetQtyUpdated)
			{
				list.Add(sheetInfo_);
			}
		}
		else
		{
			foreach (string multiSheetFileName in wpfcamCanvas_0.MultiSheetFileNames)
			{
				SheetInfo sheetInfo_2 = new SheetInfo();
				if (SheetHelper.LoadSheet(multiSheetFileName, out sheetInfo_2))
				{
					if (sheetInfo_2.StockSheetId != -1 && !sheetInfo_2.IsStockSheetQtyUpdated)
					{
						list.Add(sheetInfo_2);
					}
					continue;
				}
				return;
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == MessageBoxResult.Yes)
		{
			StockManager current2 = StockManager.Current;
			current2.UpdateSheetInfo(list);
			list.ForEach((SheetInfo sheetInfo) =>
			{
				sheetInfo.IsStockSheetQtyUpdated = true;
				SheetHelper.SaveSheet(sheetInfo);
			});
			wpfcamCanvas_0.IsStockSheetQtyUpdated = true;
			Common.ShowMessage(CommonFunction.GetUIMessage("SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT"), CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
		else
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT"), CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
	}

	internal static DummyUsedSheetInfo smethod_7(WPFCamCanvas wpfcamCanvas_0)
	{
		if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
		{
			return null;
		}
		if (wpfcamCanvas_0.RemnantShapes == null)
		{
			return null;
		}
		List<UsedPortionTool> list = (from usedPortionTool_0 in wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
			select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
		List<RemnantHelper.Class2260> list_0 = RemnantHelper.smethod_19(wpfcamCanvas_0.CanvasRect, wpfcamCanvas_0.GetCamShapes().ToList(), wpfcamCanvas_0.RemnantShapes, list);
		if (list_0 != null && list_0.Count != 0)
		{
			List<IDrawObject> list_1 = wpfcamCanvas_0.GetCamShapes().SelectMany((CAMShapeTool camshapeTool_0) => camshapeTool_0.GetDrawingObjects()).ToList();
			RectangleF rectangleF = new RectangleF(0.0, 0.0 - wpfcamCanvas_0.Height, wpfcamCanvas_0.Width, wpfcamCanvas_0.Height);
			RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(new Point(rectangleF.X, rectangleF.Y), new Size(rectangleF.Width, rectangleF.Height)));
			rectangleGeometry.Transform = Display.CurrentTransform as Transform;
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			List<StockUsedSheetInfo> list3 = new List<StockUsedSheetInfo>();
			Geometry geometry = rectangleGeometry.Clone();
			for (int num = 0; num < list_0.Count; num++)
			{
				RemnantHelper.Class2260 @class = list_0[num];
				List<RemnantHelper.Class2260> list4 = smethod_8(@class, list_0);
				List<CloseShapeTool> list_2 = @class.List_0;
				CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
				if (list_2 == null || closeShapeTool_ == null)
				{
					continue;
				}
				geometry = Geometry.Combine(geometry, closeShapeTool_.CloseShapeGeometry.Clone(), GeometryCombineMode.Exclude, Transform.Identity);
				RectangleF boundingBox = closeShapeTool_.BoundingBox;
				List<UsedPortionTool> list5 = new List<UsedPortionTool>();
				List<UsedPortionTool> list6 = smethod_10(list_2, list_1);
				if (list6 != null)
				{
					list5.AddRange(list6);
				}
				StockUsedSheetInfo stockUsedSheetInfo = new StockUsedSheetInfo();
				stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
				stockUsedSheetInfo.UsedPortionInfo = CreateUsedPortionInfo(list5);
				stockUsedSheetInfo.Height = boundingBox.Height.Round(2);
				stockUsedSheetInfo.Width = boundingBox.Width.Round(2);
				stockUsedSheetInfo.RemainingSheetBoundingBox = boundingBox;
				StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
				list3.Add(stockUsedSheetInfo2);
				list2.Add(closeShapeTool_);
				if (list4 != null && list4.Count > 0)
				{
					list4.ForEach((RemnantHelper.Class2260 class2260_0) =>
					{
						list_0.Remove(class2260_0);
					});
				}
				if (wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
				{
					continue;
				}
				stockUsedSheetInfo2.RemnantMarkingTexts = new List<RemnantTextMarkInfo>();
				foreach (TextMarkTool remanantMarkingText in wpfcamCanvas_0.RemanantMarkingTexts)
				{
					RemnantTextMarkInfo remnantTextMarkInfo = new RemnantTextMarkInfo();
					remnantTextMarkInfo.TextInputParameter = remanantMarkingText.TextMarkToolParam.TextInputParameter;
					remnantTextMarkInfo.Location = remanantMarkingText.TextMarkToolParam.Location;
					RemnantTextMarkInfo item = remnantTextMarkInfo;
					stockUsedSheetInfo2.RemnantMarkingTexts.Add(item);
				}
			}
			StockUsedSheetInfo oldStockUsedSheetInfo = null;
			if (list != null && list.Count > 0)
			{
				Geometry geometry2 = rectangleGeometry.Clone();
				foreach (UsedPortionTool item2 in list)
				{
					Geometry geometry3 = item2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.Clone();
					geometry3.Transform = Display.CurrentTransform as Transform;
					geometry2 = Geometry.Combine(geometry2, geometry3, GeometryCombineMode.Exclude, Transform.Identity);
					geometry = Geometry.Combine(geometry, geometry3, GeometryCombineMode.Union, Transform.Identity);
				}
				Rect bounds = geometry2.Bounds;
				RectangleF rectangleF2 = new RectangleF(bounds.Left, 0.0 - bounds.Top - bounds.Height, bounds.Width, bounds.Height);
				UnitPoint unitPoint = new UnitPoint(0.0, 0.0) - new UnitPoint(rectangleF2.Left.RoundToThreePrecision(), rectangleF2.Top.RoundToThreePrecision());
				List<UsedPortionTool> list7 = list.ToList();
				for (int num2 = 0; num2 < list7.Count; num2++)
				{
					UsedPortionTool usedPortionTool = list7[num2];
					if (!(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.FirstOrDefault() is PolyLineTool polyLineTool))
					{
						continue;
					}
					List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
					int count = polylinePoints.Count;
					for (int num3 = 0; num3 < polylinePoints.Count; num3++)
					{
						UnitPoint value = polylinePoints[num3];
						value += unitPoint;
						if (value.Y < 0.0)
						{
							value.Y = 0.0;
						}
						polylinePoints[num3] = value;
						if (value.X.LessThanInP4(0.0))
						{
							polylinePoints.RemoveAt(num3);
							num3--;
						}
						else
						{
							polylinePoints[num3] = value;
						}
					}
					if (count > polylinePoints.Count && polylinePoints.Count > 1)
					{
						UnitPoint unitPoint2 = polylinePoints.First();
						UnitPoint unitPoint3 = polylinePoints.Last();
						if (unitPoint2.X > unitPoint3.X)
						{
							polylinePoints.Reverse();
							unitPoint2 = polylinePoints.First();
							unitPoint3 = polylinePoints.Last();
						}
						if (!unitPoint2.X.EqualsInPrecision4(0.0))
						{
							polylinePoints.Insert(0, new UnitPoint(0.0, unitPoint2.YWhole));
						}
						if (!unitPoint3.X.EqualsInPrecision4(0.0))
						{
							polylinePoints.Add(new UnitPoint(0.0, unitPoint3.YWhole));
						}
						polylinePoints.Add(polylinePoints.First());
					}
					usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
					double num4 = 1.0 * CommonConstants.MMScan;
					if (usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.Area() < num4)
					{
						list7.RemoveAt(num2);
						num2--;
					}
				}
				StockUsedSheetInfo stockUsedSheetInfo3 = new StockUsedSheetInfo();
				stockUsedSheetInfo3.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
				stockUsedSheetInfo3.UsedPortionInfo = CreateUsedPortionInfo(list7);
				stockUsedSheetInfo3.Height = bounds.Height.Round(2);
				stockUsedSheetInfo3.Width = bounds.Width.Round(2);
				oldStockUsedSheetInfo = stockUsedSheetInfo3;
			}
			if (!wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
			{
				new RemnantTextMarkInfo();
			}
			DummyUsedSheetInfo dummyUsedSheetInfo = new DummyUsedSheetInfo();
			dummyUsedSheetInfo.SheetRectangle = new RectangleF(0.0, 0.0, wpfcamCanvas_0.Width, wpfcamCanvas_0.Height);
			dummyUsedSheetInfo.ReusableCloseShapes = list2;
			dummyUsedSheetInfo.LatestStockUsedSheetInfos = list3;
			dummyUsedSheetInfo.OldStockUsedSheetInfo = oldStockUsedSheetInfo;
			dummyUsedSheetInfo.TotalUsedSheetGeometry = geometry;
			dummyUsedSheetInfo.RemnantMarkingTextInfos = wpfcamCanvas_0.RemanantMarkingTexts;
			return dummyUsedSheetInfo;
		}
		return null;
	}

	private static List<RemnantHelper.Class2260> smethod_8(RemnantHelper.Class2260 class2260_0, List<RemnantHelper.Class2260> list_0)
	{
		if (class2260_0 != null && list_0 != null && list_0.Count != 0 && list_0.Count != 1)
		{
			List<RemnantHelper.Class2260> list = new List<RemnantHelper.Class2260>();
			Geometry geometry = class2260_0.CloseShapeTool_0.CloseShapeGeometry.Clone();
			{
				foreach (RemnantHelper.Class2260 item in list_0)
				{
					if (item != class2260_0)
					{
						Geometry geometry2 = item.CloseShapeTool_0.CloseShapeGeometry.Clone();
						IntersectionDetail intersectionDetail = geometry.FillContainsWithDetail(geometry2, 0.0, ToleranceType.Absolute);
						if (intersectionDetail == IntersectionDetail.Intersects)
						{
							list.Add(item);
						}
					}
				}
				return list;
			}
		}
		return null;
	}

	private static UsedPortionTool smethod_9(RectangleF rectangleF_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_0)
	{
		if (!(closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault() is PolyLineTool polyLineTool))
		{
			return null;
		}
		List<UnitPoint> list = polyLineTool.PolyLineParam.PolylinePoints.ToList();
		int count = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			UnitPoint value = list[i];
			if (value.Y < rectangleF_0.Top)
			{
				value.Y = rectangleF_0.Top;
			}
			if (value.Y > rectangleF_0.Bottom)
			{
				value.Y = rectangleF_0.Bottom;
			}
			list[i] = value;
			if (value.X.LessThanInP4(rectangleF_0.Left))
			{
				list.RemoveAt(i);
				i--;
			}
			else if (value.X.GreaterThanInP4(rectangleF_0.Right))
			{
				list.RemoveAt(i);
				i--;
			}
			else
			{
				list[i] = value;
			}
		}
		if (count > list.Count && list.Count > 1)
		{
			UnitPoint unitPoint_ = list.First();
			UnitPoint unitPoint_2 = list.Last();
			while (unitPoint_.EqualsInPrecision4(unitPoint_2))
			{
				list.RemoveAt(list.Count - 1);
				unitPoint_2 = list.Last();
			}
			if (unitPoint_.X > unitPoint_2.X)
			{
				list.Reverse();
				unitPoint_ = list.First();
				unitPoint_2 = list.Last();
			}
			if (!unitPoint_.X.EqualsInPrecision4(rectangleF_0.Left))
			{
				UnitPoint unitPoint_3 = default;
				ref UnitPoint reference = ref unitPoint_3;
				reference = new UnitPoint(rectangleF_0.Left, unitPoint_.YWhole);
				if (!list.Any((UnitPoint unitPoint_6) => unitPoint_6.EqualsInPrecision4(unitPoint_3)))
				{
					list.Insert(0, unitPoint_3);
				}
			}
			if (!unitPoint_2.X.EqualsInPrecision4(rectangleF_0.Right))
			{
				UnitPoint unitPoint_4 = default;
				ref UnitPoint reference2 = ref unitPoint_4;
				reference2 = new UnitPoint(rectangleF_0.Right, unitPoint_2.YWhole);
				if (!list.Any((UnitPoint unitPoint_6) => unitPoint_6.EqualsInPrecision4(unitPoint_4)))
				{
					list.Insert(0, unitPoint_4);
				}
			}
			List<UnitPoint> list2 = new List<UnitPoint>();
			list2.Add(new UnitPoint(rectangleF_0.Left, rectangleF_0.Top));
			list2.Add(new UnitPoint(rectangleF_0.Left, rectangleF_0.Bottom));
			list2.Add(new UnitPoint(rectangleF_0.Right, rectangleF_0.Bottom));
			list2.Add(new UnitPoint(rectangleF_0.Right, rectangleF_0.Top));
			foreach (UnitPoint item in list2.ToList())
			{
				if (closeShapeTool_1.IsPointOnOrInside(item))
				{
					list2.Remove(item);
				}
			}
			list2.Reverse();
			using (List<UnitPoint>.Enumerator enumerator2 = list2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Func<UnitPoint, bool> func = null;
					UnitPoint unitPoint_5 = enumerator2.Current;
					func = (UnitPoint unitPoint_6) => unitPoint_6.EqualsInPrecision4(unitPoint_5);
					if (list.Any(func))
					{
						continue;
					}
					for (int num = 0; num < list.Count; num++)
					{
						UnitPoint unitPoint = list[num];
						int nextIndex = ShapeHelper.GetNextIndex(num, list.Count);
						UnitPoint unitPoint2 = list[nextIndex];
						UnitPoint unitPoint3 = unitPoint_5;
						if (unitPoint3.X.EqualsInPrecision4(unitPoint.X))
						{
							UnitPoint unitPoint4 = unitPoint_5;
							if (unitPoint4.Y.EqualsInPrecision4(unitPoint2.Y))
							{
								list.Insert(nextIndex, unitPoint_5);
								break;
							}
						}
						UnitPoint unitPoint5 = unitPoint_5;
						if (unitPoint5.X.EqualsInPrecision4(unitPoint2.X))
						{
							UnitPoint unitPoint6 = unitPoint_5;
							if (unitPoint6.Y.EqualsInPrecision4(unitPoint.Y))
							{
								list.Insert(nextIndex, unitPoint_5);
								break;
							}
						}
					}
				}
			}
			list.Add(list.First());
		}
		polyLineTool.PolyLineParam.PolylinePoints = list;
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
		closeShapeTool_0.ForceUpdate();
		double num2 = 1.0 * CommonConstants.MMScan;
		if (closeShapeTool_0.BoundingBox.Area() < num2)
		{
			return null;
		}
		UsedPortionTool usedPortionTool = new UsedPortionTool();
		usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
		List<IDrawObject> list3 = smethod_2(list_0, closeShapeTool_0);
		if (list3 != null)
		{
			usedPortionTool.UsedIDrawObjs.AddRange(list3);
		}
		usedPortionTool.UpdateShapeLocation();
		return usedPortionTool;
	}

	internal static List<UsedPortionTool> smethod_10(List<CloseShapeTool> list_0, List<IDrawObject> list_1)
	{
		List<UsedPortionTool> list = new List<UsedPortionTool>();
		double num = 1.0 * CommonConstants.MMScan;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].BoundingBox.Area() < num)
			{
				list_0.RemoveAt(i);
				i--;
			}
		}
		if (list_0.Count == 0)
		{
			return null;
		}
		foreach (CloseShapeTool item in list_0)
		{
			UsedPortionTool usedPortionTool = new UsedPortionTool();
			usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = item;
			List<IDrawObject> list2 = smethod_2(list_1, item);
			if (list2 != null)
			{
				usedPortionTool.UsedIDrawObjs.AddRange(list2);
			}
			usedPortionTool.UpdateShapeLocation();
			list.Add(usedPortionTool);
		}
		return list;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_11(UsedPortionTool usedPortionTool_0)
	{
		return usedPortionTool_0.UsedIDrawObjs.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone());
	}

	[CompilerGenerated]
	private static List<UnitPoint> smethod_12(UsedPortionTool usedPortionTool_0)
	{
		List<UnitPoint> list = usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true).ToList();
		list.Reverse();
		return list;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_13(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_14(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.GetDrawingObjects();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_15(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static UsedPortionTool smethod_16(UsedPortionTool usedPortionTool_0)
	{
		return usedPortionTool_0.Clone() as UsedPortionTool;
	}

	[CompilerGenerated]
	private static double smethod_17(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_18(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_19(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_20(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static int smethod_21(StockSheetInfo stockSheetInfo_0)
	{
		return stockSheetInfo_0.StockSheetInfoId;
	}

	[CompilerGenerated]
	private static void smethod_22(SheetInfo sheetInfo_0)
	{
		sheetInfo_0.IsStockSheetQtyUpdated = true;
		SheetHelper.SaveSheet(sheetInfo_0);
	}

	[CompilerGenerated]
	private static UsedPortionTool smethod_23(UsedPortionTool usedPortionTool_0)
	{
		return usedPortionTool_0.Clone() as UsedPortionTool;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_24(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.GetDrawingObjects();
	}
}
