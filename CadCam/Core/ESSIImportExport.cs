using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;


namespace SteelsCAM.CadCam;

public partial class ESSIImportExport : Interface0
{
	[CompilerGenerated]
	private sealed class Class2124
	{
		public List<IDrawObject> list_0;

		public void method_0(EssiCloseShape essiCloseShape_0)
		{
			list_0.AddRange(essiCloseShape_0.GetAllDrawingObjects());
		}
	}

	[CompilerGenerated]
	private sealed class Class2125
	{
		public EssiHeaderDetail essiHeaderDetail_0;

		public List<EssiCloseShape> list_0;

		public void method_0(EssiCloseShape essiCloseShape_0)
		{
			list_0.Remove(essiCloseShape_0);
		}

		public bool method_1(KeyValuePair<int, string> keyValuePair_0)
		{
			return keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase);
		}

		public bool method_2(KeyValuePair<int, string> keyValuePair_0)
		{
			return keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase);
		}

		public bool method_3(KeyValuePair<int, string> keyValuePair_0)
		{
			return keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase);
		}

		public bool method_4(KeyValuePair<int, string> keyValuePair_0)
		{
			return keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase);
		}

		public bool method_5(KeyValuePair<int, double> keyValuePair_0)
		{
			return keyValuePair_0.Value == essiHeaderDetail_0.MaterialThickness.Value;
		}
	}

	[CompilerGenerated]
	private sealed class Class2126
	{
		public Class2125 class2125_0;

		public string string_0;

		public bool method_0(EssiCloseShape essiCloseShape_0)
		{
			return essiCloseShape_0.CamShapeId == string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2127
	{
		public CAMShapeTool camshapeTool_0;

		public void method_0(EssiCloseShape essiCloseShape_0)
		{
			essiCloseShape_0.LeadInOutPoint.CamShape = camshapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2128
	{
		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			switch (idrawObject_0.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = idrawObject_0 as LineTool;
				if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleTool circleTool = idrawObject_0 as CircleTool;
				UnitPoint unitPoint = circleTool.CircleParam.CenterPoint.Add(new UnitPoint(circleTool.CircleParam.Radius, 0.0));
				if (unitPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && unitPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = idrawObject_0 as ArcTool;
				if (arcTool.ArcParam.StartPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && arcTool.ArcParam.StartPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			}
			return false;
		}
	}

	public const string CommentStart = "3";

	public const string CommentEnd = "4";

	public const string LeadInStart = "5";

	public const string LeadInEnd = "6";

	public const string CuttingStart = "7";

	public const string CuttingEnd = "8";

	public const string MarkingStart = "9";

	public const string MarkingEnd = "10";

	private const string string_0 = "78";

	private const string string_1 = "77";

	private const string string_2 = "39";

	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_4;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_5;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_6;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_7;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_8;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_9;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_10;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_11;

	[CompilerGenerated]
	private static Func<EssiCloseShape, string> func_12;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_2;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<UnitPoint>> func_13;

	public CancellationToken CancellationToken_0
	{
		[CompilerGenerated]
		get
		{
			return cancellationToken_0;
		}
		[CompilerGenerated]
		set
		{
			cancellationToken_0 = value;
		}
	}

	public List<IDrawObject> Open(string FileName)
	{
		List<LeadPoint> list_ = new List<LeadPoint>();
		List<EssiCloseShape> list = method_3(FileName, ref list_, out var _);
		List<IDrawObject> list_2 = new List<IDrawObject>();
		list.ForEach((EssiCloseShape essiCloseShape_0) =>
		{
			list_2.AddRange(essiCloseShape_0.GetAllDrawingObjects());
		});
		return list_2;
	}

	public List<CAMShapeTool> OpenCamShapes(string string_3)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		try
		{
			EssiHeaderDetail essiHeaderDetail_ = new EssiHeaderDetail();
			List<LeadPoint> list_ = new List<LeadPoint>();
			List<EssiCloseShape> list2 = method_3(string_3, ref list_, out essiHeaderDetail_);
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			List<CloseShapeTool> list6 = new List<CloseShapeTool>();
			foreach (EssiCloseShape item in list2)
			{
				if (item.OperationMode == CommonEnums.eOperationMode.Marking)
				{
					list5.AddRange(item.GetMarkingShapes());
					continue;
				}
				if (item.OperationMode == CommonEnums.eOperationMode.OpenShape)
				{
					list6.AddRange(item.GetOpenShapes());
					continue;
				}
				if (item.IsInnerShape())
				{
					CloseShapeTool closeShape = item.GetCloseShape();
					list4.Add(closeShape);
					continue;
				}
				CloseShapeTool closeShape2 = item.GetCloseShape();
				list4.Add(closeShape2);
				CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list4, list5, list6);
				if (!string.IsNullOrEmpty(item.CamShapeId))
				{
					cAMShapeTool.Id = item.CamShapeId;
				}
				list4.Clear();
				list5.Clear();
				list6.Clear();
				list3.Add(cAMShapeTool);
			}
			Dictionary<string, CAMShapeTool> dictionary = new Dictionary<string, CAMShapeTool>();
			foreach (CAMShapeTool item2 in list3)
			{
				if (item2.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					item2.UpdateMeasurementsAndLocation();
				}
				item2.UniqueID = IDrawObject.GenerateNewID("UID");
				string empty = string.Empty;
				string text;
				if (dictionary.ContainsKey(item2.Id))
				{
					text = dictionary[item2.Id].Data as string;
					empty = dictionary[item2.Id].DrawingFillColor;
					item2.Data = text;
					item2.DrawingFillColor = empty;
				}
				else
				{
					text = ApplicationExtensions.GetUniqueTmpStandardPartFileName();
					empty = ShapeHelper.CreateRandomColor();
					item2.Data = text;
					item2.DrawingFillColor = empty;
					dictionary.Add(item2.Id, item2);
				}
				new CCAImportExport().Save(new List<IDrawObject> { item2 }, text);
				item2.IsSelected = false;
				list.Add(item2);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list;
	}

	private List<CAMShapeTool> method_0(List<IDrawObject> list_0)
	{
		double double_ = 0.1;
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_0, double_, bool_0: false, bool_1: false);
		if (closedShape.Count == 0)
		{
			return new List<CAMShapeTool>();
		}
		List<CloseShapeTool> openShapes = OpenShapeHelper.GetOpenShapes(list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList());
		List<CloseShapeTool> markingShapes = MarkingHelper.GetMarkingShapes(list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList());
		closedShape.AddRange(openShapes);
		closedShape.AddRange(markingShapes);
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CloseShapeTool> list2 = closedShape.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea).ToList();
		int num;
		for (num = 0; num < list2.Count; num++)
		{
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			CloseShapeTool closeShapeTool = list2[num];
			if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Circle && closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.PolyLine)
			{
				list2.RemoveAt(num);
				num--;
			}
			else
			{
				list3.Add(closeShapeTool);
				for (int num2 = num + 1; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool2 = list2[num2];
					if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && (closeShapeTool.BoundingBox.Contains(closeShapeTool2.BoundingBox) || closeShapeTool2.BoundingBox.Contains(closeShapeTool.BoundingBox) || closeShapeTool2.OperationMode.Mode != CommonEnums.eOperationMode.Cutting))
					{
						list3.Add(closeShapeTool2);
						list2.RemoveAt(num2);
						num2--;
					}
				}
				list2.RemoveAt(num);
				num--;
				if (list3.Count > 0)
				{
					List<CAMShapeTool> list4 = method_1(list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
					if (list4.Count > 0)
					{
						foreach (CAMShapeTool item in list4.OrderBy((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingArea))
						{
							List<CloseShapeTool> list5 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking).ToList();
							foreach (CloseShapeTool item2 in list5)
							{
								if (item.BoundingBox.Contains(item2.BoundingBox))
								{
									list3.Remove(item2);
									item.CAMShapeParam.MarkingShapes.Add(item2);
								}
							}
							List<CloseShapeTool> list6 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
							foreach (CloseShapeTool item3 in list6)
							{
								if (item.BoundingBox.Contains(item3.BoundingBox))
								{
									list3.Remove(item3);
									item.CAMShapeParam.OpenShapes.Add(item3);
								}
							}
							list.Add(item);
						}
						IEnumerable<CloseShapeTool> collection = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking);
						IEnumerable<CloseShapeTool> collection2 = list3.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape);
						list.Last().CAMShapeParam.MarkingShapes.AddRange(collection);
						list.Last().CAMShapeParam.OpenShapes.AddRange(collection2);
					}
				}
			}
		}
		return list;
	}

	private List<CAMShapeTool> method_1(List<CloseShapeTool> list_0)
	{
		List<List<CloseShapeTool>> list = new List<List<CloseShapeTool>>();
		List<CloseShapeTool> list2 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingBox.Area()).ToList();
		while (list2.Count > 0)
		{
			CloseShapeTool closeShapeTool = list2[0];
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			list3.Add(closeShapeTool);
			List<CloseShapeTool> list4 = list3;
			list2.RemoveAt(0);
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			for (int num = 0; num < list2.Count; num++)
			{
				CloseShapeTool closeShapeTool2 = list2[num];
				if (!closeShapeTool.IsPointInside(closeShapeTool2.CloseShapeParam.Points[0]))
				{
					list5.Add(closeShapeTool2);
					continue;
				}
				list4.Add(closeShapeTool2);
				list2.RemoveAt(num);
				int num2;
				for (num2 = 0; num2 < list2.Count; num2++)
				{
					CloseShapeTool closeShapeTool3 = list2[num2];
					if (closeShapeTool2.IsPointInside(closeShapeTool3.CloseShapeParam.Points[0]))
					{
						list5.Add(closeShapeTool3);
					}
					else
					{
						list4.Add(closeShapeTool3);
					}
					list2.RemoveAt(num2);
					num2--;
				}
				num--;
			}
			list.Add(list4);
			list2 = list5;
		}
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		foreach (List<CloseShapeTool> item in list)
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(item.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
			if (cAMShapeTool != null)
			{
				if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					list6.Add(cAMShapeTool);
				}
				continue;
			}
			return new List<CAMShapeTool>();
		}
		return list6;
	}

	public bool Open(string string_3, ref WPFCamCanvas wpfcamCanvas_0, ref bool bool_0)
	{
		try
		{
			List<LeadPoint> list_ = new List<LeadPoint>();
			List<LeadPoint> list = new List<LeadPoint>();
			List<LeadPoint> list2 = new List<LeadPoint>();
			List<LeadPoint> list3 = new List<LeadPoint>();
			List<LeadPoint> list4 = new List<LeadPoint>();
			bool flag = false;
			ToolPath toolPath = new ToolPath(wpfcamCanvas_0);
			List<EssiCloseShape> list_2 = method_3(string_3, ref list_, out var essiHeaderDetail_0);
			List<CAMShapeTool> list_3 = new List<CAMShapeTool>();
			bool bool_1 = false;
			if (!list_2.IsNullOrEmpty() && list_2.FirstOrDefault().CamShapeId.Contains("|"))
			{
				flag = true;
			}
			if (flag)
			{
				List<IGrouping<string, EssiCloseShape>> list5 = (from essiCloseShape_0 in list_2
					group essiCloseShape_0 by essiCloseShape_0.CamShapeId).ToList();
				if (list5 != null)
				{
					for (int num = 0; num < list5.Count; num++)
					{
						IGrouping<string, EssiCloseShape> source = list5[num];
						List<EssiCloseShape> list6 = source.ToList();
						if (!list6.IsNullOrEmpty())
						{
							List<CAMShapeTool> list7 = ProcessEssiCloseShapeToCreateCamShapes(list6, flag, out bool_1);
							if (!list7.IsNullOrEmpty())
							{
								list_3.AddRange(list7);
							}
						}
					}
				}
			}
			else
			{
				int num2 = 0;
				while (num2 < list_2.Count)
				{
					string string_4 = list_2[0].CamShapeId;
					List<EssiCloseShape> list8 = list_2.Where((EssiCloseShape essiCloseShape_0) => essiCloseShape_0.CamShapeId == string_4).ToList();
					list8.ForEach((EssiCloseShape essiCloseShape_0) =>
					{
						list_2.Remove(essiCloseShape_0);
					});
					List<CAMShapeTool> list9 = ProcessEssiCloseShapeToCreateCamShapes(list8, bool_0: false, out bool_1);
					if (!list9.IsNullOrEmpty())
					{
						list_3.AddRange(list9);
					}
				}
			}
			wpfcamCanvas_0.DataModel.DeleteAllObject();
			Dictionary<string, CAMShapeTool> dictionary = new Dictionary<string, CAMShapeTool>();
			foreach (CAMShapeTool item in list_3)
			{
				if (item.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					item.UpdateMeasurementsAndLocation();
				}
				item.UniqueID = IDrawObject.GenerateNewID("UID");
				string empty = string.Empty;
				string text;
				if (dictionary.ContainsKey(item.Id))
				{
					text = dictionary[item.Id].Data as string;
					empty = dictionary[item.Id].DrawingFillColor;
					item.Data = text;
					item.DrawingFillColor = empty;
				}
				else
				{
					text = ApplicationExtensions.GetUniqueTmpStandardPartFileName();
					empty = ShapeHelper.CreateRandomColor();
					item.Data = text;
					item.DrawingFillColor = empty;
					dictionary.Add(item.Id, item);
				}
				new CCAImportExport().Save(new List<IDrawObject> { item }, text);
				wpfcamCanvas_0.DataModel.AddObject(item);
			}
			bool_0 = bool_1;
			toolPath.AddRange(list_);
			foreach (LeadPoint item2 in toolPath)
			{
				if (item2 is MarkingShapeLeadPoint)
				{
					list.Add(item2);
				}
				else if (item2 is OpenShapeLeadPoint)
				{
					list2.Add(item2);
				}
				else if (item2 is InnerCloseShapeLeadPoint)
				{
					list3.Add(item2);
				}
				else if (item2 is OuterCloseShapeLeadPoint)
				{
					list4.Add(item2);
				}
			}
			smethod_22(ref list_3, ref wpfcamCanvas_0, list, list2, list3, list4);
			if (essiHeaderDetail_0 != null)
			{
				Configuration configuration = Configuration.GetConfiguration();
				if (essiHeaderDetail_0.SheetWidth.HasValue && essiHeaderDetail_0.SheetHeight.HasValue)
				{
					SheetHelper.SetCanvasSize(wpfcamCanvas_0, essiHeaderDetail_0.SheetWidth.Value, essiHeaderDetail_0.SheetHeight.Value);
					wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(essiHeaderDetail_0.SheetWidth.Value, essiHeaderDetail_0.SheetHeight.Value));
				}
				else
				{
					RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(((IEnumerable<IDrawObject>)list_3).ToList());
					SheetHelper.SetCanvasSize(wpfcamCanvas_0, fullBoundingRectangle.Width, fullBoundingRectangle.Height);
					wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle.Width, fullBoundingRectangle.Height));
				}
				if (!string.IsNullOrEmpty(essiHeaderDetail_0.MaterialName))
				{
					MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
					Dictionary<int, string> materialMastersMaterialNames = materialMasterDataProvider.GetMaterialMastersMaterialNames();
					if (Enumerable.Count(materialMastersMaterialNames, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase)) > 0)
					{
						configuration.MaterialId = materialMastersMaterialNames.First((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase)).Key;
						if (!string.IsNullOrEmpty(essiHeaderDetail_0.MaterialType))
						{
							MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
							Dictionary<int, string> materialTypeNames = materialTypeDataProvider.GetMaterialTypeNames(configuration.MaterialId);
							if (Enumerable.Count(materialTypeNames, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase)) > 0)
							{
								configuration.MaterialTypeId = materialTypeNames.First((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase)).Key;
								if (essiHeaderDetail_0.MaterialThickness.HasValue)
								{
									MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
									Dictionary<int, double> materialThicknessValues = materialThicknessDataProvider.GetMaterialThicknessValues(configuration.MaterialId, configuration.MaterialTypeId);
									if (materialThicknessValues.ContainsValue(essiHeaderDetail_0.MaterialThickness.Value))
									{
										configuration.MaterialThicknessId = materialThicknessValues.First((KeyValuePair<int, double> keyValuePair_0) => keyValuePair_0.Value == essiHeaderDetail_0.MaterialThickness.Value).Key;
									}
								}
							}
						}
					}
				}
				if (essiHeaderDetail_0.CuttingOffset.HasValue)
				{
					configuration.CuttingOffset = essiHeaderDetail_0.CuttingOffset.Value;
				}
				wpfcamCanvas_0.UpdateOriginPoint(essiHeaderDetail_0.OriginPoint);
			}
			else
			{
				RectangleF fullBoundingRectangle2 = RectangleHelper.GetFullBoundingRectangle(((IEnumerable<IDrawObject>)list_3).ToList());
				SheetHelper.SetCanvasSize(wpfcamCanvas_0, fullBoundingRectangle2.Width, fullBoundingRectangle2.Height);
				wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle2.Width, fullBoundingRectangle2.Height));
			}
			wpfcamCanvas_0.ToolPath.Clear();
			wpfcamCanvas_0.DeselectShapes();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
		wpfcamCanvas_0.DoInvalidate();
		return true;
	}

	public List<CAMShapeTool> ProcessEssiCloseShapeToCreateCamShapes(List<EssiCloseShape> list_0, bool bool_0, out bool bool_1)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		bool_1 = false;
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		List<EssiCloseShape> list5 = new List<EssiCloseShape>();
		string empty = string.Empty;
		foreach (EssiCloseShape item in list_0)
		{
			empty = item.CamShapeId;
			if (bool_0)
			{
				string[] array = item.CamShapeId.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				empty = array[0];
			}
			if (item.OperationMode == CommonEnums.eOperationMode.Marking)
			{
				list3.AddRange(item.GetMarkingShapes());
				list5.Add(item);
				continue;
			}
			if (item.OperationMode == CommonEnums.eOperationMode.OpenShape)
			{
				list4.AddRange(item.GetOpenShapes());
				list5.Add(item);
				continue;
			}
			if (item.IsInnerShape())
			{
				CloseShapeTool closeShape = item.GetCloseShape();
				list2.Add(closeShape);
				list5.Add(item);
				continue;
			}
			CloseShapeTool closeShape2 = item.GetCloseShape();
			list2.Add(closeShape2);
			list5.Add(item);
			CAMShapeTool camshapeTool_0 = CAMShapeTool.CreateCAMShape(list2, list3, list4);
			if (camshapeTool_0 != null)
			{
				if (!string.IsNullOrEmpty(item.CamShapeId))
				{
					camshapeTool_0.Id = (bool_0 ? empty : item.CamShapeId);
					bool_1 = true;
				}
				list5.ForEach((EssiCloseShape essiCloseShape_0) =>
				{
					essiCloseShape_0.LeadInOutPoint.CamShape = camshapeTool_0;
				});
				list2.Clear();
				list3.Clear();
				list4.Clear();
				list5.Clear();
				list.Add(camshapeTool_0);
			}
			else
			{
				list2.Clear();
				list3.Clear();
				list4.Clear();
				list5.Clear();
			}
		}
		return list;
	}

	public List<IDrawObject> Open(string[] FileName)
	{
		throw new NotImplementedException();
	}

	public bool Save(List<IDrawObject> lstObjects, string FileName)
	{
		throw new NotImplementedException();
	}

	public List<EssiCloseShape> OpenAllEssiShapes(string string_3)
	{
		List<LeadPoint> list_ = new List<LeadPoint>();
		EssiHeaderDetail essiHeaderDetail_;
		return method_3(string_3, ref list_, out essiHeaderDetail_);
	}

	public List<EssiCloseShape> OpenAllEssiShapes(string string_3, out EssiHeaderDetail essiHeaderDetail_0)
	{
		List<LeadPoint> list_ = new List<LeadPoint>();
		return method_3(string_3, ref list_, out essiHeaderDetail_0);
	}

	private static List<string> smethod_0(string string_3)
	{
		List<string> list = new List<string>();
		try
		{
			StreamReader streamReader = new StreamReader(string_3);
			string text = string.Empty;
			int num = -1;
			while (text != null)
			{
				text = streamReader.ReadLine();
				num++;
				if (text != null)
				{
					list.Add(text);
					continue;
				}
				break;
			}
		}
		catch (Exception)
		{
			return null;
		}
		return list;
	}

	public static List<string> ResolvedESSIFileDAngleData(StringBuilder stringBuilder_0)
	{
		double dAngleIncreaseByValue = Configuration.GetConfiguration().DAngleIncreaseByValue;
		try
		{
			List<string> list = stringBuilder_0.ToList();
			if (!list.IsNullOrEmpty())
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string text = string.Empty;
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					empty = list[i];
					int index = ((list.Count - 1 > i) ? (i + 1) : i);
					empty3 = ((list.Count - 1 > i) ? list[i + 1] : list[i]);
					empty2 = ((i == 0) ? list[i] : list[i - 1]);
					string empty4 = string.Empty;
					if (empty.Contains("#") && empty3.Contains("#"))
					{
						if (flag && !string.IsNullOrEmpty(text))
						{
							empty3 = empty;
							empty = text;
							text = string.Empty;
							index = i;
						}
						string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array2 = empty3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						double num = 999.0;
						double num2 = 999.0;
						double num3 = 999.0;
						if (array.Length > 1)
						{
							num = ExtractDAngleFromEssiCode(array[1]);
							num3 = ExtractCAngleFromEssiCode(array[1]);
						}
						if (array2.Length > 1)
						{
							num2 = ExtractDAngleFromEssiCode(array2[1]);
						}
						List<double> list2 = new List<double>();
						double num4 = num;
						while (smethod_15(num4, num2) > dAngleIncreaseByValue)
						{
							if (num4 > num2)
							{
								num4 = (num4 - dAngleIncreaseByValue).RoundToThreePrecision();
							}
							else if (num4 < num2)
							{
								num4 = (num4 + dAngleIncreaseByValue).RoundToThreePrecision();
							}
							if (num4 == num2)
							{
								break;
							}
							list2.Add(num4);
						}
						if (list2.Count == 0)
						{
							flag = false;
							continue;
						}
						list2.Add(num2);
						List<string> list3 = ReadLine(array[0]);
						List<string> list4 = ReadLine(array2[0]);
						bool flag2 = list4.Count > 2;
						double result = 0.0;
						double.TryParse(list3[0], out result);
						double.TryParse(list3[1], out var _);
						double.TryParse(list4[0], out var result3);
						double.TryParse(list4[1], out var result4);
						string text2 = string.Empty;
						if (flag2)
						{
							text2 = string.Concat(list4.Skip(2));
						}
						double num5 = (result3 / (double)list2.Count).Round(5);
						double num6 = (result4 / (double)list2.Count).Round(5);
						List<string> list5 = new List<string>();
						for (int j = 0; j < list2.Count; j++)
						{
							double num7 = list2[j];
							if (j == list2.Count - 1)
							{
								int num8 = list2.Count - 1;
								num5 = (result3 - num5 * (double)num8).Round(5);
								num6 = (result4 - num6 * (double)num8).Round(5);
							}
							string text3 = ((num5 >= 0.0) ? ("+" + num5) : num5.ToString());
							string text4 = ((num6 >= 0.0) ? ("+" + num6) : num6.ToString());
							string text5 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
							string text6 = ((num7 >= 0.0) ? ("+" + num7) : num7.ToString());
							empty4 = ((!flag2) ? $"{text3}{text4}#{text5}{text6}" : $"{text3}{text4}{text2}#{text5}{text6}");
							list5.Add(empty4);
						}
						list.RemoveAt(index);
						if (flag)
						{
							list.InsertRange(i, list5);
							i--;
						}
						else
						{
							list.InsertRange(i + 1, list5);
						}
						flag = false;
					}
					else if (empty.StartsWith("39") && empty2.Contains("#"))
					{
						text = empty2;
						flag = true;
					}
				}
			}
			return list;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	private static List<string> smethod_1(List<string> list_0)
	{
		int num = 1;
		List<string> list = new List<string>();
		Configuration configuration = Configuration.GetConfiguration();
		double num2 = configuration.PipeSegmentLength * 10.0;
		_ = configuration.SelectedEssiFileMethodType;
		bool flag = false;
		for (int i = 0; i < list_0.Count; i++)
		{
			string text = list_0[i];
			if (text.Trim() == "3")
			{
				flag = false;
				list.Add(text);
				while (text.Trim() != "4")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text = list_0[i];
					list.Add(text);
				}
			}
			else if (text.Trim() == "5")
			{
				flag = false;
				list.Add(text);
				while (text.Trim() != "6")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text = list_0[i];
					list.Add(smethod_5(text));
				}
			}
			else
			{
				if (!smethod_2(text, out var double_, out var double_2, out var _, out var _))
				{
					continue;
				}
				double num3 = PointHelper.Distance(0.0, 0.0, double_, double_2);
				if (num3 < num2)
				{
					flag = true;
					continue;
				}
				switch (num)
				{
				case 1:
					if (!flag)
					{
						flag = true;
					}
					break;
				case 2:
					flag = true;
					break;
				}
			}
		}
		return list;
	}

	private static bool smethod_2(string string_3, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = double.NaN;
		double_1 = double.NaN;
		double_2 = double.NaN;
		double_3 = double.NaN;
		string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = ReadLine(array[0]);
		bool flag = list.Count != 2;
		string value = ((array.Length > 1) ? array[1] : string.Empty);
		if (!flag && !string.IsNullOrEmpty(value))
		{
			List<string> list2 = ReadLine(array[1]);
			double.TryParse(list[0], out double_0);
			double.TryParse(list[1], out double_1);
			double.TryParse(list2[0], out double_2);
			double.TryParse(list2[0], out double_3);
			return true;
		}
		return false;
	}

	public static List<string> SetCAngleForSideVerticalLines(List<string> list_0)
	{
		List<string> list = new List<string>();
		Dictionary<int, string> dictionary = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			string text = list_0[i];
			if (text.Trim() == "3")
			{
				list.Add(text);
				while (text.Trim() != "4")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text = list_0[i];
					list.Add(text);
				}
				continue;
			}
			if (text.Trim() == "5")
			{
				list.Add(text);
				dictionary = new Dictionary<int, string>();
				while (text.Trim() != "6")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text = list_0[i];
					list.Add(smethod_5(text));
					dictionary[i] = text;
				}
				continue;
			}
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
			if (text.Trim() == "7")
			{
				list.Add(text);
				dictionary2[i] = text;
				bool flag = false;
				while (text.Trim() != "8")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text = list_0[i];
					list.Add(text);
					dictionary2[i] = text;
					if (!flag)
					{
						flag = smethod_4(text);
					}
				}
				if (flag)
				{
					continue;
				}
				foreach (KeyValuePair<int, string> item in dictionary2)
				{
					list[item.Key] = smethod_3(item.Value);
				}
				foreach (KeyValuePair<int, string> item2 in dictionary)
				{
					list[item2.Key] = smethod_3(item2.Value);
				}
			}
			else
			{
				list.Add(text);
			}
		}
		return list;
	}

	private static string smethod_3(string string_3)
	{
		string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			return string_3;
		}
		string arg = array[0];
		string string_4 = array[1];
		List<string> list = ReadLine(string_4);
		if (list.Count != 2)
		{
			return string_3;
		}
		list[0] = "+0";
		return $"{arg}#{list[0]}{list[1]}";
	}

	private static bool smethod_4(string string_3)
	{
		string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			return false;
		}
		string string_4 = ((array.Length > 1) ? array[1] : string.Empty);
		List<string> list = ReadLine(string_4);
		if (list.Count != 2)
		{
			return false;
		}
		double.TryParse(list.Last(), out var result);
		return result != 0.0;
	}

	public static bool IsDebugFile(string string_3)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
		return fileNameWithoutExtension.EndsWith("-Debug", StringComparison.OrdinalIgnoreCase);
	}

	public static string GenerateFileNameWithoutDebug(string string_3)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
		fileNameWithoutExtension = fileNameWithoutExtension.ToLowerInvariant().Replace("-debug", string.Empty) + Path.GetExtension(string_3);
		string directoryName = Path.GetDirectoryName(string_3);
		return Path.Combine(directoryName, fileNameWithoutExtension);
	}

	public static List<string> ProcessXAndYInterpolation(List<string> list_0)
	{
		double num = 0.0;
		List<string> list = new List<string>();
		Configuration configuration = Configuration.GetConfiguration();
		double num2 = configuration.PipeSegmentLength * 10.0;
		int selectedEssiFileMethodType = configuration.SelectedEssiFileMethodType;
		string text = null;
		bool flag = false;
		double num3 = double.NaN;
		for (int i = 0; i < list_0.Count; i++)
		{
			string text2 = list_0[i];
			if (text2.Trim() == "3")
			{
				num3 = double.NaN;
				list.Add(text2);
				while (text2.Trim() != "4")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text2 = list_0[i];
					list.Add(text2);
				}
				continue;
			}
			if (text2.Trim() == "5")
			{
				num3 = double.NaN;
				list.Add(text2);
				while (text2.Trim() != "6")
				{
					i++;
					if (i >= list_0.Count)
					{
						break;
					}
					text2 = list_0[i];
					list.Add(smethod_5(text2));
				}
				continue;
			}
			string[] array = text2.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
			List<string> list2 = ReadLine(array[0]);
			flag = list2.Count != 2;
			text = ((array.Length > 1) ? array[1] : string.Empty);
			if (!flag && !string.IsNullOrEmpty(text))
			{
				List<string> list3 = ReadLine(text);
				double result = num3;
				double.TryParse(list3[1], out result);
				bool flag2 = false;
				if (configuration.MergeLinesHavingSameDAngle)
				{
					flag2 = double.IsNaN(num3) || num3 == result;
				}
				double.TryParse(list2[0], out var result2);
				double.TryParse(list2[1], out var result3);
				num = PointHelper.Distance(0.0, 0.0, result2, result3);
				if (!flag2 && num > num2)
				{
					List<string> collection = smethod_8(result2, result3, num, num2, text, selectedEssiFileMethodType);
					list.AddRange(collection);
				}
				else
				{
					list.Add(sReadMove(result2, result3, text));
				}
				num3 = result;
			}
			else
			{
				list.Add(text2);
			}
		}
		return list;
	}

	public static List<string> ProcessCAxisInterpolation(List<string> list_0)
	{
		double num = 1.2;
		try
		{
			if (!list_0.IsNullOrEmpty())
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string text = string.Empty;
				bool flag = false;
				for (int i = 0; i < list_0.Count; i++)
				{
					empty = list_0[i];
					int index = ((list_0.Count - 1 > i) ? (i + 1) : i);
					empty3 = ((list_0.Count - 1 > i) ? list_0[i + 1] : list_0[i]);
					empty2 = ((i == 0) ? list_0[i] : list_0[i - 1]);
					string empty4 = string.Empty;
					if (empty.Contains("#") && empty3.Contains("#"))
					{
						if (flag && !string.IsNullOrEmpty(text))
						{
							empty3 = empty;
							empty = text;
							text = string.Empty;
							index = i;
						}
						string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array2 = empty3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						double num2 = 999.0;
						double num3 = 999.0;
						double num4 = 999.0;
						if (array.Length > 1)
						{
							ExtractDAngleFromEssiCode(array[1]);
							num4 = ExtractCAngleFromEssiCode(array[1]);
						}
						if (array2.Length > 1)
						{
							num2 = ExtractCAngleFromEssiCode(array2[1]);
							num3 = ExtractDAngleFromEssiCode(array2[1]);
						}
						List<double> list = new List<double>();
						double num5 = num4;
						while (smethod_15(num5, num2) > num)
						{
							if (num5 > num2)
							{
								num5 = (num5 - num).RoundToThreePrecision();
							}
							else if (num5 < num2)
							{
								num5 = (num5 + num).RoundToThreePrecision();
							}
							if (num5 == num2)
							{
								break;
							}
							list.Add(num5);
						}
						if (list.Count == 0)
						{
							flag = false;
							continue;
						}
						List<string> list2 = ReadLine(array[0]);
						List<string> list3 = ReadLine(array2[0]);
						bool flag2 = list3.Count > 2;
						double result = 0.0;
						double.TryParse(list2[0], out result);
						double.TryParse(list2[1], out var _);
						double.TryParse(list3[0], out var result3);
						double.TryParse(list3[1], out var result4);
						string text2 = string.Empty;
						if (flag2)
						{
							text2 = string.Concat(list3.Skip(2));
						}
						double num6 = (result3 / (double)list.Count).Round(5);
						double num7 = (result4 / (double)list.Count).Round(5);
						List<string> list4 = new List<string>();
						for (int j = 0; j < list.Count; j++)
						{
							double num8 = list[j];
							if (j == list.Count - 1)
							{
								int num9 = list.Count - 1;
								num6 = (result3 - num6 * (double)num9).Round(5);
								num7 = (result4 - num7 * (double)num9).Round(5);
							}
							num6 = 0.0;
							num7 = 0.0;
							string text3 = "+" + num6;
							string text4 = "+" + num7;
							string text5 = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
							string text6 = ((num8 >= 0.0) ? ("+" + num8) : num8.ToString());
							empty4 = ((!flag2) ? $"{text3}{text4}#{text6}{text5}" : $"{text3}{text4}{text2}#{text6}{text5}");
							list4.Add(empty4);
						}
						list_0.RemoveAt(index);
						if (flag)
						{
							list_0.InsertRange(i, list4);
							i--;
						}
						else
						{
							list_0.InsertRange(i + 1, list4);
						}
						flag = false;
					}
					else if (empty.StartsWith("39") && empty2.Contains("#"))
					{
						text = empty2;
						flag = true;
					}
				}
			}
			return list_0;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	public static List<string> ProcessCDAxisInterpolation(List<string> list_0, double double_0, double double_1)
	{
		double num = 1.2;
		try
		{
			if (!list_0.IsNullOrEmpty())
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string text = string.Empty;
				bool flag = false;
				for (int i = 0; i < list_0.Count; i++)
				{
					empty = list_0[i];
					int index = ((list_0.Count - 1 > i) ? (i + 1) : i);
					empty3 = ((list_0.Count - 1 > i) ? list_0[i + 1] : list_0[i]);
					empty2 = ((i == 0) ? list_0[i] : list_0[i - 1]);
					string empty4 = string.Empty;
					bool flag2 = false;
					bool flag3 = empty.Contains("#");
					while (flag3 && empty3.StartsWith("+0+0#"))
					{
						list_0.RemoveAt(index);
						empty3 = ((!(flag2 = ((list_0.Count - 1 <= i) ? true : false))) ? list_0[index] : list_0[i]);
						if (flag2)
						{
							break;
						}
					}
					if (flag3 && empty3.Contains("#"))
					{
						if (flag && !string.IsNullOrEmpty(text))
						{
							empty3 = empty;
							empty = text;
							text = string.Empty;
							index = i;
						}
						string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array2 = empty3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						double num2 = 999.0;
						double num3 = 999.0;
						double num4 = 999.0;
						double num5 = 999.0;
						if (array.Length > 1)
						{
							num5 = ExtractCAngleFromEssiCode(array[1]);
							num2 = ExtractDAngleFromEssiCode(array[1]);
						}
						if (array2.Length > 1)
						{
							num3 = ExtractCAngleFromEssiCode(array2[1]);
							num4 = ExtractDAngleFromEssiCode(array2[1]);
						}
						List<double> list = new List<double>();
						List<double> list2 = new List<double>();
						double num6 = num5;
						double num7 = num2;
						double num8 = smethod_15(num6, num3);
						double num9 = smethod_15(num7, num4);
						bool flag4 = num8 > num && double_0 < num8 && num8 < double_1;
						bool flag5 = num9 > num && double_0 < num9 && num9 < double_1;
						while (flag4 || flag5)
						{
							if (flag4)
							{
								if (num6 > num3)
								{
									num6 = (num6 - num).RoundToThreePrecision();
								}
								else if (num6 < num3)
								{
									num6 = (num6 + num).RoundToThreePrecision();
								}
								if (num6 == num3)
								{
									flag4 = false;
								}
							}
							if (flag5)
							{
								if (num7 > num4)
								{
									num7 = (num7 - num).RoundToThreePrecision();
								}
								else if (num7 < num4)
								{
									num7 = (num7 + num).RoundToThreePrecision();
								}
								if (num7 == num4)
								{
									flag5 = false;
								}
							}
							if (!flag4 && !flag5)
							{
								break;
							}
							list.Add(num6);
							list2.Add(num7);
							num8 = smethod_15(num6, num3);
							num9 = smethod_15(num7, num4);
							flag4 = num8 > num && double_0 < num8 && num8 < double_1;
							flag5 = num9 > num && double_0 < num9 && num9 < double_1;
						}
						if (list.Count == 0)
						{
							flag = false;
							continue;
						}
						List<string> list3 = ReadLine(array[0]);
						List<string> list4 = ReadLine(array2[0]);
						bool flag6 = list4.Count > 2;
						double result = 0.0;
						double.TryParse(list3[0], out result);
						double.TryParse(list3[1], out var _);
						double.TryParse(list4[0], out var result3);
						double.TryParse(list4[1], out var result4);
						if (flag6)
						{
							string.Concat(list4.Skip(2));
						}
						double num10 = (result3 / (double)list.Count).Round(5);
						double num11 = (result4 / (double)list.Count).Round(5);
						List<string> list5 = new List<string>();
						for (int j = 0; j < list.Count; j++)
						{
							double num12 = list[j];
							num10 = 0.0;
							num11 = 0.0;
							string text2 = "+" + num10;
							string text3 = "+" + num11;
							double num13 = list2[j];
							string text4 = ((num13 >= 0.0) ? ("+" + num13) : num13.ToString());
							string text5 = ((num12 >= 0.0) ? ("+" + num12) : num12.ToString());
							empty4 = $"{text2}{text3}#{text5}{text4}";
							list5.Add(empty4);
						}
						if (flag)
						{
							list_0.InsertRange(i, list5);
							i--;
						}
						else
						{
							list_0.InsertRange(i + 1, list5);
							i += list5.Count;
						}
						flag = false;
					}
					else if (empty.StartsWith("39") && empty2.Contains("#"))
					{
						text = empty2;
						flag = true;
					}
				}
			}
			return list_0;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	public static List<string> ProcessAndRemoveCDAxisPositionCodes(List<string> list_0)
	{
		try
		{
			if (!list_0.IsNullOrEmpty())
			{
				return list_0;
			}
			for (int i = 0; i < list_0.Count; i++)
			{
				string text = list_0[i];
				if (text.StartsWith("+0+0#"))
				{
					list_0.RemoveAt(i);
					i--;
				}
			}
			return list_0;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	private static string smethod_5(string string_3)
	{
		string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = ReadLine(array[0]);
		bool flag = list.Count != 2;
		string string_4 = ((array.Length > 1) ? array[1] : string.Empty);
		if (flag)
		{
			return string_3;
		}
		double.TryParse(list[0], out var result);
		double.TryParse(list[1], out var result2);
		return sReadMove(result, result2, string_4);
	}

	private static string smethod_6(double double_0)
	{
		return $"{double_0:0.###}";
	}

	private static string sReadMove(double double_0, double double_1, string string_3)
	{
		string arg = ((double_0 >= 0.0) ? ("+" + smethod_6(double_0)) : smethod_6(double_0));
		string arg2 = ((double_1 >= 0.0) ? ("+" + smethod_6(double_1)) : smethod_6(double_1));
		if (string.IsNullOrEmpty(string_3.Trim()))
		{
			return $"{arg}{arg2}";
		}
		return $"{arg}{arg2}#{string_3}";
	}

	public static string GetFormattedStringV1(double double_0, double double_1, string string_3)
	{
		string arg = ((double_0 >= 0.0) ? ("+" + double_0) : double_0.ToString());
		string arg2 = ((double_1 >= 0.0) ? ("+" + double_1) : double_1.ToString());
		if (string.IsNullOrEmpty(string_3.Trim()))
		{
			return $"{arg}{arg2}";
		}
		return $"{arg}{arg2}#{string_3}";
	}

	public static string GetFormattedStringV2(double double_0, double double_1, string string_3)
	{
		double num = double_0;
		string arg = num.ToString(CultureInfo.InvariantCulture);
		double num2 = double_1;
		string arg2 = num2.ToString(CultureInfo.InvariantCulture);
		if (string.IsNullOrEmpty(string_3.Trim()))
		{
			return $"{arg}{arg2}";
		}
		return $"{arg}{arg2}#{string_3}";
	}

	private static List<string> smethod_8(double double_0, double double_1, double double_2, double double_3, string string_3, int int_0)
	{
		List<string> list = new List<string>();
		if (int_0 == 1)
		{
			int num = (int)(double_2 / double_3);
			int num2 = ((double_2 % double_3 == 0.0) ? num : (num + 1));
			double double_4 = double_0 / (double)num2;
			double double_5 = double_1 / (double)num2;
			string item = sReadMove(double_4, double_5, string_3);
			for (int i = 0; i < num2; i++)
			{
				list.Add(item);
			}
		}
		else
		{
			List<UnitPoint> list2 = smethod_9(double_0, double_1, double_2, double_3);
			foreach (UnitPoint item3 in list2)
			{
				double double_6 = item3.XWhole.RoundToSystemPrecision();
				double double_7 = item3.YWhole.RoundToSystemPrecision();
				string item2 = sReadMove(double_6, double_7, string_3);
				list.Add(item2);
			}
		}
		return list;
	}

	private static List<UnitPoint> smethod_9(double double_0, double double_1, double double_2, double double_3)
	{
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		UnitPoint unitPoint2 = new UnitPoint(double_0, double_1);
		double double_4 = LineHelper.LineAngleR(unitPoint, unitPoint2, 0.0);
		List<UnitPoint> list = new List<UnitPoint>();
		double num = double_2;
		if (double_3 >= double_2)
		{
			List<UnitPoint> list2 = new List<UnitPoint>();
			list2.Add(unitPoint2);
			return list2;
		}
		while (num > double_3)
		{
			UnitPoint unitPoint3 = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, double_4, double_3);
			UnitPoint item = unitPoint3 - unitPoint;
			list.Add(item);
			unitPoint = unitPoint3;
			num = PointHelper.Distance(unitPoint, unitPoint2);
			if (!(num - double_3 >= double_3))
			{
				UnitPoint item2 = unitPoint2 - unitPoint;
				list.Add(item2);
				break;
			}
		}
		return list;
	}

	[Obsolete]
	public static List<string> ResolvedESSIFileXAndYData(List<string> list_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double pipeSegmentLength = configuration.PipeSegmentLength;
		List<string> list = new List<string>();
		list.AddRange(list_0);
		string empty = string.Empty;
		string empty2 = string.Empty;
		for (int i = 0; i < list.Count; i++)
		{
			empty = list[i];
			int num = ((list.Count - 1 > i) ? (i + 1) : i);
			empty2 = ((list.Count - 1 > i) ? list[i + 1] : list[i]);
			if (i != 0)
			{
				_ = list[i - 1];
			}
			else
			{
				_ = list[i];
			}
			if (!empty.Contains("#") || !empty2.Contains("#"))
			{
				continue;
			}
			string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = empty2.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
			double double_ = 999.0;
			double double_2 = 999.0;
			double double_3 = 999.0;
			double double_4 = 999.0;
			if (array.Length > 1)
			{
				double_ = ExtractDAngleFromEssiCode(array[1]);
				double_2 = ExtractCAngleFromEssiCode(array[1]);
			}
			if (array2.Length > 1)
			{
				double_4 = ExtractDAngleFromEssiCode(array2[1]);
				double_3 = ExtractCAngleFromEssiCode(array2[1]);
			}
			List<string> list2 = ReadLine(array[0]);
			List<string> list3 = ReadLine(array2[0]);
			bool flag = list3.Count > 2;
			double result = 0.0;
			double.TryParse(list2[0], out result);
			double.TryParse(list2[1], out var result2);
			double.TryParse(list3[0], out var result3);
			double.TryParse(list3[1], out var result4);
			string string_ = string.Empty;
			if (flag)
			{
				string_ = string.Concat(list3.Skip(2));
			}
			UnitPoint unitPoint_ = new UnitPoint(result, result2);
			UnitPoint unitPoint_2 = new UnitPoint(result3, result4);
			double num2 = PointHelper.Distance(unitPoint_, unitPoint_2);
			if (!(num2 > pipeSegmentLength))
			{
				continue;
			}
			int selectedEssiFileMethodType = Configuration.GetConfiguration().SelectedEssiFileMethodType;
			if (selectedEssiFileMethodType == 1)
			{
				List<UnitPoint> list4 = smethod_12(unitPoint_, unitPoint_2, num2, pipeSegmentLength);
				List<string> list5 = new List<string>();
				foreach (UnitPoint item in list4)
				{
					list5.Add(smethod_11(item.XWhole.Round(5), item.YWhole.Round(5), double_4, double_3, flag, string_));
				}
				if (!list5.IsNullOrEmpty())
				{
					list.InsertRange(num, list5);
					list.RemoveAt(num + list5.Count);
					i += list5.Count;
				}
			}
			else
			{
				List<UnitPoint> list6 = smethod_14(unitPoint_, unitPoint_2);
				List<string> list7 = new List<string>();
				for (int j = 0; j < list6.Count; j++)
				{
					UnitPoint unitPoint = list6[j];
					list7.Add(smethod_11(unitPoint.XWhole.Round(5), unitPoint.YWhole.Round(5), double_, double_2, flag, string_));
				}
				if (!list7.IsNullOrEmpty())
				{
					list.InsertRange(num, list7);
					list.RemoveAt(num + list7.Count);
					i += list7.Count;
				}
			}
		}
		return list;
	}

	private static List<UnitPoint> smethod_10(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double pipeSegmentLength = configuration.PipeSegmentLength;
		double double_ = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
		List<UnitPoint> list = new List<UnitPoint>();
		double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
		UnitPoint unitPoint_2 = unitPoint_0;
		while (num > pipeSegmentLength)
		{
			UnitPoint unitPoint = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint_2.XWhole, unitPoint_2.YWhole, double_, pipeSegmentLength);
			list.Add(unitPoint);
			unitPoint_2 = unitPoint;
			num = PointHelper.Distance(unitPoint_2, unitPoint_1);
			if (num - pipeSegmentLength < pipeSegmentLength)
			{
				break;
			}
		}
		if (num != 0.0)
		{
			list.Add(unitPoint_1);
		}
		return list;
	}

	private static string smethod_11(double double_0, double double_1, double double_2, double double_3, bool bool_0, string string_3)
	{
		string empty = string.Empty;
		string text = ((double_0 >= 0.0) ? ("+" + double_0) : double_0.ToString());
		string text2 = ((double_1 >= 0.0) ? ("+" + double_1) : double_1.ToString());
		string text3 = ((double_3 >= 0.0) ? ("+" + double_3) : double_3.ToString());
		string text4 = ((double_2 >= 0.0) ? ("+" + double_2) : double_2.ToString());
		if (bool_0)
		{
			return $"{text}{text2}{string_3}#{text3}{text4}";
		}
		return $"{text}{text2}#{text3}{text4}";
	}

	private static List<UnitPoint> smethod_12(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, double double_1)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		int num = (int)(double_0 / double_1);
		int num2 = ((double_0 % double_1 == 0.0) ? num : (num + 1));
		double double_2 = unitPoint_0.XWhole / (double)num2;
		double double_3 = unitPoint_0.YWhole / (double)num2;
		for (int i = 0; i < num2; i++)
		{
			list.Add(new UnitPoint(double_2, double_3));
		}
		return list;
	}

	private static double smethod_13(double double_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		double pipeSegmentLength = configuration.PipeSegmentLength;
		double num = double_0 / pipeSegmentLength;
		return double_0 / (num + 1.0);
	}

	private static List<UnitPoint> smethod_14(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		Configuration configuration = Configuration.GetConfiguration();
		_ = configuration.PipeSegmentLength;
		return smethod_10(unitPoint_0, unitPoint_1);
	}

	public static List<string> ResolvedESSIFileDAngleData_Jay(StringBuilder stringBuilder_0)
	{
		double dAngleIncreaseByValue = Configuration.GetConfiguration().DAngleIncreaseByValue;
		try
		{
			List<string> list = stringBuilder_0.ToList();
			if (!list.IsNullOrEmpty())
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string text = string.Empty;
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					empty = list[i];
					empty3 = ((list.Count - 1 > i) ? list[i + 1] : list[i]);
					empty2 = ((i == 0) ? list[i] : list[i - 1]);
					string empty4 = string.Empty;
					if (empty.Contains("#") && empty3.Contains("#"))
					{
						if (flag && !string.IsNullOrEmpty(text))
						{
							empty3 = empty;
							empty = text;
							text = string.Empty;
						}
						string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array2 = empty3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						double num = 999.0;
						double num2 = 999.0;
						double num3 = 999.0;
						if (array.Length > 1)
						{
							num = ExtractDAngleFromEssiCode(array[1]);
							num3 = ExtractCAngleFromEssiCode(array[1]);
						}
						if (array2.Length > 1)
						{
							num2 = ExtractDAngleFromEssiCode(array2[1]);
						}
						if (smethod_15(num, num2) > dAngleIncreaseByValue)
						{
							double num4 = 0.0;
							if (num > num2)
							{
								num4 = (num - dAngleIncreaseByValue).RoundToThreePrecision();
							}
							else if (num < num2)
							{
								num4 = num + dAngleIncreaseByValue;
							}
							if (num4 == num2 || num4 == num)
							{
								continue;
							}
							string arg = ((num3 >= 0.0) ? ("+" + num3) : num3.ToString());
							string arg2 = ((num4 >= 0.0) ? ("+" + num4) : num4.ToString());
							empty4 = $"+0+0#{arg}{arg2}";
							if (!string.IsNullOrEmpty(empty4))
							{
								if (flag)
								{
									list.Insert(i, empty4);
									i--;
								}
								else
								{
									list.Insert(i + 1, empty4);
								}
							}
						}
						flag = false;
					}
					else if (empty.StartsWith("39") && empty2.Contains("#"))
					{
						text = empty2;
						flag = true;
					}
				}
			}
			return list;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return null;
	}

	private static double smethod_15(double double_0, double double_1)
	{
		double num = 0.0;
		return Math.Abs(double_0 - double_1).RoundToThreePrecision();
	}

	public static double ExtractDAngleFromEssiCode(string string_3)
	{
		double result = 999.0;
		int num = string_3.LastIndexOfAny(new char[2] { '+', '-' });
		if (num > -1)
		{
			double.TryParse(string_3.Substring(num, string_3.Length - num), out result);
		}
		return result;
	}

	public static double ExtractCAngleFromEssiCode(string string_3)
	{
		double result = 999.0;
		int num = string_3.IndexOfAny(new char[2] { '+', '-' });
		int num2 = string_3.LastIndexOfAny(new char[2] { '+', '-' });
		if (num > -1 && num2 > -1)
		{
			int length = num2 - num;
			double.TryParse(string_3.Substring(num, length), out result);
		}
		return result;
	}

	private static void smethod_16(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, ref double double_0, ref double double_1, bool bool_0)
	{
		double_0 = Math.Round(PointHelper.Distance(unitPoint_1, unitPoint_2), 2);
		CurveParameter curveParameter = ((!bool_0) ? new CurveParameter(unitPoint_2, double_0, unitPoint_0, unitPoint_1, CommonEnums.eArc3PDirection.kCCW) : new CurveParameter(unitPoint_2, double_0, unitPoint_1, unitPoint_0, CommonEnums.eArc3PDirection.kCCW));
		double num = Math.PI * 2.0 * double_0 / 360.0;
		double_1 = Math.Round(curveParameter.SweepAngle * num, 2);
	}

	private static void smethod_17(IDrawObject idrawObject_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, ref double double_0, ref double double_1, bool bool_0)
	{
		double_0 = Math.Round(PointHelper.Distance(unitPoint_1, unitPoint_0), 2);
		UnitPoint unitPoint = UnitPoint.Empty;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
			double num2 = LineHelper.LineAngle(lineParam.StartPoint, lineParam.EndPoint) + 180.0;
			unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_0, num2 + 180.0, bool_0: true);
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParam = (idrawObject_0 as CircleTool).CircleParam;
			unitPoint = CircleHelper.PointOnCircle(double_1: (!bool_0) ? LineHelper.LineAngle(circleParam.CenterPoint, unitPoint_0) : (LineHelper.LineAngle(circleParam.CenterPoint, unitPoint_0) + 180.0), unitPoint_0: unitPoint_0, double_0: double_0, bool_0: true);
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			ArcParameter arcParam = (idrawObject_0 as ArcTool).ArcParam;
			double num = LineHelper.LineAngle(arcParam.CenterPoint, unitPoint_0);
			unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_0, num - 90.0, bool_0: true);
			break;
		}
		}
		if (bool_0)
		{
			double_1 = Math.Round(LineHelper.AngleBetweenTwoLines(unitPoint_0, unitPoint_1, unitPoint, unitPoint_0), 2);
		}
		else
		{
			double_1 = Math.Round(LineHelper.AngleBetweenTwoLines(unitPoint_0, unitPoint_1, unitPoint_0, unitPoint), 2);
		}
	}

	private static void smethod_18(IDrawObject idrawObject_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, ref double double_0, ref double double_1, bool bool_0)
	{
		double_0 = Math.Round(PointHelper.Distance(unitPoint_1, unitPoint_0), 2);
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
			double double_2 = LineHelper.LineAngle(lineParam.StartPoint, lineParam.EndPoint) + 90.0;
			unitPoint_2 = CircleHelper.PointOnCircle(unitPoint_0, double_0, double_2, bool_0: true);
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParam = (idrawObject_0 as CircleTool).CircleParam;
			unitPoint_2 = CircleHelper.PointOnCircle(double_1: (!bool_0) ? LineHelper.LineAngle(circleParam.CenterPoint, unitPoint_0) : (LineHelper.LineAngle(circleParam.CenterPoint, unitPoint_0) + 180.0), unitPoint_0: unitPoint_0, double_0: double_0, bool_0: true);
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			ArcParameter arcParam = (idrawObject_0 as ArcTool).ArcParam;
			double num = LineHelper.LineAngle(unitPoint_0, arcParam.CenterPoint);
			unitPoint_2 = CircleHelper.PointOnCircle(unitPoint_0, double_0, num + 90.0, bool_0: true);
			break;
		}
		}
		if (bool_0)
		{
			double_1 = Math.Round(LineHelper.AngleBetweenTwoLines(unitPoint_0, unitPoint_2, unitPoint_0, unitPoint_1), 2);
		}
		else
		{
			double_1 = Math.Round(LineHelper.AngleBetweenTwoLines(unitPoint_0, unitPoint_2, unitPoint_1, unitPoint_0), 2);
		}
	}

	private static IDrawObject smethod_19(List<IDrawObject> list_0, UnitPoint unitPoint_0)
	{
		return list_0.Find((IDrawObject idrawObject_0) =>
		{
			switch (idrawObject_0.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = idrawObject_0 as LineTool;
				if (lineTool.LineParam.StartPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && lineTool.LineParam.StartPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleTool circleTool = idrawObject_0 as CircleTool;
				UnitPoint unitPoint = circleTool.CircleParam.CenterPoint.Add(new UnitPoint(circleTool.CircleParam.Radius, 0.0));
				if (unitPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && unitPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = idrawObject_0 as ArcTool;
				if (arcTool.ArcParam.StartPoint.XWhole.EqualsInPrecision4(unitPoint_0.XWhole) && arcTool.ArcParam.StartPoint.YWhole.EqualsInPrecision4(unitPoint_0.YWhole))
				{
					return true;
				}
				break;
			}
			}
			return false;
		});
	}

	private static void smethod_20(ref List<CAMShapeTool> list_0, ref WPFCamCanvas wpfcamCanvas_0, ref ToolPath toolPath_0)
	{
		wpfcamCanvas_0.ToolPath.Clear();
		int num = 1;
		for (int i = 0; i < Enumerable.Count(list_0); i++)
		{
			CAMShapeTool cAMShapeTool = list_0[i];
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				continue;
			}
			foreach (CloseShapeTool markingShape in cAMShapeTool.CAMShapeParam.MarkingShapes)
			{
				CloseShapeTool closeShapeTool = markingShape.Clone() as CloseShapeTool;
				closeShapeTool.Id = markingShape.Id;
				closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
				MarkingShapeLeadPoint markingShapeLeadPoint = new MarkingShapeLeadPoint();
				markingShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
				markingShapeLeadPoint.CamShape = cAMShapeTool;
				markingShapeLeadPoint.DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
				markingShapeLeadPoint.OriginalDrawObject = markingShape;
				markingShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
				MarkingShapeLeadPoint markingShapeLeadPoint2 = markingShapeLeadPoint;
				LeadPoint leadPoint = toolPath_0[num++];
				markingShapeLeadPoint2.LeadInArcCenterPoint = leadPoint.LeadInArcCenterPoint;
				markingShapeLeadPoint2.LeadInPoint = leadPoint.LeadInPoint;
				markingShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint.LeadOutArcCenterPoint;
				markingShapeLeadPoint2.LeadOutPoint = leadPoint.LeadOutPoint;
				markingShapeLeadPoint2.LiloPointOnShape = leadPoint.LiloPointOnShape;
				markingShapeLeadPoint2.LineEndPoint = leadPoint.LineEndPoint;
				markingShapeLeadPoint2.LineStartPoint = leadPoint.LineStartPoint;
				wpfcamCanvas_0.ToolPath.Add(markingShapeLeadPoint2);
			}
			foreach (CloseShapeTool openShape in cAMShapeTool.CAMShapeParam.OpenShapes)
			{
				CloseShapeTool closeShapeTool2 = openShape.Clone() as CloseShapeTool;
				closeShapeTool2.Id = openShape.Id;
				closeShapeTool2.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects);
				OpenShapeLeadPoint openShapeLeadPoint = new OpenShapeLeadPoint();
				openShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
				openShapeLeadPoint.CamShape = cAMShapeTool;
				openShapeLeadPoint.DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
				openShapeLeadPoint.OriginalDrawObject = openShape;
				openShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.OpenShape;
				OpenShapeLeadPoint openShapeLeadPoint2 = openShapeLeadPoint;
				LeadPoint leadPoint2 = toolPath_0[num++];
				openShapeLeadPoint2.LeadInArcCenterPoint = leadPoint2.LeadInArcCenterPoint;
				openShapeLeadPoint2.LeadInPoint = leadPoint2.LeadInPoint;
				openShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint2.LeadOutArcCenterPoint;
				openShapeLeadPoint2.LeadOutPoint = leadPoint2.LeadOutPoint;
				openShapeLeadPoint2.LiloPointOnShape = leadPoint2.LiloPointOnShape;
				openShapeLeadPoint2.LineEndPoint = leadPoint2.LineEndPoint;
				openShapeLeadPoint2.LineStartPoint = leadPoint2.LineStartPoint;
				wpfcamCanvas_0.ToolPath.Add(openShapeLeadPoint2);
			}
			foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
			{
				CloseShapeTool closeShapeTool3 = closedShapeInnerObject.Clone() as CloseShapeTool;
				closeShapeTool3.Id = closedShapeInnerObject.Id;
				closeShapeTool3.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects);
				InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new InnerCloseShapeLeadPoint();
				innerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
				innerCloseShapeLeadPoint.CamShape = cAMShapeTool;
				innerCloseShapeLeadPoint.DrawObjects = closeShapeTool3.CloseShapeParam.DrawingObjects;
				innerCloseShapeLeadPoint.OriginalDrawObject = closedShapeInnerObject;
				innerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
				InnerCloseShapeLeadPoint innerCloseShapeLeadPoint2 = innerCloseShapeLeadPoint;
				LeadPoint leadPoint3 = toolPath_0[num++];
				innerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint3.LeadInArcCenterPoint;
				innerCloseShapeLeadPoint2.LeadInPoint = leadPoint3.LeadInPoint;
				innerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint3.LeadOutArcCenterPoint;
				innerCloseShapeLeadPoint2.LeadOutPoint = leadPoint3.LeadOutPoint;
				innerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint3.LiloPointOnShape;
				innerCloseShapeLeadPoint2.LineEndPoint = leadPoint3.LineEndPoint;
				innerCloseShapeLeadPoint2.LineStartPoint = leadPoint3.LineStartPoint;
				wpfcamCanvas_0.ToolPath.Add(innerCloseShapeLeadPoint2);
			}
			CloseShapeTool closeShapeTool4 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
			closeShapeTool4.Id = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id;
			closeShapeTool4.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool4.CloseShapeParam.DrawingObjects);
			OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new OuterCloseShapeLeadPoint();
			outerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CW;
			outerCloseShapeLeadPoint.CamShape = cAMShapeTool;
			outerCloseShapeLeadPoint.DrawObjects = closeShapeTool4.CloseShapeParam.DrawingObjects;
			outerCloseShapeLeadPoint.OriginalDrawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			outerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
			OuterCloseShapeLeadPoint outerCloseShapeLeadPoint2 = outerCloseShapeLeadPoint;
			LeadPoint leadPoint4 = toolPath_0[num++];
			outerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint4.LeadInArcCenterPoint;
			outerCloseShapeLeadPoint2.LeadInPoint = leadPoint4.LeadInPoint;
			outerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint4.LeadOutArcCenterPoint;
			outerCloseShapeLeadPoint2.LeadOutPoint = leadPoint4.LeadOutPoint;
			outerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint4.LiloPointOnShape;
			outerCloseShapeLeadPoint2.LineEndPoint = leadPoint4.LineEndPoint;
			outerCloseShapeLeadPoint2.LineStartPoint = leadPoint4.LineStartPoint;
			wpfcamCanvas_0.ToolPath.Add(outerCloseShapeLeadPoint2);
		}
	}

	private static LeadPoint smethod_21(WPFCamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, List<LeadPoint> list_0)
	{
		LeadPoint result = null;
		foreach (LeadPoint item in list_0)
		{
			if (closeShapeTool_0.PointInObject(wpfcamCanvas_0, item.LiloPointOnShape))
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private static void smethod_22(ref List<CAMShapeTool> list_0, ref WPFCamCanvas wpfcamCanvas_0, List<LeadPoint> list_1, List<LeadPoint> list_2, List<LeadPoint> list_3, List<LeadPoint> list_4)
	{
		wpfcamCanvas_0.ToolPath.Clear();
		for (int i = 0; i < Enumerable.Count(list_0); i++)
		{
			CAMShapeTool cAMShapeTool = list_0[i];
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				continue;
			}
			foreach (CloseShapeTool markingShape in cAMShapeTool.CAMShapeParam.MarkingShapes)
			{
				if (list_1 == null || list_1.Count == 0)
				{
					break;
				}
				CloseShapeTool closeShapeTool = markingShape.Clone() as CloseShapeTool;
				closeShapeTool.Id = markingShape.Id;
				closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
				if (list_1.FirstOrDefault() != null)
				{
					LeadPoint leadPoint = null;
					leadPoint = ((!closeShapeTool.PointInObject(wpfcamCanvas_0, list_1.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool, list_1) : list_1.FirstOrDefault());
					if (leadPoint != null)
					{
						MarkingShapeLeadPoint markingShapeLeadPoint = new MarkingShapeLeadPoint();
						markingShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
						markingShapeLeadPoint.CamShape = cAMShapeTool;
						markingShapeLeadPoint.DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
						markingShapeLeadPoint.OriginalDrawObject = markingShape;
						markingShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
						MarkingShapeLeadPoint markingShapeLeadPoint2 = markingShapeLeadPoint;
						markingShapeLeadPoint2.LeadInArcCenterPoint = leadPoint.LeadInArcCenterPoint;
						markingShapeLeadPoint2.LeadInPoint = leadPoint.LeadInPoint;
						markingShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint.LeadOutArcCenterPoint;
						markingShapeLeadPoint2.LeadOutPoint = leadPoint.LeadOutPoint;
						markingShapeLeadPoint2.LiloPointOnShape = leadPoint.LiloPointOnShape;
						markingShapeLeadPoint2.LineEndPoint = leadPoint.LineEndPoint;
						markingShapeLeadPoint2.LineStartPoint = leadPoint.LineStartPoint;
						wpfcamCanvas_0.ToolPath.Add(markingShapeLeadPoint2);
						list_1.Remove(leadPoint);
					}
				}
			}
			foreach (CloseShapeTool openShape in cAMShapeTool.CAMShapeParam.OpenShapes)
			{
				if (list_2 == null || list_2.Count == 0)
				{
					break;
				}
				CloseShapeTool closeShapeTool2 = openShape.Clone() as CloseShapeTool;
				closeShapeTool2.Id = openShape.Id;
				closeShapeTool2.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects);
				if (list_2.FirstOrDefault() != null)
				{
					LeadPoint leadPoint2 = null;
					leadPoint2 = ((!closeShapeTool2.PointInObject(wpfcamCanvas_0, list_2.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool2, list_2) : list_2.FirstOrDefault());
					if (leadPoint2 != null)
					{
						OpenShapeLeadPoint openShapeLeadPoint = new OpenShapeLeadPoint();
						openShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
						openShapeLeadPoint.CamShape = cAMShapeTool;
						openShapeLeadPoint.DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
						openShapeLeadPoint.OriginalDrawObject = openShape;
						openShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.OpenShape;
						OpenShapeLeadPoint openShapeLeadPoint2 = openShapeLeadPoint;
						openShapeLeadPoint2.LeadInArcCenterPoint = leadPoint2.LeadInArcCenterPoint;
						openShapeLeadPoint2.LeadInPoint = leadPoint2.LeadInPoint;
						openShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint2.LeadOutArcCenterPoint;
						openShapeLeadPoint2.LeadOutPoint = leadPoint2.LeadOutPoint;
						openShapeLeadPoint2.LiloPointOnShape = leadPoint2.LiloPointOnShape;
						openShapeLeadPoint2.LineEndPoint = leadPoint2.LineEndPoint;
						openShapeLeadPoint2.LineStartPoint = leadPoint2.LineStartPoint;
						wpfcamCanvas_0.ToolPath.Add(openShapeLeadPoint2);
						list_2.Remove(leadPoint2);
					}
				}
			}
			foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
			{
				if (list_3 == null || list_3.Count == 0)
				{
					break;
				}
				CloseShapeTool closeShapeTool3 = closedShapeInnerObject.Clone() as CloseShapeTool;
				closeShapeTool3.Id = closedShapeInnerObject.Id;
				closeShapeTool3.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects);
				if (list_3.FirstOrDefault() != null)
				{
					LeadPoint leadPoint3 = null;
					leadPoint3 = ((!closeShapeTool3.PointInObject(wpfcamCanvas_0, list_3.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool3, list_3) : list_3.FirstOrDefault());
					if (leadPoint3 != null)
					{
						InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new InnerCloseShapeLeadPoint();
						innerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
						innerCloseShapeLeadPoint.CamShape = cAMShapeTool;
						innerCloseShapeLeadPoint.DrawObjects = closeShapeTool3.CloseShapeParam.DrawingObjects;
						innerCloseShapeLeadPoint.OriginalDrawObject = closedShapeInnerObject;
						innerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
						InnerCloseShapeLeadPoint innerCloseShapeLeadPoint2 = innerCloseShapeLeadPoint;
						innerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint3.LeadInArcCenterPoint;
						innerCloseShapeLeadPoint2.LeadInPoint = leadPoint3.LeadInPoint;
						innerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint3.LeadOutArcCenterPoint;
						innerCloseShapeLeadPoint2.LeadOutPoint = leadPoint3.LeadOutPoint;
						innerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint3.LiloPointOnShape;
						innerCloseShapeLeadPoint2.LineEndPoint = leadPoint3.LineEndPoint;
						innerCloseShapeLeadPoint2.LineStartPoint = leadPoint3.LineStartPoint;
						wpfcamCanvas_0.ToolPath.Add(innerCloseShapeLeadPoint2);
						list_3.Remove(innerCloseShapeLeadPoint2);
					}
				}
			}
			if (list_4 == null || list_4.Count == 0)
			{
				break;
			}
			CloseShapeTool closeShapeTool4 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
			closeShapeTool4.Id = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id;
			closeShapeTool4.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool4.CloseShapeParam.DrawingObjects);
			if (list_4.FirstOrDefault() != null)
			{
				LeadPoint leadPoint4 = null;
				leadPoint4 = ((!closeShapeTool4.PointInObject(wpfcamCanvas_0, list_4.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool4, list_4) : list_4.FirstOrDefault());
				if (leadPoint4 != null)
				{
					OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new OuterCloseShapeLeadPoint();
					outerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CW;
					outerCloseShapeLeadPoint.CamShape = cAMShapeTool;
					outerCloseShapeLeadPoint.DrawObjects = closeShapeTool4.CloseShapeParam.DrawingObjects;
					outerCloseShapeLeadPoint.OriginalDrawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
					outerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
					OuterCloseShapeLeadPoint outerCloseShapeLeadPoint2 = outerCloseShapeLeadPoint;
					outerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint4.LeadInArcCenterPoint;
					outerCloseShapeLeadPoint2.LeadInPoint = leadPoint4.LeadInPoint;
					outerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint4.LeadOutArcCenterPoint;
					outerCloseShapeLeadPoint2.LeadOutPoint = leadPoint4.LeadOutPoint;
					outerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint4.LiloPointOnShape;
					outerCloseShapeLeadPoint2.LineEndPoint = leadPoint4.LineEndPoint;
					outerCloseShapeLeadPoint2.LineStartPoint = leadPoint4.LineStartPoint;
					wpfcamCanvas_0.ToolPath.Add(outerCloseShapeLeadPoint2);
					list_4.Remove(leadPoint4);
				}
			}
		}
	}

	private List<EssiCloseShape> method_2(string string_3, ref List<LeadPoint> list_0, out EssiHeaderDetail essiHeaderDetail_0)
	{
		essiHeaderDetail_0 = null;
		List<EssiCloseShape> list = new List<EssiCloseShape>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		List<int> list4 = new List<int>();
		list_0.Clear();
		try
		{
			StreamReader streamReader = new StreamReader(string_3);
			string text = string.Empty;
			int int_ = -1;
			UnitPoint unitPoint_ = new UnitPoint(0.0, 0.0);
			UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
			LeadPoint leadPoint = new OuterCloseShapeLeadPoint();
			UnitPoint unitPoint_2 = UnitPoint.Empty;
			UnitPoint unitPoint2 = UnitPoint.Empty;
			UnitPoint unitPoint3 = UnitPoint.Empty;
			UnitPoint unitPoint_3 = UnitPoint.Empty;
			UnitPoint unitPoint_4 = UnitPoint.Empty;
			CommonEnums.eArc3PDirection? eArc3PDirection = null;
			string camShapeId = string.Empty;
			while (text != null)
			{
				text = streamReader.ReadLine();
				int_++;
				if (text == null)
				{
					break;
				}
				if (text.Trim().Equals("5"))
				{
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals("6"))
					{
						List<UnitPoint> list5 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list5.Count == 0)
						{
							method_4(text, ref int_);
						}
						else
						{
							unitPoint = list5.LastOrDefault();
							leadPoint.LeadInPoint = unitPoint_;
						}
						text = streamReader.ReadLine();
						int_++;
					}
				}
				else if (text.Trim().Equals("7"))
				{
					for (int i = 0; i < 2 && list2.Count == 0; i++)
					{
						text = streamReader.ReadLine();
						int_++;
						if (text.Trim().Equals("8".ToString()))
						{
							break;
						}
						List<UnitPoint> list6 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list6.Count == 0)
						{
							method_4(text, ref int_);
							continue;
						}
						if (list6.Count == 1)
						{
							if (unitPoint.EqualsInPrecision4(list6[0]))
							{
								i--;
								continue;
							}
							leadPoint.LiloPointOnShape = list6[0];
							UnitPoint unitPoint4 = list6[0];
							if (!unitPoint.IsEqual(unitPoint4))
							{
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint4)));
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
								list4.Add(int_);
								unitPoint_2 = unitPoint;
								unitPoint2 = unitPoint4;
							}
							else
							{
								unitPoint_2 = unitPoint;
								unitPoint2 = unitPoint;
							}
						}
						else
						{
							leadPoint.LiloPointOnShape = list6[0];
							leadPoint.LeadInArcCenterPoint = list6[1];
							UnitPoint unitPoint_5 = list6[0];
							UnitPoint unitPoint5 = list6[1];
							UnitPoint unitPoint6 = list6[0];
							UnitPoint unitPoint7 = unitPoint;
							double num = PointHelper.Distance(list6[0], list6[1], bool_0: true);
							unitPoint5 = list6[1];
							unitPoint6 = unitPoint;
							unitPoint7 = list6[0];
							unitPoint_ = unitPoint7;
							int index = text.Length - 1;
							string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array.Length == 2)
							{
								string text2 = array[0];
								index = text2.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection2 = ((text[index] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection2 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint5 = list6[1];
								unitPoint6 = unitPoint;
								unitPoint7 = list6[0];
							}
							if (unitPoint.IsEqual(unitPoint_5))
							{
								CircleParameter shapeParam = new CircleParameter(unitPoint5, num);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam));
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
								eArc3PDirection = eArc3PDirection2;
								list4.Add(int_);
							}
							else
							{
								CurveParameter shapeParam2 = new CurveParameter(unitPoint5, num, unitPoint6, unitPoint7, eArc3PDirection2);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
								list4.Add(int_);
							}
							unitPoint_2 = unitPoint;
							unitPoint2 = list6[0];
						}
						unitPoint = leadPoint.LiloPointOnShape;
					}
					if (text.Trim().Equals("8".ToString()))
					{
						continue;
					}
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals("8"))
					{
						List<UnitPoint> list7 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list7.Count == 0)
						{
							method_4(text, ref int_);
						}
						else if (list7.Count == 2)
						{
							leadPoint.LeadOutPoint = list7[0];
							leadPoint.LeadOutArcCenterPoint = list7[1];
							UnitPoint unitPoint8 = list7[0];
							UnitPoint unitPoint9 = list7[1];
							UnitPoint unitPoint10 = list7[0];
							UnitPoint unitPoint11 = unitPoint;
							double num2 = PointHelper.Distance(list7[0], list7[1], bool_0: true);
							unitPoint9 = list7[1];
							unitPoint10 = unitPoint;
							unitPoint11 = list7[0];
							unitPoint_ = unitPoint11;
							int index2 = text.Length - 1;
							string[] array2 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array2.Length == 2)
							{
								string text3 = array2[0];
								index2 = text3.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection3 = ((text[index2] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection3 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint9 = list7[1];
								unitPoint10 = unitPoint;
								unitPoint11 = list7[0];
							}
							if (unitPoint10.IsEqual(unitPoint11))
							{
								CircleParameter shapeParam3 = new CircleParameter(unitPoint9, num2);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam3));
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
								eArc3PDirection = eArc3PDirection3;
							}
							else
							{
								CurveParameter shapeParam4 = new CurveParameter(unitPoint9, num2, unitPoint10, unitPoint11, eArc3PDirection3);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
							}
							list4.Add(int_);
							unitPoint3 = unitPoint8;
							unitPoint_3 = unitPoint;
							unitPoint = unitPoint8;
						}
						else
						{
							leadPoint.LeadOutPoint = list7[0];
							leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
							UnitPoint unitPoint12 = list7[0];
							list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint12)));
							list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
							unitPoint3 = unitPoint12;
							unitPoint_3 = unitPoint;
							unitPoint = unitPoint12;
							list4.Add(int_);
						}
						text = streamReader.ReadLine();
						int_++;
					}
					bool flag = false;
					bool flag2 = false;
					IDrawObject drawObject = list2.First();
					IDrawObject drawObject2 = list2.Last();
					if (unitPoint_2.EqualsInPrecision4(unitPoint3))
					{
						flag = false;
						flag2 = false;
					}
					if (unitPoint_2.EqualsInPrecision4(unitPoint_3) || unitPoint_2.EqualsInPrecision4(unitPoint2))
					{
						flag = false;
					}
					if (unitPoint2.EqualsInPrecision4(unitPoint3) || unitPoint3.EqualsInPrecision4(unitPoint_3))
					{
						flag2 = false;
					}
					if (flag)
					{
						list3.Add(drawObject.Clone());
						list2.Remove(drawObject);
					}
					else
					{
						leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
					}
					if (flag2)
					{
						list3.Add(drawObject2.Clone());
						list2.Remove(drawObject2);
					}
					else
					{
						leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
					}
					EssiCloseShape essiCloseShape = new EssiCloseShape();
					essiCloseShape.CamShapeId = camShapeId;
					leadPoint.DrawObjects = new List<IDrawObject>();
					leadPoint.DrawObjects.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(list2));
					List<IDrawObject> list8 = new List<IDrawObject>();
					foreach (IDrawObject item in list2)
					{
						if (item is CurveTool)
						{
							CurveParameter curveParameter = item.ShapeParam as CurveParameter;
							ArcParameter arcParameter = CurveParameter.GetArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
							list8.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
						}
						else
						{
							list8.Add(item);
						}
					}
					essiCloseShape.DrawingShapes.AddRange(list8);
					essiCloseShape.LeadDrawingShapes.AddRange(list3);
					if (leadPoint is CloseShapeLeadPoint)
					{
						for (int j = 0; j < list3.Count; j++)
						{
							if (list3[j] is CurveTool)
							{
								CurveParameter curveParameter2 = list3[j].ShapeParam as CurveParameter;
								ArcParameter arcParameter2 = CurveParameter.GetArcParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
								list3[j] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
							}
						}
						if (flag)
						{
							leadPoint.LeadInObject = list3.First();
						}
						if (flag2)
						{
							leadPoint.LeadOutObject = list3.Last();
						}
					}
					essiCloseShape.EssiCommandLineNos.AddRange(list4);
					essiCloseShape.IsLeadInPresent = flag;
					essiCloseShape.IsLeadOutPresent = flag2;
					essiCloseShape.CheckForCloseShape();
					if (list2.FindIndex((IDrawObject idrawObject_0) => idrawObject_0 is CircleTool) > -1)
					{
						if (eArc3PDirection.HasValue)
						{
							leadPoint.CuttingDirection = ((eArc3PDirection != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
						}
					}
					else
					{
						leadPoint.CuttingDirection = ((ShapeHelper.GetDirection(leadPoint.DrawObjects) != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
					}
					if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.OpenShape)
					{
						leadPoint = new OpenShapeLeadPoint(leadPoint);
					}
					else if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.Cutting && leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						leadPoint = new InnerCloseShapeLeadPoint(leadPoint);
					}
					essiCloseShape.LeadInOutPoint = leadPoint;
					list_0.Add(leadPoint);
					list.Add(essiCloseShape);
					list4.Clear();
					list2.Clear();
					list3.Clear();
					camShapeId = string.Empty;
					eArc3PDirection = null;
					leadPoint = new OuterCloseShapeLeadPoint();
				}
				else if (text.Trim().Equals(9.ToString()))
				{
					leadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
					for (int num3 = 0; num3 < 2; num3++)
					{
						if (list2.Count != 0)
						{
							break;
						}
						text = streamReader.ReadLine();
						int_++;
						if (text.Trim().Equals(10.ToString()))
						{
							break;
						}
						List<UnitPoint> list9 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list9.Count == 0)
						{
							method_4(text, ref int_);
							continue;
						}
						if (list9.Count == 1)
						{
							leadPoint.LiloPointOnShape = list9[0];
							UnitPoint unitPoint13 = list9[0];
							if (!unitPoint.EqualsInPrecision(unitPoint13, 0.001))
							{
								IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint13));
								drawObject3.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject3);
								list4.Add(int_);
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
							}
							unitPoint = leadPoint.LiloPointOnShape;
							continue;
						}
						leadPoint.LiloPointOnShape = list9[0];
						leadPoint.LeadInArcCenterPoint = list9[1];
						UnitPoint unitPoint_6 = list9[0];
						UnitPoint unitPoint14 = list9[1];
						UnitPoint unitPoint15 = list9[0];
						UnitPoint unitPoint16 = unitPoint;
						double num4 = PointHelper.Distance(list9[0], list9[1], bool_0: true);
						unitPoint14 = list9[1];
						unitPoint15 = unitPoint;
						unitPoint16 = list9[0];
						unitPoint_ = unitPoint16;
						int index3 = text.Length - 1;
						string[] array3 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						if (array3.Length == 2)
						{
							string text4 = array3[0];
							index3 = text4.Length - 1;
						}
						CommonEnums.eArc3PDirection eArc3PDirection4 = ((text[index3] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
						if (eArc3PDirection4 == CommonEnums.eArc3PDirection.kCCW)
						{
							unitPoint14 = list9[1];
							unitPoint15 = unitPoint;
							unitPoint16 = list9[0];
						}
						if (unitPoint.IsEqual(unitPoint_6))
						{
							CircleParameter shapeParam5 = new CircleParameter(unitPoint14, num4);
							IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam5);
							drawObject4.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject4);
							eArc3PDirection = eArc3PDirection4;
							list4.Add(int_);
						}
						else
						{
							CurveParameter curveParameter3 = new CurveParameter(unitPoint14, num4, unitPoint15, unitPoint16, eArc3PDirection4);
							IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle, curveParameter3.Direction));
							drawObject5.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject5);
							list4.Add(int_);
						}
						list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
						unitPoint = leadPoint.LiloPointOnShape;
					}
					if (text.Trim().Equals(10.ToString()))
					{
						continue;
					}
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals(10.ToString()))
					{
						List<UnitPoint> list10 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list10.Count == 0)
						{
							method_4(text, ref int_);
						}
						else if (list10.Count == 2)
						{
							leadPoint.LeadOutPoint = list10[0];
							leadPoint.LeadOutArcCenterPoint = list10[1];
							UnitPoint unitPoint17 = list10[0];
							UnitPoint unitPoint18 = list10[1];
							UnitPoint unitPoint19 = list10[0];
							UnitPoint unitPoint20 = unitPoint;
							double num5 = PointHelper.Distance(list10[0], list10[1], bool_0: true);
							unitPoint18 = list10[1];
							unitPoint19 = unitPoint;
							unitPoint20 = list10[0];
							unitPoint_ = unitPoint20;
							int index4 = text.Length - 1;
							string[] array4 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array4.Length == 2)
							{
								string text5 = array4[0];
								index4 = text5.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection5 = ((text[index4] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection5 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint18 = list10[1];
								unitPoint19 = unitPoint;
								unitPoint20 = list10[0];
							}
							if (unitPoint19.IsEqual(unitPoint20))
							{
								CircleParameter shapeParam6 = new CircleParameter(unitPoint18, num5);
								IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam6);
								drawObject6.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject6);
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
							}
							else
							{
								CurveParameter curveParameter4 = new CurveParameter(unitPoint18, num5, unitPoint19, unitPoint20, eArc3PDirection5);
								IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle, curveParameter4.Direction));
								drawObject7.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject7);
								list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
							}
							list4.Add(int_);
							unitPoint = unitPoint17;
						}
						else
						{
							leadPoint.LeadOutPoint = list10[0];
							leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
							UnitPoint unitPoint21 = list10[0];
							IDrawObject drawObject8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint21));
							drawObject8.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject8);
							unitPoint = unitPoint21;
							list4.Add(int_);
							list2.Last().ShapeParam.DAngle = unitPoint_4.YWhole;
						}
						text = streamReader.ReadLine();
						int_++;
					}
					EssiCloseShape essiCloseShape2 = new EssiCloseShape();
					essiCloseShape2.CamShapeId = camShapeId;
					essiCloseShape2.DrawingShapes.AddRange(list2);
					leadPoint.DrawObjects = new List<IDrawObject>();
					leadPoint.DrawObjects.AddRange(list2);
					leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
					leadPoint = (essiCloseShape2.LeadInOutPoint = new MarkingShapeLeadPoint(leadPoint));
					essiCloseShape2.OperationMode = CommonEnums.eOperationMode.Marking;
					essiCloseShape2.EssiCommandLineNos.AddRange(list4);
					essiCloseShape2.IsLeadInPresent = false;
					essiCloseShape2.IsLeadOutPresent = false;
					list_0.Add(leadPoint);
					list.Add(essiCloseShape2);
					list2.Clear();
					list4.Clear();
					camShapeId = string.Empty;
					leadPoint = new OuterCloseShapeLeadPoint();
				}
				if (!text.Trim().Equals("3"))
				{
					continue;
				}
				if (ReadEssiComment(streamReader, ref text, ref int_, ref camShapeId) is { } header)
				{
					essiHeaderDetail_0 = header;
					unitPoint_ = header.OriginPoint;
					unitPoint = header.OriginPoint;
				}
			}
			streamReader.Close();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list;
	}

	private List<EssiCloseShape> method_3(string string_3, ref List<LeadPoint> list_0, out EssiHeaderDetail essiHeaderDetail_0)
	{
		essiHeaderDetail_0 = null;
		List<EssiCloseShape> list = new List<EssiCloseShape>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		List<int> list4 = new List<int>();
		list_0.Clear();
		try
		{
			StreamReader streamReader = new StreamReader(string_3);
			string text = string.Empty;
			int int_ = -1;
			UnitPoint unitPoint_ = new UnitPoint(0.0, 0.0);
			UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
			LeadPoint leadPoint = new OuterCloseShapeLeadPoint();
			UnitPoint unitPoint_2 = UnitPoint.Empty;
			UnitPoint unitPoint2 = UnitPoint.Empty;
			UnitPoint unitPoint3 = UnitPoint.Empty;
			UnitPoint unitPoint_3 = UnitPoint.Empty;
			UnitPoint unitPoint_4 = UnitPoint.Empty;
			CommonEnums.eArc3PDirection? eArc3PDirection = null;
			string camShapeId = string.Empty;
			while (text != null)
			{
				text = streamReader.ReadLine();
				int_++;
				if (text == null)
				{
					break;
				}
				if (text.Trim().Equals("5"))
				{
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals("6"))
					{
						List<UnitPoint> list5 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list5.Count == 0)
						{
							method_4(text, ref int_);
						}
						else
						{
							unitPoint = list5.LastOrDefault();
							leadPoint.LeadInPoint = unitPoint_;
						}
						text = streamReader.ReadLine();
						int_++;
					}
				}
				else if (text.Trim().Equals("7"))
				{
					for (int i = 0; i < 2 && list2.Count == 0; i++)
					{
						text = streamReader.ReadLine();
						int_++;
						if (text.Trim().Equals("8".ToString()))
						{
							break;
						}
						List<UnitPoint> list6 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list6.Count == 0)
						{
							method_4(text, ref int_);
							continue;
						}
						if (list6.Count == 1)
						{
							if (unitPoint.EqualsInPrecision4(list6[0]))
							{
								i--;
								continue;
							}
							leadPoint.LiloPointOnShape = list6[0];
							UnitPoint unitPoint4 = list6[0];
							if (!unitPoint.IsEqual(unitPoint4))
							{
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint4)));
								list4.Add(int_);
								unitPoint_2 = unitPoint;
								unitPoint2 = unitPoint4;
							}
							else
							{
								unitPoint_2 = unitPoint;
								unitPoint2 = unitPoint;
							}
						}
						else
						{
							leadPoint.LiloPointOnShape = list6[0];
							leadPoint.LeadInArcCenterPoint = list6[1];
							UnitPoint unitPoint_5 = list6[0];
							UnitPoint unitPoint5 = list6[1];
							UnitPoint unitPoint6 = list6[0];
							UnitPoint unitPoint7 = unitPoint;
							double num = PointHelper.Distance(list6[0], list6[1], bool_0: true);
							unitPoint5 = list6[1];
							unitPoint6 = unitPoint;
							unitPoint7 = list6[0];
							unitPoint_ = unitPoint7;
							int index = text.Length - 1;
							string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array.Length == 2)
							{
								string text2 = array[0];
								index = text2.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection2 = ((text[index] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection2 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint5 = list6[1];
								unitPoint6 = unitPoint;
								unitPoint7 = list6[0];
							}
							if (unitPoint.IsEqual(unitPoint_5))
							{
								CircleParameter shapeParam = new CircleParameter(unitPoint5, num);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam));
								eArc3PDirection = eArc3PDirection2;
								list4.Add(int_);
							}
							else
							{
								CurveParameter shapeParam2 = new CurveParameter(unitPoint5, num, unitPoint6, unitPoint7, eArc3PDirection2);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
								list4.Add(int_);
							}
							unitPoint_2 = unitPoint;
							unitPoint2 = list6[0];
						}
						unitPoint = leadPoint.LiloPointOnShape;
					}
					if (text.Trim().Equals("8".ToString()))
					{
						continue;
					}
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals("8"))
					{
						List<UnitPoint> list7 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list7.Count == 0)
						{
							method_4(text, ref int_);
						}
						else if (list7.Count == 2)
						{
							leadPoint.LeadOutPoint = list7[0];
							leadPoint.LeadOutArcCenterPoint = list7[1];
							UnitPoint unitPoint8 = list7[0];
							UnitPoint unitPoint9 = list7[1];
							UnitPoint unitPoint10 = list7[0];
							UnitPoint unitPoint11 = unitPoint;
							double num2 = PointHelper.Distance(list7[0], list7[1], bool_0: true);
							unitPoint9 = list7[1];
							unitPoint10 = unitPoint;
							unitPoint11 = list7[0];
							unitPoint_ = unitPoint11;
							int index2 = text.Length - 1;
							string[] array2 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array2.Length == 2)
							{
								string text3 = array2[0];
								index2 = text3.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection3 = ((text[index2] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection3 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint9 = list7[1];
								unitPoint10 = unitPoint;
								unitPoint11 = list7[0];
							}
							if (unitPoint10.IsEqual(unitPoint11))
							{
								CircleParameter shapeParam3 = new CircleParameter(unitPoint9, num2);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam3));
								eArc3PDirection = eArc3PDirection3;
							}
							else
							{
								CurveParameter shapeParam4 = new CurveParameter(unitPoint9, num2, unitPoint10, unitPoint11, eArc3PDirection3);
								list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
							}
							list4.Add(int_);
							unitPoint3 = unitPoint8;
							unitPoint_3 = unitPoint;
							unitPoint = unitPoint8;
						}
						else
						{
							leadPoint.LeadOutPoint = list7[0];
							leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
							UnitPoint unitPoint12 = list7[0];
							list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint12)));
							unitPoint3 = unitPoint12;
							unitPoint_3 = unitPoint;
							unitPoint = unitPoint12;
							list4.Add(int_);
						}
						text = streamReader.ReadLine();
						int_++;
					}
					bool flag = false;
					bool flag2 = false;
					if (list2.Count > 1)
					{
						flag = true;
					}
					if (list2.Count > 2)
					{
						flag2 = true;
					}
					IDrawObject drawObject = list2.First();
					IDrawObject drawObject2 = list2.Last();
					if (unitPoint_2.EqualsInPrecision4(unitPoint3))
					{
						flag = false;
						flag2 = false;
					}
					if (unitPoint_2.EqualsInPrecision4(unitPoint_3) || unitPoint_2.EqualsInPrecision4(unitPoint2))
					{
						flag = false;
					}
					if (unitPoint2.EqualsInPrecision4(unitPoint3) || unitPoint3.EqualsInPrecision4(unitPoint_3))
					{
						flag2 = false;
					}
					if (flag)
					{
						list3.Add(drawObject.Clone());
						list2.Remove(drawObject);
					}
					else
					{
						leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
					}
					if (flag2)
					{
						list3.Add(drawObject2.Clone());
						list2.Remove(drawObject2);
					}
					else
					{
						leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
					}
					EssiCloseShape essiCloseShape = new EssiCloseShape();
					essiCloseShape.CamShapeId = camShapeId;
					leadPoint.DrawObjects = new List<IDrawObject>();
					leadPoint.DrawObjects.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(list2));
					List<IDrawObject> list8 = new List<IDrawObject>();
					foreach (IDrawObject item in list2)
					{
						if (item is CurveTool)
						{
							CurveParameter curveParameter = item.ShapeParam as CurveParameter;
							ArcParameter arcParameter = CurveParameter.GetArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
							list8.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
						}
						else
						{
							list8.Add(item);
						}
					}
					essiCloseShape.DrawingShapes.AddRange(list8);
					essiCloseShape.LeadDrawingShapes.AddRange(list3);
					if (leadPoint is CloseShapeLeadPoint)
					{
						for (int j = 0; j < list3.Count; j++)
						{
							if (list3[j] is CurveTool)
							{
								CurveParameter curveParameter2 = list3[j].ShapeParam as CurveParameter;
								ArcParameter arcParameter2 = CurveParameter.GetArcParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
								list3[j] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
							}
						}
						if (flag)
						{
							leadPoint.LeadInObject = list3.First();
						}
						if (flag2)
						{
							leadPoint.LeadOutObject = list3.Last();
						}
					}
					essiCloseShape.EssiCommandLineNos.AddRange(list4);
					essiCloseShape.IsLeadInPresent = flag;
					essiCloseShape.IsLeadOutPresent = flag2;
					essiCloseShape.CheckForCloseShape();
					if (list2.FindIndex((IDrawObject idrawObject_0) => idrawObject_0 is CircleTool) > -1)
					{
						if (eArc3PDirection.HasValue)
						{
							leadPoint.CuttingDirection = ((eArc3PDirection != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
						}
					}
					else
					{
						leadPoint.CuttingDirection = ((ShapeHelper.GetDirection(leadPoint.DrawObjects) != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
					}
					if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.OpenShape)
					{
						leadPoint = new OpenShapeLeadPoint(leadPoint);
					}
					else if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.Cutting && leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
					{
						leadPoint = new InnerCloseShapeLeadPoint(leadPoint);
					}
					essiCloseShape.LeadInOutPoint = leadPoint;
					list_0.Add(leadPoint);
					list.Add(essiCloseShape);
					list4.Clear();
					list2.Clear();
					list3.Clear();
					camShapeId = string.Empty;
					eArc3PDirection = null;
					leadPoint = new OuterCloseShapeLeadPoint();
				}
				else if (text.Trim().Equals(9.ToString()))
				{
					leadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
					for (int num3 = 0; num3 < 2; num3++)
					{
						if (list2.Count != 0)
						{
							break;
						}
						text = streamReader.ReadLine();
						int_++;
						if (text.Trim().Equals(10.ToString()))
						{
							break;
						}
						List<UnitPoint> list9 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list9.Count == 0)
						{
							method_4(text, ref int_);
							continue;
						}
						if (list9.Count == 1)
						{
							leadPoint.LiloPointOnShape = list9[0];
							UnitPoint unitPoint13 = list9[0];
							if (!unitPoint.EqualsInPrecision(unitPoint13, 0.001))
							{
								IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint13));
								drawObject3.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject3);
								list4.Add(int_);
							}
							unitPoint = leadPoint.LiloPointOnShape;
							continue;
						}
						leadPoint.LiloPointOnShape = list9[0];
						leadPoint.LeadInArcCenterPoint = list9[1];
						UnitPoint unitPoint_6 = list9[0];
						UnitPoint unitPoint14 = list9[1];
						UnitPoint unitPoint15 = list9[0];
						UnitPoint unitPoint16 = unitPoint;
						double num4 = PointHelper.Distance(list9[0], list9[1], bool_0: true);
						unitPoint14 = list9[1];
						unitPoint15 = unitPoint;
						unitPoint16 = list9[0];
						unitPoint_ = unitPoint16;
						int index3 = text.Length - 1;
						string[] array3 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
						if (array3.Length == 2)
						{
							string text4 = array3[0];
							index3 = text4.Length - 1;
						}
						CommonEnums.eArc3PDirection eArc3PDirection4 = ((text[index3] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
						if (eArc3PDirection4 == CommonEnums.eArc3PDirection.kCCW)
						{
							unitPoint14 = list9[1];
							unitPoint15 = unitPoint;
							unitPoint16 = list9[0];
						}
						if (unitPoint.IsEqual(unitPoint_6))
						{
							CircleParameter shapeParam5 = new CircleParameter(unitPoint14, num4);
							IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam5);
							drawObject4.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject4);
							eArc3PDirection = eArc3PDirection4;
							list4.Add(int_);
						}
						else
						{
							CurveParameter curveParameter3 = new CurveParameter(unitPoint14, num4, unitPoint15, unitPoint16, eArc3PDirection4);
							IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle, curveParameter3.Direction));
							drawObject5.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject5);
							list4.Add(int_);
						}
						unitPoint = leadPoint.LiloPointOnShape;
					}
					if (text.Trim().Equals(10.ToString()))
					{
						continue;
					}
					text = streamReader.ReadLine();
					int_++;
					while (!text.Trim().Equals(10.ToString()))
					{
						List<UnitPoint> list10 = ReadMove(text, ref unitPoint_, out unitPoint_4);
						if (list10.Count == 0)
						{
							method_4(text, ref int_);
						}
						else if (list10.Count == 2)
						{
							leadPoint.LeadOutPoint = list10[0];
							leadPoint.LeadOutArcCenterPoint = list10[1];
							UnitPoint unitPoint17 = list10[0];
							UnitPoint unitPoint18 = list10[1];
							UnitPoint unitPoint19 = list10[0];
							UnitPoint unitPoint20 = unitPoint;
							double num5 = PointHelper.Distance(list10[0], list10[1], bool_0: true);
							unitPoint18 = list10[1];
							unitPoint19 = unitPoint;
							unitPoint20 = list10[0];
							unitPoint_ = unitPoint20;
							int index4 = text.Length - 1;
							string[] array4 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
							if (array4.Length == 2)
							{
								string text5 = array4[0];
								index4 = text5.Length - 1;
							}
							CommonEnums.eArc3PDirection eArc3PDirection5 = ((text[index4] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
							if (eArc3PDirection5 == CommonEnums.eArc3PDirection.kCCW)
							{
								unitPoint18 = list10[1];
								unitPoint19 = unitPoint;
								unitPoint20 = list10[0];
							}
							if (unitPoint19.IsEqual(unitPoint20))
							{
								CircleParameter shapeParam6 = new CircleParameter(unitPoint18, num5);
								IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam6);
								drawObject6.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject6);
							}
							else
							{
								CurveParameter curveParameter4 = new CurveParameter(unitPoint18, num5, unitPoint19, unitPoint20, eArc3PDirection5);
								IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle, curveParameter4.Direction));
								drawObject7.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
								list2.Add(drawObject7);
							}
							list4.Add(int_);
							unitPoint = unitPoint17;
						}
						else
						{
							leadPoint.LeadOutPoint = list10[0];
							leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
							UnitPoint unitPoint21 = list10[0];
							IDrawObject drawObject8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint21));
							drawObject8.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
							list2.Add(drawObject8);
							unitPoint = unitPoint21;
							list4.Add(int_);
						}
						text = streamReader.ReadLine();
						int_++;
					}
					EssiCloseShape essiCloseShape2 = new EssiCloseShape();
					essiCloseShape2.CamShapeId = camShapeId;
					essiCloseShape2.DrawingShapes.AddRange(list2);
					leadPoint.DrawObjects = new List<IDrawObject>();
					leadPoint.DrawObjects.AddRange(list2);
					leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
					leadPoint = (essiCloseShape2.LeadInOutPoint = new MarkingShapeLeadPoint(leadPoint));
					essiCloseShape2.OperationMode = CommonEnums.eOperationMode.Marking;
					essiCloseShape2.EssiCommandLineNos.AddRange(list4);
					essiCloseShape2.IsLeadInPresent = false;
					essiCloseShape2.IsLeadOutPresent = false;
					list_0.Add(leadPoint);
					list.Add(essiCloseShape2);
					list2.Clear();
					list4.Clear();
					camShapeId = string.Empty;
					leadPoint = new OuterCloseShapeLeadPoint();
				}
				if (!text.Trim().Equals("3"))
				{
					continue;
				}
				if (ReadEssiComment(streamReader, ref text, ref int_, ref camShapeId) is { } header)
				{
					essiHeaderDetail_0 = header;
					unitPoint_ = header.OriginPoint;
					unitPoint = header.OriginPoint;
				}
			}
			streamReader.Close();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list;
	}

	private void method_4(string string_3, ref int int_0)
	{
	}

	public static void EncodeBinaryFileToTextFile(string string_3, string string_4)
	{
		byte[] array;
		try
		{
			array = File.ReadAllBytes(string_3);
		}
		catch (Exception ex)
		{
			Console.WriteLine("{0}", ex.Message);
			return;
		}
		string value;
		try
		{
			value = Convert.ToBase64String(array, 0, array.Length);
		}
		catch (ArgumentNullException)
		{
			Console.WriteLine("Binary data array is null.");
			return;
		}
		try
		{
			StreamWriter streamWriter = new StreamWriter(string_4, append: false, Encoding.ASCII);
			streamWriter.Write(value);
			streamWriter.Close();
		}
		catch (Exception ex3)
		{
			Console.WriteLine("{0}", ex3.Message);
		}
	}

	public static bool IsText(out Encoding encoding_0, string string_3, int int_0)
	{
		using FileStream fileStream = File.OpenRead(string_3);
		byte[] array = new byte[int_0];
		char[] array2 = new char[int_0];
		bool flag = true;
		int num = fileStream.Read(array, 0, array.Length);
		fileStream.Seek(0L, SeekOrigin.Begin);
		if (array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			encoding_0 = Encoding.UTF8;
		}
		else if (array[0] == 254 && array[1] == byte.MaxValue)
		{
			encoding_0 = Encoding.Unicode;
		}
		else if (array[0] == 0 && array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
		{
			encoding_0 = Encoding.UTF32;
		}
		else if (array[0] == 43 && array[1] == 47 && array[2] == 118)
		{
#pragma warning disable SYSLIB0001
			encoding_0 = Encoding.UTF7;
#pragma warning restore SYSLIB0001
		}
		else
		{
			encoding_0 = Encoding.Default;
		}
		using (StreamReader streamReader = new StreamReader(fileStream))
		{
			streamReader.Read(array2, 0, array2.Length);
		}
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using StreamWriter streamWriter = new StreamWriter(memoryStream, encoding_0);
			streamWriter.Write(array2);
			streamWriter.Flush();
			byte[] buffer = memoryStream.GetBuffer();
			for (int i = 0; i < num; i++)
			{
				if (!flag)
				{
					break;
				}
				flag = array[i] == buffer[i];
			}
		}
		return flag;
	}

	public static Encoding GetFileEncoding(string string_3)
	{
		Encoding result = Encoding.Default;
		using var reader = new BinaryReader(File.OpenRead(string_3));
		byte[] array = reader.ReadBytes(4);
		if (array.Length >= 3 && array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			result = Encoding.UTF8;
		}
		else if (array.Length >= 2 && array[0] == 254 && array[1] == byte.MaxValue)
		{
			result = Encoding.Unicode;
		}
		else if (array.Length >= 4 && array[0] == 0 && array[1] == 0 && array[2] == 254 && array[3] == byte.MaxValue)
		{
			result = Encoding.UTF32;
		}
		else if (array.Length >= 3 && array[0] == 43 && array[1] == 47 && array[2] == 118)
		{
#pragma warning disable SYSLIB0001
			result = Encoding.UTF7;
#pragma warning restore SYSLIB0001
		}
		return result;
	}

	[CompilerGenerated]
	private static bool smethod_24(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_25(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static double smethod_26(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_27(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_28(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_29(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_30(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_31(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_32(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static double smethod_33(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static bool smethod_34(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_35(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static string smethod_36(EssiCloseShape essiCloseShape_0)
	{
		return essiCloseShape_0.CamShapeId;
	}

	[CompilerGenerated]
	private static bool smethod_37(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CircleTool;
	}

	[CompilerGenerated]
	private static bool smethod_38(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CircleTool;
	}

	[CompilerGenerated]
	private static bool smethod_39(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CircleTool;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_40(IDrawObject idrawObject_0)
	{
		return new List<UnitPoint>
		{
			idrawObject_0.ShapeParam.Points.First(),
			idrawObject_0.ShapeParam.Points.Last()
		};
	}
}
