using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
#if WINDOWS
using System.Windows.Media;
#else
using Avalonia.Media;
#endif
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using Vector2 = System.Numerics.Vector2;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class CopyAsArrayCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2036
	{
		public WPFCamCanvas camCanvas;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.ShapeParam.Layer = camCanvas.DataModel.ActiveLayer;
		}
	}

	[CompilerGenerated]
	private sealed class Class2037
	{
		public Class2036 class2036_0;

		public Tuple<string, UnitPoint> tuple_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID == tuple_0.Item1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2038
	{
		private sealed class Class2039
		{
			public Class2038 class2038_0;

			public string string_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return (string)camshapeTool_0.Data == string_0;
			}
		}

		private sealed class Class2040
		{
			public Class2038 class2038_0;

			public string string_0;

			public bool method_0(KeyValuePair<IPartInfo, int> keyValuePair_0)
			{
				return keyValuePair_0.Key.Data == string_0;
			}
		}

		public WPFCamCanvas camCanvas;

		public Dictionary<string, int> dictionary_0;

		public Dictionary<IPartInfo, int> dictionary_1;

		public IEnumerable<CAMShapeTool> ienumerable_0;

		public IPartInfo method_0(string string_0)
		{
			return PartPanelHelper.GetPartInfoFromData(string_0, camCanvas);
		}

		public int method_1(string string_0)
		{
			return ienumerable_0.Count((CAMShapeTool camshapeTool_0) => (string)camshapeTool_0.Data == string_0);
		}

		public bool method_2(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
		{
			return dictionary_0.ContainsKey(keyValuePair_0.Key.Data);
		}

		public int method_3(int int_0, KeyValuePair<SinglePartInfo, int> keyValuePair_0)
		{
			return Math.Min(int_0, dictionary_0[keyValuePair_0.Key.Data]);
		}

		public bool method_4(string string_0)
		{
			return Enumerable.Count(dictionary_1, (KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Data == string_0) == 0;
		}

		public void method_5(string string_0)
		{
			dictionary_0.Remove(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2041
	{
		public KeyValuePair<string, int> part;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			string data = ipartInfo_0.Data;
			KeyValuePair<string, int> keyValuePair = part;
			return data.Equals(keyValuePair.Key);
		}
	}

	private EventHandler eventHandler_0;

	private UnitPoint unitPoint_1;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private bool bool_3;

	private List<double> list_0 = new List<double>();

	private List<CAMShapeTool> list_1 = new List<CAMShapeTool>();

	private ICanvasLayer icanvasLayer_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<IPartInfo, int>, string> func_2;

	[CompilerGenerated]
	private static Func<KeyValuePair<IPartInfo, int>, int> func_3;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, int>, int> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_6;

	[CompilerGenerated]
	private static Func<KeyValuePair<SinglePartInfo, int>, SinglePartInfo> func_7;

	[CompilerGenerated]
	private static Func<KeyValuePair<SinglePartInfo, int>, int> func_8;

	[CompilerGenerated]
	private static Func<KeyValuePair<IPartInfo, int>, bool> func_9;

	[CompilerGenerated]
	private static Func<KeyValuePair<IPartInfo, int>, bool> func_10;

	[CompilerGenerated]
	private static Func<KeyValuePair<SinglePartInfo, int>, SinglePartInfo> func_11;

	[CompilerGenerated]
	private static Func<KeyValuePair<SinglePartInfo, int>, int> func_12;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, int>, string> func_13;

	[CompilerGenerated]
	private static Func<KeyValuePair<SinglePartInfo, int>, string> func_14;

	public override WPFCommonCanvas CurrentCanvas
	{
		get
		{
			return base.CurrentCanvas;
		}
		set
		{
			base.CurrentCanvas = value;
			icanvasLayer_0 = base.CurrentCanvas.DataModel.TemporaryLayer;
		}
	}

	public event EventHandler OnManualNestingPartCopyAsArray
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			if (list_1.IsNullOrEmpty())
			{
				list_1 = CurrentCanvas.DataModel.GetSelectedObjects(method_12()).Cast<CAMShapeTool>().ToList();
			}
			if (!method_1(list_1))
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INSUFFICIENT_COPYASARRAY_PARTS"), CommonFunction.GetUIMessage("INVALID_COPYASARRAY_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return;
			}
			method_0();
			CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		if (list_1.IsNullOrEmpty())
		{
			list_1 = CurrentCanvas.DataModel.GetSelectedObjects(method_12()).Cast<CAMShapeTool>().ToList();
		}
		if (!method_1(list_1))
		{
			return;
		}
		MousePoint = mousePoint;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			if (!bool_3)
			{
				method_0();
			}
			else
			{
				method_3();
			}
			break;
		case CommandEnums.CommandSenderType.MouseUp:
			method_4();
			break;
		}
		CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		if (list_1.IsNullOrEmpty())
		{
			list_1 = CurrentCanvas.DataModel.GetSelectedObjects(method_12()).Cast<CAMShapeTool>().ToList();
		}
		if (!method_1(list_1))
		{
			return;
		}
		MousePoint = mousePoint;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			if (!bool_3)
			{
				method_0();
			}
			else
			{
				method_3();
			}
			break;
		case CommandEnums.CommandSenderType.MouseUp:
			method_4();
			CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayEnd;
			break;
		}
		CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
	}

	public override void Cancel()
	{
		icanvasLayer_0.DeleteAll();
		CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList().ForEach((IDrawObject idrawObject_0) =>
		{
			CurrentCanvas.DataModel.DeleteObject(idrawObject_0);
		});
		list_1.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.IsCopyAsArrayOriginal = false;
		});
		list_1.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.ShapeParam.Layer = CurrentCanvas.DataModel.ActiveLayer;
		});
		list_1.Clear();
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	public CopyAsArrayCommand()
	{
		CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayStart;
	}

	private void method_0()
	{
		List<CAMShapeTool> list = list_1.ToList();
		if (list.Count == 0)
		{
			return;
		}
		CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData();
		CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
		foreach (CAMShapeTool item in list_1)
		{
			CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.TemporaryLayer, item.Clone());
		}
		method_2(list);
		bool_3 = true;
	}

	private bool method_1(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		return method_8(ienumerable_0);
	}

	private void method_2(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		list_0 = new List<double>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		SizeF sizeForCopyAsArrayCommand = CopyAsArrayHelper.GetSizeForCopyAsArrayCommand(ienumerable_0, new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, CurrentCanvas.Width, CurrentCanvas.Height));
		SizeF sizeForCopyAsArraySingleRow = CopyAsArrayHelper.GetSizeForCopyAsArraySingleRow(ienumerable_0, new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, CurrentCanvas.Width, CurrentCanvas.Height));
		stopwatch.Stop();
		string value = $"Time elapsed: {stopwatch.Elapsed:hh\\:mm\\:ss\\:fffff}";
		Console.WriteLine(value);
		double_0 = sizeForCopyAsArrayCommand.Height;
		double_1 = sizeForCopyAsArrayCommand.Width;
		double_3 = sizeForCopyAsArraySingleRow.Height;
		double_2 = sizeForCopyAsArraySingleRow.Width;
		list_0.Clear();
		list_0.Add(double_2);
		list_0.Add(double_1);
		foreach (CAMShapeTool item in ienumerable_0)
		{
			item.IsCopyAsArrayOriginal = true;
		}
	}

	private void method_3()
	{
		if (list_1.IsNullOrEmpty())
		{
			return;
		}
		icanvasLayer_0.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList();
		List<CAMShapeTool> list = list_1.ToList();
		RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(list);
		Dictionary<string, int> dictionary = method_7(list, out var dictionary_);
		Dictionary<string, int> dictionary2 = dictionary_.ToDictionary((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Data, (KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Value);
		int num = dictionary.Min((KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Value);
		for (int num2 = 0; num2 < dictionary.Count; num2++)
		{
			string key = dictionary.Keys.ElementAt(num2);
			dictionary[key] = num * dictionary2[key];
		}
		double left = boundingRectangleLightIncludingBevel.Left;
		double top = boundingRectangleLightIncludingBevel.Top;
		double right = boundingRectangleLightIncludingBevel.Right;
		double bottom = boundingRectangleLightIncludingBevel.Bottom;
		unitPoint_1 = new UnitPoint(left, top);
		double num3 = double_0;
		double num4 = double_1;
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		if (MousePoint.XWhole < unitPoint.X)
		{
			MousePoint = new UnitPoint(unitPoint.X, MousePoint.YWhole);
		}
		if (MousePoint.YWhole < unitPoint.Y)
		{
			MousePoint = new UnitPoint(MousePoint.XWhole, unitPoint.Y);
		}
		int num5 = ((!(MousePoint.YWhole < unitPoint_1.YWhole)) ? 1 : (-1));
		int num6 = ((!(MousePoint.XWhole < unitPoint_1.XWhole)) ? 1 : (-1));
		double num7 = Math.Abs(MousePoint.YWhole - unitPoint_1.YWhole);
		double num8 = Math.Abs(MousePoint.XWhole - unitPoint_1.XWhole);
		int num9 = Convert.ToInt32(Math.Ceiling(num7 / num3));
		if (num9 == 0)
		{
			return;
		}
		if (CurrentCanvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			double num10 = wPFCamCanvas.ConfigurationSettings.SheetHeight - wPFCamCanvas.ConfigurationSettings.SheetTopMargin - wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
			if ((double)num9 * num3 > num10)
			{
				num9--;
			}
			if (num9 == 0)
			{
				return;
			}
		}
		num4 = list_0[Math.Min(num9, list_0.Count) - 1];
		int num11 = Convert.ToInt32(Math.Ceiling(num8 / num4));
		if (num11 == 0)
		{
			return;
		}
		UnitPoint unitPoint2 = new UnitPoint((double)num6 * num4, (double)num5 * num3);
		Dictionary<Vector2, int> dictionary3 = new Dictionary<Vector2, int>();
		List<List<Tuple<string, UnitPoint>>> list2 = new List<List<Tuple<string, UnitPoint>>>();
		for (int num12 = 0; num12 < num11; num12++)
		{
			double num13 = unitPoint_1.XWhole + unitPoint2.XWhole * (double)num12;
			if ((num13 + (right - left)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetWidth - CurrentCanvas.ObjConfiguration.SheetRightMargin) || num13.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetLeftMargin / 2.0))
			{
				break;
			}
			for (int num14 = 0; num14 < num9; num14++)
			{
				if (num14 == 0 && num12 == 0)
				{
					continue;
				}
				double num15 = unitPoint_1.YWhole + unitPoint2.YWhole * (double)num14;
				if ((num15 + (bottom - top)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetHeight - CurrentCanvas.ObjConfiguration.SheetTopMargin) || num15.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetBottomMargin / 2.0))
				{
					break;
				}
				List<Tuple<string, UnitPoint>> list3 = new List<Tuple<string, UnitPoint>>();
				UnitPoint item = new UnitPoint(num13 - left, num15 - top);
				for (int num16 = 0; num16 < list.Count; num16++)
				{
					CAMShapeTool cAMShapeTool = list[num16];
					if (!dictionary.ContainsKey(cAMShapeTool.Data.ToString()) || dictionary[cAMShapeTool.Data.ToString()] <= 0)
					{
						break;
					}
					Vector2 key2 = new Vector2((float)item.XWhole, 0f - (float)item.YWhole);
					if (!dictionary3.ContainsKey(key2))
					{
						dictionary3.Add(key2, num14);
					}
					list3.Add(new Tuple<string, UnitPoint>(cAMShapeTool.UniqueID, item));
					dictionary[cAMShapeTool.Data.ToString()]--;
				}
				list2.Add(list3);
			}
		}
		if (CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData == null)
		{
			CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData();
		}
		CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.BitmapOffsets = dictionary3;
		CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.ShapeOffsetsByGroup = list2;
		CurrentCanvas.DoInvalidate();
	}

	private void method_4()
	{
		List<List<Tuple<string, UnitPoint>>> shapeOffsetsByGroup = CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.ShapeOffsetsByGroup;
		if (shapeOffsetsByGroup == null || shapeOffsetsByGroup.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		foreach (List<Tuple<string, UnitPoint>> item2 in shapeOffsetsByGroup)
		{
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			using (List<Tuple<string, UnitPoint>>.Enumerator enumerator2 = item2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Func<CAMShapeTool, bool> func = null;
					Tuple<string, UnitPoint> tuple_0 = enumerator2.Current;
					List<CAMShapeTool> source = list_1;
					func = (CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID == tuple_0.Item1;
					CAMShapeTool cAMShapeTool = source.SingleOrDefault(func);
					if (cAMShapeTool != null)
					{
						CAMShapeTool cAMShapeTool2 = (CAMShapeTool)cAMShapeTool.Clone();
						UnitPoint item = tuple_0.Item2;
						cAMShapeTool2.Move(item);
						cAMShapeTool2.OffsettedPart = ((cAMShapeTool.OffsettedPart != null) ? cAMShapeTool.OffsettedPart.CloneWithSameId(bool_0: true) : null);
						if (cAMShapeTool2.OffsettedPart != null)
						{
							cAMShapeTool2.OffsettedPart.Move(item);
							cAMShapeTool2.OffsettedPart.MoveBevelCloseShape(item);
						}
						cAMShapeTool2.IsCopyAsArrayObject = true;
						cAMShapeTool2.UpdateMeasurementsAndLocation();
						CurrentCanvas.DataModel.AddObject(icanvasLayer_0, cAMShapeTool2);
						list2.Add(cAMShapeTool2);
					}
				}
			}
			CommonCutBySelectionCommand.UpdateCommonCutGroupID(list2);
			list.AddRange(list2);
		}
		WPFCamCanvas camCanvas = (WPFCamCanvas)CurrentCanvas;
		icanvasLayer_0.Objects.ToList();
		List<CAMShapeTool> list3 = list;
		camCanvas.DataModel.RemoveSelectedObjects();
		double num = camCanvas.ObjConfiguration.DistanceBetweenShapes / 2.0;
		double num2 = num;
		if (num2 > (double)CommonConstants.LineIntersectionTestTolerance)
		{
			num2 = num - (double)CommonConstants.LineIntersectionTestTolerance;
		}
		List<IDrawObject> list4 = camCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.IsCopyAsArrayObject && !idrawObject_0.IsCopyAsArrayOriginal).ToList();
		List<UsedPortionTool> list5 = camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
		List<IDrawObject> list6 = new List<IDrawObject>();
		foreach (CAMShapeTool item3 in list3)
		{
			CAMShapeTool cAMShapeTool3 = item3;
			if (cAMShapeTool3.OffsettedPart == null)
			{
				cAMShapeTool3.OffsettedPart = cAMShapeTool3.OffsetPart(num, bool_0: true);
				BevelOffset.OffsetBevelCloseShape(cAMShapeTool3.OffsettedPart, BevelCuttingType.Bottom, num, bool_3: false);
			}
			cAMShapeTool3.OffsettedPart.UpdateMeasurementsAndLocation();
			bool flag = false;
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				CAMShapeTool cAMShapeTool4 = (CAMShapeTool)list4[num3];
				if (cAMShapeTool4.OffsettedPart == null)
				{
					cAMShapeTool4.OffsettedPart = cAMShapeTool4.OffsetPart(num2, bool_0: true);
					BevelOffset.OffsetBevelCloseShape(cAMShapeTool4.OffsettedPart, BevelCuttingType.Bottom, num, bool_3: false);
				}
				cAMShapeTool4.OffsettedPart.UpdateMeasurementsAndLocation();
				CAMShapeTool cAMShapeTool5 = cAMShapeTool3;
				CAMShapeTool cAMShapeTool6 = cAMShapeTool4;
				if (cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea < cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea)
				{
					cAMShapeTool5 = cAMShapeTool4;
					cAMShapeTool6 = cAMShapeTool3;
				}
				ManualNestingCollisionResult manualNestingCollisionResult = method_6(cAMShapeTool5.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool5.OffsettedPart, cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer, cAMShapeTool6.OffsettedPart);
				if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					continue;
				}
				if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
				{
					int count = cAMShapeTool6.CAMShapeParam.ClosedShapeInnerObjects.Count;
					int num4;
					for (num4 = 0; num4 < count; num4++)
					{
						CloseShapeTool closeShapeTool = cAMShapeTool6.CAMShapeParam.ClosedShapeInnerObjects[num4];
						if (closeShapeTool.OffsettedInner == null)
						{
							closeShapeTool.OffsettedInner = closeShapeTool.OffsetPartInside(num, bool_0: true);
							BevelOffset.OffsetBevelCloseShape(closeShapeTool.OffsettedInner, BevelCuttingType.Bottom, num, bool_3: true);
						}
						closeShapeTool.OffsettedInner.UpdateMeasurementsAndLocation();
						CloseShapeTool offsettedPart = cAMShapeTool5.OffsettedPart;
						CloseShapeTool offsettedInner = closeShapeTool.OffsettedInner;
						ManualNestingCollisionResult manualNestingCollisionResult2 = method_6(cAMShapeTool5.CAMShapeParam.ClosedShapeOuterLayer, offsettedPart, closeShapeTool, offsettedInner);
						if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							if (manualNestingCollisionResult2.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
							{
								if (offsettedInner.BoundingArea < offsettedPart.BoundingArea)
								{
									flag = true;
									camCanvas.DataModel.DeleteObject(item3);
								}
								break;
							}
							continue;
						}
						flag = true;
						camCanvas.DataModel.DeleteObject(item3);
						break;
					}
					if (flag)
					{
						break;
					}
					if (num4 == count)
					{
						flag = true;
						camCanvas.DataModel.DeleteObject(item3);
						break;
					}
					continue;
				}
				flag = true;
				camCanvas.DataModel.DeleteObject(item3);
				break;
			}
			if (!flag && !list5.IsNullOrEmpty())
			{
				for (int num5 = 0; num5 < list5.Count; num5++)
				{
					UsedPortionTool usedPortionTool = list5[num5];
					cAMShapeTool3.UpdateMeasurementsAndLocation();
					ContourRelation intersectionDetail = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer
						.CompareContour(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer);
					if (intersectionDetail is ContourRelation.Within or ContourRelation.Contains or ContourRelation.Overlaps)
					{
						flag = true;
						camCanvas.DataModel.DeleteObject(item3);
						break;
					}
				}
			}
			if (!flag)
			{
				camCanvas.DataModel.DeleteObject(item3);
				item3.UpdateMeasurementsAndLocation();
				item3.OffsettedPart = null;
				list6.Add(item3);
				camCanvas.DataModel.AddObjectToSelectedList(item3);
			}
		}
		camCanvas.DataModel.AddObjects(camCanvas.DataModel.ActiveLayer, list6);
		icanvasLayer_0.DeleteAll();
		list_1.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.ShapeParam.Layer = camCanvas.DataModel.ActiveLayer;
		});
		camCanvas.SetShapeAndHoleIndex();
		foreach (IDrawObject item4 in CurrentCanvas.DataModel.ActiveDrawingObjects.ToList())
		{
			item4.IsCopyAsArrayObject = false;
			item4.IsCopyAsArrayOriginal = false;
			if (item4 is CAMShapeTool)
			{
				(item4 as CAMShapeTool).OffsettedPart = null;
			}
			item4.UpdateInRTree();
			item4.UpdateInRTreeDirect();
		}
		camCanvas.SaveShapesToMultiSheetDirectory();
		eventHandler_0(null, null);
		camCanvas.DataModel.RemoveSelectedObjects();
		camCanvas.SetCommand(new NoneCommand());
		camCanvas.DataModel.UpdateRTree();
		camCanvas.DoInvalidate();
		list_1.Clear();
	}

	private Dictionary<string, List<int>> method_5(List<CAMShapeTool> list_2, List<Tuple<string, UnitPoint>> list_3)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (CAMShapeTool item3 in list_2)
		{
			if (item3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
			{
				dictionary[item3.UniqueID] = item3.CommoncutGroupId;
			}
		}
		List<List<string>> list = new List<List<string>>();
		string item = list_3[0].Item1;
		List<string> list2 = new List<string>();
		list2.Add(item);
		List<string> list3 = list2;
		for (int i = 1; i < list_3.Count; i++)
		{
			string item2 = list_3[i].Item1;
			if (item2 == item)
			{
				list.Add(list3.ToList());
				list3 = new List<string>();
			}
			list3.Add(item2);
		}
		list.Add(list3.ToList());
		foreach (List<string> item4 in list)
		{
			foreach (string item5 in item4)
			{
				dictionary.ContainsKey(item5);
			}
		}
		Dictionary<string, List<int>> dictionary2 = new Dictionary<string, List<int>>();
		foreach (Tuple<string, UnitPoint> item6 in list_3)
		{
			if (dictionary.ContainsKey(item6.Item1))
			{
				if (dictionary2.ContainsKey(item6.Item1))
				{
					dictionary2[item6.Item1].Add(ApplicationExtensions.GetNextBaseIndex());
					continue;
				}
				dictionary2[item6.Item1] = new List<int> { ApplicationExtensions.GetNextBaseIndex() };
			}
		}
		return dictionary2;
	}

	private ManualNestingCollisionResult method_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CloseShapeTool closeShapeTool_2, CloseShapeTool closeShapeTool_3)
	{
		CloseShapeTool closeShapeTool_4 = null;
		bool flag = false;
		bool flag2;
		if (flag2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
		{
			closeShapeTool_4 = closeShapeTool_1.BottomBevelCloseShape;
			flag = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
		}
		CloseShapeTool closeShapeTool_5 = null;
		bool flag3 = false;
		bool flag4;
		if (flag4 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_3, BevelCuttingType.Bottom))
		{
			closeShapeTool_5 = closeShapeTool_3.BottomBevelCloseShape;
			flag3 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_2);
		}
		ManualNestingCollisionResult manualNestingCollisionResult = null;
		bool flag5 = false;
		bool flag6 = false;
		if (flag)
		{
			if (flag3)
			{
				flag5 = true;
				flag6 = true;
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_5, bool_0: true, bool_1: true);
				if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag6 = false;
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_3, flag5, bool_1: false);
				}
				if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag5 = false;
					flag6 = true;
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_5, bool_0: false, bool_1: true);
					if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag5 = false;
						flag6 = false;
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_3, bool_0: false, bool_1: false);
					}
				}
			}
			else
			{
				flag6 = false;
				if (flag4)
				{
					flag5 = true;
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_5, bool_0: true, flag6);
					if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag5 = false;
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_5, bool_0: false, flag6);
					}
				}
				else
				{
					flag5 = true;
					IntersectionDetectionHelper.IntersectionResult intersectionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_3, bool_0: true, flag6).IntersectionResult;
					flag5 = false;
					IntersectionDetectionHelper.IntersectionResult intersectionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_3, bool_0: false, flag6).IntersectionResult;
					if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection && intersectionResult2 == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						manualNestingCollisionResult = new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
					}
					else
					{
						manualNestingCollisionResult = ((intersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside || intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.IsInside) ? new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection) : new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside));
					}
				}
			}
		}
		else
		{
			flag5 = false;
			if (flag2)
			{
				if (flag3)
				{
					flag6 = true;
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_5, flag5, bool_1: true);
					if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
					{
						flag6 = false;
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_5, flag5, bool_1: false);
					}
				}
				else
				{
					flag6 = false;
					manualNestingCollisionResult = ((!flag4) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_3, flag5, flag6) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_4, closeShapeTool_5, flag5, flag6));
				}
			}
			else if (flag3)
			{
				flag6 = true;
				manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_5, flag5, bool_1: true);
				if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					flag6 = false;
					manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_3, flag5, bool_1: false);
				}
			}
			else
			{
				flag6 = false;
				manualNestingCollisionResult = ((!flag4) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_3, flag5, flag6) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_5, flag5, flag6));
			}
		}
		return manualNestingCollisionResult;
	}

	private Dictionary<string, int> method_7(IEnumerable<CAMShapeTool> ienumerable_0, out Dictionary<IPartInfo, int> dictionary_0)
	{
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
		Dictionary<string, int> dictionary_1 = new Dictionary<string, int>();
		Dictionary<IPartInfo, int> dictionary = new Dictionary<IPartInfo, int>();
		dictionary_0 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Data as string).Distinct().ToDictionary((string string_0) => PartPanelHelper.GetPartInfoFromData(string_0, camCanvas), (string string_0) => ienumerable_0.Count((CAMShapeTool camshapeTool_0) => (string)camshapeTool_0.Data == string_0));
		foreach (KeyValuePair<IPartInfo, int> item in dictionary_0)
		{
			if (item.Key is SinglePartInfo)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					dictionary[item.Key] += item.Value * currentSheetReplicateCount;
				}
				else
				{
					dictionary.Add(item.Key, item.Value * currentSheetReplicateCount);
				}
				continue;
			}
			Dictionary<SinglePartInfo, int> singleParts = PartPanelHelper.GetSingleParts(PartPanelHelper.GetPartInfoFromData(item.Key.Data, camCanvas), 1);
			Dictionary<SinglePartInfo, int> dictionary2 = singleParts.ToDictionary((KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Value);
			foreach (KeyValuePair<SinglePartInfo, int> item2 in dictionary2)
			{
				SinglePartInfo key = item2.Key;
				if (key != null)
				{
					if (dictionary.ContainsKey(item2.Key))
					{
						dictionary[key] += item2.Value * item.Value * currentSheetReplicateCount;
					}
					else
					{
						dictionary.Add(key, item2.Value * item.Value * currentSheetReplicateCount);
					}
				}
			}
			dictionary.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<IPartInfo, int> item3 in dictionary.Where((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key is SinglePartInfo))
		{
			if (dictionary_1.ContainsKey(item3.Key.Data))
			{
				dictionary_1[item3.Key.Data] /= item3.Value;
			}
			else
			{
				dictionary_1.Add(item3.Key.Data, item3.Key.RemainingParts / item3.Value);
			}
		}
		foreach (KeyValuePair<IPartInfo, int> item4 in dictionary.Where((KeyValuePair<IPartInfo, int> keyValuePair_0) => !(keyValuePair_0.Key is SinglePartInfo)))
		{
			Dictionary<SinglePartInfo, int> singleParts2 = PartPanelHelper.GetSingleParts(PartPanelHelper.GetPartInfoFromData(item4.Key.Data, camCanvas), 1);
			Dictionary<SinglePartInfo, int> source = singleParts2.ToDictionary((KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<SinglePartInfo, int> keyValuePair_0) => keyValuePair_0.Value);
			int num = source.Where((KeyValuePair<SinglePartInfo, int> keyValuePair_0) => dictionary_1.ContainsKey(keyValuePair_0.Key.Data)).Aggregate(int.MaxValue, (int int_0, KeyValuePair<SinglePartInfo, int> keyValuePair_0) => Math.Min(int_0, dictionary_1[keyValuePair_0.Key.Data]));
			dictionary_1.Add(item4.Key.Data, (num != int.MaxValue) ? num : 0);
		}
		Dictionary<IPartInfo, int> dictionary_2 = dictionary_0;
		List<string> list = (from keyValuePair_0 in dictionary_1
			select keyValuePair_0.Key into string_0
			where Enumerable.Count(dictionary_2, (KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Data == string_0) == 0
			select string_0).ToList();
		list.ForEach((string string_0) =>
		{
			dictionary_1.Remove(string_0);
		});
		return dictionary_1;
	}

	private bool method_8(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		bool result = true;
		Dictionary<string, int> dictionary = method_11(ienumerable_0);
		using (Dictionary<string, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<IPartInfo, bool> func = null;
				KeyValuePair<string, int> part = enumerator.Current;
				ObservableCollection<IPartInfo> partsCollection = wPFCamCanvas.PartsCollection;
				func = (IPartInfo ipartInfo_0) =>
				{
					string data = ipartInfo_0.Data;
					KeyValuePair<string, int> keyValuePair2 = part;
					return data.Equals(keyValuePair2.Key);
				};
				IPartInfo partInfo = partsCollection.FirstOrDefault(func);
				if (partInfo != null)
				{
					int remainingParts = partInfo.RemainingParts;
					KeyValuePair<string, int> keyValuePair = part;
					if (remainingParts < keyValuePair.Value)
					{
						result = false;
						break;
					}
					continue;
				}
				result = false;
				break;
			}
		}
		return result;
	}

	private IEnumerable<string> method_9(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<string> list = new List<string>();
		foreach (CAMShapeTool item in ienumerable_0)
		{
			list.AddRange(method_10(item.Data.ToString()));
		}
		return list;
	}

	private IEnumerable<string> method_10(string string_0)
	{
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		return from keyValuePair_0 in PartPanelHelper.GetSingleParts(PartPanelHelper.GetPartInfoFromData(string_0, wpfcamCanvas_), 1)
			select keyValuePair_0.Key.Data;
	}

	private Dictionary<string, int> method_11(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		IEnumerable<string> enumerable = method_9(ienumerable_0);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string item in enumerable)
		{
			if (dictionary.ContainsKey(item))
			{
				dictionary[item] = Convert.ToInt32(dictionary[item]) + 1;
			}
			else
			{
				dictionary.Add(item, 1);
			}
		}
		return dictionary;
	}

	private CommonEnums.eShape[] method_12()
	{
		List<CommonEnums.eShape> list = new List<CommonEnums.eShape>();
		list.Add(CommonEnums.eShape.Dimension);
		list.Add(CommonEnums.eShape.Image);
		return list.ToArray();
	}

	[CompilerGenerated]
	private void method_13(IDrawObject idrawObject_0)
	{
		CurrentCanvas.DataModel.DeleteObject(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsCopyAsArrayObject;
	}

	[CompilerGenerated]
	private static void smethod_1(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsCopyAsArrayOriginal = false;
	}

	[CompilerGenerated]
	private void method_14(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.ShapeParam.Layer = CurrentCanvas.DataModel.ActiveLayer;
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsCopyAsArrayObject;
	}

	[CompilerGenerated]
	private static string smethod_3(KeyValuePair<IPartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key.Data;
	}

	[CompilerGenerated]
	private static int smethod_4(KeyValuePair<IPartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static int smethod_5(KeyValuePair<string, int> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		if (!idrawObject_0.IsCopyAsArrayObject)
		{
			return !idrawObject_0.IsCopyAsArrayOriginal;
		}
		return false;
	}

	[CompilerGenerated]
	private static string smethod_7(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Data as string;
	}

	[CompilerGenerated]
	private static SinglePartInfo smethod_8(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_9(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static bool smethod_10(KeyValuePair<IPartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key is SinglePartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_11(KeyValuePair<IPartInfo, int> keyValuePair_0)
	{
		return !(keyValuePair_0.Key is SinglePartInfo);
	}

	[CompilerGenerated]
	private static SinglePartInfo smethod_12(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_13(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static string smethod_14(KeyValuePair<string, int> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static string smethod_15(KeyValuePair<SinglePartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key.Data;
	}
}
