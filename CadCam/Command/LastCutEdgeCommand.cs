using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CommonResources;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class LastCutEdgeCommand : BaseCommand
{
	private class Class1029
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private CloseShapeTool closeShapeTool_0;

		public string String_0
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		public int Int32_0
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		public CloseShapeTool CloseShapeTool_0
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
	}

	[CompilerGenerated]
	private sealed class Class1030
	{
		public Class1029 class1029_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID == class1029_0.String_0;
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != class1029_0.String_0;
		}

		public bool method_2(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID == class1029_0.String_0;
		}

		public bool method_3(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != class1029_0.String_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1031
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class1032
	{
		public Class1031 class1031_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1033
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class1034
	{
		public Class1033 class1033_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1035
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1036
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class1037
	{
		public Class1036 class1036_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			if (!(idrawObject_1.Id == idrawObject_0.Id))
			{
				return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
			}
			return true;
		}
	}

	private Avalonia.Controls.Window window_0;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	[CompilerGenerated]
	private List<IDrawObject> list_0;

	[CompilerGenerated]
	private List<IDrawObject> list_1;

	[CompilerGenerated]
	private List<IDrawObject> list_2;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_0;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, LeadPoint> func_2;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_3;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_4;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, LeadPoint> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_7;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, int> func_8;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, LeadPoint>, LeadPoint> func_9;

	private CommonEnums.ApplyOperationMode ApplyOperationMode
	{
		[CompilerGenerated]
		get
		{
			return applyOperationMode_0;
		}
		[CompilerGenerated]
		set
		{
			applyOperationMode_0 = value;
		}
	}

	public List<IDrawObject> ClickedSideLastCutEdges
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

	public List<IDrawObject> ClickedTopLastCutEdges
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

	public List<IDrawObject> ClickedBottomLastCutEdges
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

	private Avalonia.Controls.Window ParentWindow
	{
		get
		{
			if (window_0 != null)
			{
				return window_0;
			}
			window_0 = GetParentWindow();
			return window_0;
		}
	}

	public LastCutEdgeCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		ShowCommandStatus(CurrentCommandStatusExtended);
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		MousePoint = mousePoint;
		if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
		{
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			if (!method_7(wPFCamCanvas))
			{
				return;
			}
			ShowOptionsForSelection();
			Class1029 class1029_0 = null;
			wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			switch (ApplyOperationMode)
			{
			case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
				method_8(wPFCamCanvas, bool_3: true, MousePoint, out class1029_0);
				break;
			case CommonEnums.ApplyOperationMode.SamePositionParts:
				if (method_8(wPFCamCanvas, bool_3: true, MousePoint, out class1029_0) && class1029_0 != null)
				{
					CAMShapeTool camshapeTool_2 = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == class1029_0.String_0);
					method_10(wPFCamCanvas, camshapeTool_2, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
					List<CAMShapeTool> list_2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
						where cAMShapeTool.UniqueID != class1029_0.String_0
						select cAMShapeTool).ToList();
					method_9(list_2, camshapeTool_2, MousePoint, class1029_0, bool_3: true);
				}
				break;
			case CommonEnums.ApplyOperationMode.AllIdenticalParts:
				if (method_8(wPFCamCanvas, bool_3: true, MousePoint, out class1029_0) && class1029_0 != null)
				{
					CAMShapeTool camshapeTool_ = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == class1029_0.String_0);
					method_10(wPFCamCanvas, camshapeTool_, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
					List<CAMShapeTool> list_ = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
						where cAMShapeTool.UniqueID != class1029_0.String_0
						select cAMShapeTool).ToList();
					method_9(list_, camshapeTool_, MousePoint, class1029_0, bool_3: false);
				}
				break;
			}
			wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
			wPFCamCanvas.DoInvalidate();
			class1029_0 = null;
		}
		ShowCommandStatus(CurrentCommandStatusExtended);
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_AN_EDGE_FOR_LAST_CUT");
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	public override bool CanExecute()
	{
		return CurrentCanvas is WPFCamCanvas;
	}

	private void method_0()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
		if (@class == null)
		{
			return;
		}
		if (!method_5(@class.CAMShapeTool_0, wPFCamCanvas.ToolPath))
		{
			wPFCamCanvas.DoInvalidate();
			return;
		}
		if (method_6(@class))
		{
			wPFCamCanvas.DoInvalidate();
			return;
		}
		double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num);
		if (class2 == null || class2.Int32_0 < 0)
		{
			return;
		}
		if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
		{
			if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
			{
				return;
			}
			IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
			if (idrawObject_0 == null)
			{
				return;
			}
			IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId);
			if (drawObject == null || !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
			{
				return;
			}
			class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
			if (class2.Int32_0 < 0)
			{
				return;
			}
			@class.IDrawObject_0 = closeShapeTool;
			class2.CloseShapeTool_0 = closeShapeTool;
			@class.BevelCuttingType_0 = BevelCuttingType.Side;
		}
		CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
		bool flag;
		if (closeShapeTool_ == null || !(flag = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Side)))
		{
			return;
		}
		bool flag2 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Top);
		bool flag3 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Bottom);
		bool flag4 = false;
		bool flag5 = false;
		if (!flag2 && !flag3)
		{
			if (closeShapeTool_.IsOuterShape)
			{
				flag4 = LeadPoint.smethod_3(closeShapeTool_);
			}
			if (!flag4 && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_))
			{
				if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
				{
					return;
				}
				if (closeShapeTool_.TopBevelCloseShape != null)
				{
					flag2 = true;
				}
				if (closeShapeTool_.BottomBevelCloseShape != null)
				{
					flag3 = true;
				}
				flag5 = true;
			}
		}
		IDrawObject idrawObject_1 = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
		if (!LastCutEdgeHelper.IsDrawingObjectEligible(idrawObject_1, closeShapeTool_.IsOuterShape))
		{
			return;
		}
		bool flag6 = false;
		ToolPath toolPath = wPFCamCanvas.ToolPath;
		LeadPoint leadPoint = null;
		LeadPoint leadPoint2 = null;
		LeadPoint leadPoint3 = null;
		leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_, BevelCuttingType.Side);
		if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
		{
			flag6 = true;
		}
		if (!flag6 && !flag4)
		{
			leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.TopBevelCloseShape, BevelCuttingType.Top);
			leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.BottomBevelCloseShape, BevelCuttingType.Bottom);
		}
		if (leadPoint2 == null && leadPoint == null && leadPoint3 == null)
		{
			return;
		}
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		if (leadPoint != null)
		{
			int num2 = toolPath.IndexOf(leadPoint);
			if (num2 != -1)
			{
				dictionary.Add(num2, leadPoint);
			}
		}
		if (leadPoint2 != null)
		{
			int num3 = toolPath.IndexOf(leadPoint2);
			if (num3 != -1)
			{
				dictionary.Add(num3, leadPoint2);
			}
		}
		if (leadPoint3 != null)
		{
			int num4 = toolPath.IndexOf(leadPoint3);
			if (num4 != -1)
			{
				dictionary.Add(num4, leadPoint3);
			}
		}
		Dictionary<int, LeadPoint> dictionary2 = dictionary.OrderBy((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key).ToDictionary((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Value);
		int num5 = dictionary2.First().Key;
		if (num5 < 0)
		{
			return;
		}
		CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
		List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
		CloseShapeTool topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
		CloseShapeTool bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
		CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
		CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = true;
		if (flag6)
		{
			bool bool_ = false;
			if (!LastCutEdgeHelper.ApplyLastCut(leadPoint as LastCutCloseShapeLeadPoint, idrawObject_1, closeShapeTool3, flag, flag2, flag3, ref bool_))
			{
				return;
			}
			flag9 = !bool_;
		}
		else
		{
			if (flag && leadPoint != null)
			{
				LastCutEdgeHelper.ApplyLastCut(leadPoint, idrawObject_1, closeShapeTool3);
			}
			if (leadPoint2 != null && (flag2 || flag5))
			{
				flag7 = LastCutEdgeHelper.ApplyLastCut(leadPoint2, idrawObject_1, closeShapeTool3.TopBevelCloseShape);
			}
			if (leadPoint3 != null && (flag3 || flag5))
			{
				flag8 = LastCutEdgeHelper.ApplyLastCut(leadPoint3, idrawObject_1, closeShapeTool3.BottomBevelCloseShape);
			}
			if (!flag7 && !flag8 && !flag4 && !flag5)
			{
				return;
			}
		}
		NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, camshapeTool_0, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, wPFCamCanvas.ConfigurationSettings);
		List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
		newLeadPointInput.NestedShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
		LeadPoint leadPoint4 = null;
		LeadPoint leadPoint5 = null;
		LeadPoint leadPoint6 = null;
		LeadPoint leadPoint7 = null;
		if (flag9)
		{
			leadPoint7 = LeadHelper.smethod_40(newLeadPointInput, closeShapeTool3, class2.Boolean_0, flag, flag2, flag3);
			if (leadPoint7 == null)
			{
				method_4();
				return;
			}
			leadPoint7.OriginalDrawObject = closeShapeTool_;
			if (!LeadHelper.smethod_1(leadPoint7))
			{
				return;
			}
		}
		else
		{
			if (flag && LeadHelper.smethod_43(closeShapeTool3))
			{
				leadPoint4 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Side, class2.Boolean_0);
				if (leadPoint4 == null)
				{
					method_4();
					return;
				}
				leadPoint4.OriginalDrawObject = closeShapeTool_;
				if (!LeadHelper.smethod_1(leadPoint4))
				{
					return;
				}
			}
			if (flag2)
			{
				leadPoint5 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Top, class2.Boolean_0);
				if (leadPoint5 == null)
				{
					method_4();
					return;
				}
				if (!LeadHelper.smethod_1(leadPoint5))
				{
					return;
				}
			}
			if (flag3)
			{
				leadPoint6 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Bottom, class2.Boolean_0);
				if (leadPoint6 == null)
				{
					method_4();
					return;
				}
				if (!LeadHelper.smethod_1(leadPoint5))
				{
					return;
				}
			}
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		ShapeHelper.ConvertCurveToArc(closeShapeTool3.CloseShapeParam.DrawingObjects, bool_0: true);
		if (flag2)
		{
			ShapeHelper.ConvertCurveToArc(closeShapeTool3.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
		}
		if (flag3)
		{
			ShapeHelper.ConvertCurveToArc(closeShapeTool3.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
		}
		foreach (KeyValuePair<int, LeadPoint> item in dictionary2)
		{
			if (item.Value != null)
			{
				toolPath.Remove(item.Value);
			}
		}
		if (flag9)
		{
			if (num5 >= toolPath.Count)
			{
				toolPath.Add(leadPoint7);
			}
			else
			{
				toolPath.Insert(num5, leadPoint7);
			}
		}
		else
		{
			List<LeadPoint> list = new List<LeadPoint>();
			List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
			foreach (BevelCuttingType item2 in bevelCuttingSequence)
			{
				switch (item2)
				{
				case BevelCuttingType.Side:
					if (leadPoint4 != null)
					{
						list.Add(leadPoint4);
					}
					break;
				case BevelCuttingType.Top:
					if (leadPoint5 != null)
					{
						list.Add(leadPoint5);
					}
					break;
				case BevelCuttingType.Bottom:
					if (leadPoint6 != null)
					{
						list.Add(leadPoint6);
					}
					break;
				}
			}
			for (int num6 = 0; num6 < list.Count; num6++)
			{
				if (num5 >= toolPath.Count)
				{
					toolPath.Add(list[num6]);
				}
				else
				{
					toolPath.Insert(num5, list[num6]);
				}
				num5++;
			}
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closeShapeTool_.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
		camshapeTool_0.CloseShapesGeometry = null;
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
		wPFCamCanvas.DoInvalidate();
	}

	private void method_1()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
		if (@class == null)
		{
			return;
		}
		bool flag = false;
		if (!method_5(@class.CAMShapeTool_0, wPFCamCanvas.ToolPath))
		{
			wPFCamCanvas.DoInvalidate();
			return;
		}
		if (method_6(@class))
		{
			wPFCamCanvas.DoInvalidate();
			return;
		}
		double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num);
		if (class2 == null || class2.Int32_0 < 0)
		{
			return;
		}
		if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
		{
			if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
			{
				return;
			}
			IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
			if (idrawObject_0 == null)
			{
				return;
			}
			IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject3) => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
			if (drawObject == null || !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
			{
				return;
			}
			class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
			if (class2.Int32_0 < 0)
			{
				return;
			}
			@class.IDrawObject_0 = closeShapeTool;
			class2.CloseShapeTool_0 = closeShapeTool;
			@class.BevelCuttingType_0 = BevelCuttingType.Side;
		}
		CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
		if (closeShapeTool_ == null)
		{
			return;
		}
		if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool_))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			wPFCamCanvas.DoInvalidate();
		}
		else if (!BevelShapeHelper.HasAnyBevelCloseShape(closeShapeTool_))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			wPFCamCanvas.DoInvalidate();
		}
		else
		{
			bool flag2;
			if (!(flag2 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Side)))
			{
				return;
			}
			bool flag3 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Top);
			bool flag4 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Bottom);
			bool flag5 = false;
			bool flag6 = false;
			if (!flag3 && !flag4)
			{
				if (closeShapeTool_.IsOuterShape)
				{
					flag5 = LeadPoint.smethod_3(closeShapeTool_);
				}
				if (!flag5 && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_))
				{
					if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
					{
						return;
					}
					if (closeShapeTool_.TopBevelCloseShape != null)
					{
						flag3 = true;
					}
					if (closeShapeTool_.BottomBevelCloseShape != null)
					{
						flag4 = true;
					}
					flag6 = true;
				}
			}
			IDrawObject idrawObject_1 = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
			if (!LastCutEdgeHelper.IsDrawingObjectEligible(idrawObject_1, closeShapeTool_.IsOuterShape))
			{
				return;
			}
			ToolPath toolPath = wPFCamCanvas.ToolPath;
			LeadPoint leadPoint = null;
			LeadPoint leadPoint2 = null;
			LeadPoint leadPoint3 = null;
			leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_, BevelCuttingType.Side);
			if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
			{
				flag = true;
			}
			if (!flag)
			{
				leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.TopBevelCloseShape, BevelCuttingType.Top);
				leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.BottomBevelCloseShape, BevelCuttingType.Bottom);
			}
			if (leadPoint2 == null && leadPoint == null && leadPoint3 == null)
			{
				return;
			}
			Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
			if (leadPoint != null)
			{
				int num2 = toolPath.IndexOf(leadPoint);
				if (num2 != -1)
				{
					dictionary.Add(num2, leadPoint);
				}
			}
			if (leadPoint2 != null)
			{
				int num3 = toolPath.IndexOf(leadPoint2);
				if (num3 != -1)
				{
					dictionary.Add(num3, leadPoint2);
				}
			}
			if (leadPoint3 != null)
			{
				int num4 = toolPath.IndexOf(leadPoint3);
				if (num4 != -1)
				{
					dictionary.Add(num4, leadPoint3);
				}
			}
			Dictionary<int, LeadPoint> dictionary2 = dictionary.OrderBy((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key).ToDictionary((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Value);
			int num5 = dictionary2.First().Key;
			if (num5 < 0)
			{
				return;
			}
			if (flag5)
			{
				bool flag7 = false;
				for (int num6 = 0; num6 < closeShapeTool_.CloseShapeParam.DrawingObjects.Count; num6++)
				{
					IDrawObject drawObject2 = closeShapeTool_.CloseShapeParam.DrawingObjects[num6];
					if (drawObject2 != null && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
					{
						if (drawObject2.ShapeParam.Bevel == null)
						{
							flag7 = true;
							break;
						}
						if (!(drawObject2.ShapeParam.Bevel.SideHeight <= 0.0))
						{
							flag7 = true;
							break;
						}
					}
				}
				if (!flag7)
				{
					if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
					{
						return;
					}
					if (closeShapeTool_.TopBevelCloseShape != null)
					{
						flag3 = true;
					}
					if (closeShapeTool_.BottomBevelCloseShape != null)
					{
						flag4 = true;
					}
					flag5 = false;
					flag6 = true;
				}
			}
			CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
			List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
			CloseShapeTool topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
			CloseShapeTool bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
			CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
			CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
			bool flag8 = false;
			bool flag9 = false;
			bool flag10 = true;
			MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_ = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(leadPoint);
			if (flag)
			{
				bool bool_ = false;
				if (!LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint as LastCutCloseShapeLeadPoint, idrawObject_1, closeShapeTool3, flag2, flag3, flag4, ref bool_, ref multipleLastCutEdgeClickOrder_))
				{
					return;
				}
				flag10 = !bool_;
			}
			else
			{
				if (flag2 && leadPoint != null)
				{
					LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint, idrawObject_1, closeShapeTool3, ref multipleLastCutEdgeClickOrder_);
				}
				if (leadPoint2 != null && (flag3 || flag6))
				{
					flag8 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint2, idrawObject_1, closeShapeTool3.TopBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
				}
				if (leadPoint3 != null && (flag4 || flag6))
				{
					flag9 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint3, idrawObject_1, closeShapeTool3.BottomBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
				}
				if (!flag8 && !flag9 && !flag5 && !flag6)
				{
					return;
				}
			}
			NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, camshapeTool_0, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, wPFCamCanvas.ConfigurationSettings);
			List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
			newLeadPointInput.NestedShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
			LeadPoint leadPoint4 = null;
			LeadPoint leadPoint5 = null;
			LeadPoint leadPoint6 = null;
			LeadPoint leadPoint7 = null;
			if (flag10)
			{
				leadPoint7 = LeadHelper.smethod_41(newLeadPointInput, closeShapeTool3, multipleLastCutEdgeClickOrder_, class2.Boolean_0, flag2, flag3, flag4);
				if (leadPoint7 == null)
				{
					method_4();
					return;
				}
				leadPoint7.OriginalDrawObject = closeShapeTool_;
				if (!LeadHelper.smethod_1(leadPoint7))
				{
					return;
				}
			}
			else
			{
				if (flag2 && LeadHelper.smethod_43(closeShapeTool3))
				{
					leadPoint4 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Side, class2.Boolean_0);
					if (leadPoint4 == null)
					{
						method_4();
						return;
					}
					leadPoint4.OriginalDrawObject = closeShapeTool_;
					if (!LeadHelper.smethod_1(leadPoint4))
					{
						return;
					}
				}
				if (flag3)
				{
					leadPoint5 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Top, class2.Boolean_0);
					if (leadPoint5 == null)
					{
						method_4();
						return;
					}
					if (!LeadHelper.smethod_1(leadPoint5))
					{
						return;
					}
				}
				if (flag4)
				{
					leadPoint6 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Bottom, class2.Boolean_0);
					if (leadPoint6 == null)
					{
						method_4();
						return;
					}
					if (!LeadHelper.smethod_1(leadPoint5))
					{
						return;
					}
				}
			}
			wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			ShapeHelper.ConvertCurveToArc(closeShapeTool3.CloseShapeParam.DrawingObjects, bool_0: true);
			if (flag3)
			{
				ShapeHelper.ConvertCurveToArc(closeShapeTool3.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
			}
			if (flag4)
			{
				ShapeHelper.ConvertCurveToArc(closeShapeTool3.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
			}
			foreach (KeyValuePair<int, LeadPoint> item in dictionary2)
			{
				if (item.Value != null)
				{
					toolPath.Remove(item.Value);
				}
			}
			if (flag10)
			{
				if (num5 >= toolPath.Count)
				{
					toolPath.Add(leadPoint7);
				}
				else
				{
					toolPath.Insert(num5, leadPoint7);
				}
			}
			else
			{
				List<LeadPoint> list = new List<LeadPoint>();
				List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
				foreach (BevelCuttingType item2 in bevelCuttingSequence)
				{
					switch (item2)
					{
					case BevelCuttingType.Side:
						if (leadPoint4 != null)
						{
							list.Add(leadPoint4);
						}
						break;
					case BevelCuttingType.Top:
						if (leadPoint5 != null)
						{
							list.Add(leadPoint5);
						}
						break;
					case BevelCuttingType.Bottom:
						if (leadPoint6 != null)
						{
							list.Add(leadPoint6);
						}
						break;
					}
				}
				for (int num7 = 0; num7 < list.Count; num7++)
				{
					if (num5 >= toolPath.Count)
					{
						toolPath.Add(list[num7]);
					}
					else
					{
						toolPath.Insert(num5, list[num7]);
					}
					num5++;
				}
			}
			wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closeShapeTool_.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
			camshapeTool_0.CloseShapesGeometry = null;
			wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
			wPFCamCanvas.DoInvalidate();
		}
	}

	private bool method_2(LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0)
	{
		if (object.ReferenceEquals(leadPoint_0.CamShape, camshapeTool_0))
		{
			return string.Equals(leadPoint_0.OriginalDrawObject.FamilyId, closeShapeTool_0.FamilyId);
		}
		return false;
	}

	private bool method_3(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return false;
		}
		bool result = true;
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
		foreach (IDrawObject item in list)
		{
			if (!(result = MicroJointHelper.IsMicroJointUsedForBevel(item, closeShapeTool_0.IsOuterShape)))
			{
				break;
			}
		}
		return result;
	}

	private void method_4()
	{
		if (!CAxisHelper.GetCAxisStatus())
		{
			CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
		}
		else
		{
			DialogHelper.ShowMessage(ParentWindow, CustomResourceManager.GetUIMessage("LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION"), CustomResourceManager.GetUIMessage("Warning"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
		}
	}

	private bool method_5(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(camshapeTool_0);
		if (!LoopHelper.IsToolPathExist(list, toolPath_0))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("Warning"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return false;
		}
		return true;
	}

	private bool method_6(ShapeFinder.Class2133 class2133_0)
	{
		if (MicroJointHelper.HasMicroJoint(class2133_0.IDrawObject_0 as CloseShapeTool))
		{
			CloseShapeTool closeShapeTool_ = class2133_0.IDrawObject_0 as CloseShapeTool;
			if (!method_3(closeShapeTool_))
			{
				DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
				return true;
			}
		}
		else if (class2133_0.BevelCuttingType_0 != BevelCuttingType.Side && class2133_0.IDrawObject_1 is CloseShapeTool closeShapeTool_2 && MicroJointHelper.HasMicroJoint(closeShapeTool_2) && !method_3(closeShapeTool_2))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return true;
		}
		return false;
	}

	private bool method_7(WPFCamCanvas wpfcamCanvas_0)
	{
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_0, MousePoint);
		if (@class == null)
		{
			return false;
		}
		if (!method_5(@class.CAMShapeTool_0, wpfcamCanvas_0.ToolPath))
		{
			wpfcamCanvas_0.DoInvalidate();
			return false;
		}
		if (method_6(@class))
		{
			wpfcamCanvas_0.DoInvalidate();
			return false;
		}
		double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wpfcamCanvas_0, null, num);
		if (class2 == null)
		{
			return false;
		}
		if (class2.Int32_0 < 0)
		{
			return false;
		}
		if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
		{
			if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
			{
				return false;
			}
			IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
			if (idrawObject_0 == null)
			{
				return false;
			}
			IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId);
			if (drawObject == null)
			{
				return false;
			}
			if (!LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
			{
				return false;
			}
			class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
			if (class2.Int32_0 < 0)
			{
				return false;
			}
			@class.IDrawObject_0 = closeShapeTool;
			class2.CloseShapeTool_0 = closeShapeTool;
			@class.BevelCuttingType_0 = BevelCuttingType.Side;
		}
		CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
		if (closeShapeTool_ == null)
		{
			return false;
		}
		if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool_))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			wpfcamCanvas_0.DoInvalidate();
			return false;
		}
		if (!BevelShapeHelper.HasAnyBevelCloseShape(closeShapeTool_))
		{
			DialogHelper.ShowMessage(ParentWindow, CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			wpfcamCanvas_0.DoInvalidate();
			return false;
		}
		return true;
	}

	private bool method_8(WPFCamCanvas wpfcamCanvas_0, bool bool_3, UnitPoint unitPoint_1, out Class1029 class1029_0)
	{
		class1029_0 = null;
		bool flag = false;
		if (bool_3 && !method_7(wpfcamCanvas_0))
		{
			return false;
		}
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_0, unitPoint_1);
		if (@class == null)
		{
			return false;
		}
		double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, unitPoint_1, wpfcamCanvas_0, null, num);
		if (class2 == null)
		{
			return false;
		}
		if (class2.Int32_0 < 0)
		{
			return false;
		}
		if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
		{
			if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
			{
				return false;
			}
			IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
			if (idrawObject_0 == null)
			{
				return false;
			}
			IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject3) => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
			if (drawObject == null)
			{
				return false;
			}
			if (!LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
			{
				return false;
			}
			class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
			if (class2.Int32_0 < 0)
			{
				return false;
			}
			@class.IDrawObject_0 = closeShapeTool;
			class2.CloseShapeTool_0 = closeShapeTool;
			@class.BevelCuttingType_0 = BevelCuttingType.Side;
		}
		CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
		bool flag2;
		if (!(flag2 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Side)))
		{
			return false;
		}
		bool flag3 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Top);
		bool flag4 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Bottom);
		bool flag5 = false;
		bool flag6 = false;
		if (!flag3 && !flag4)
		{
			if (closeShapeTool_.IsOuterShape)
			{
				flag5 = LeadPoint.smethod_3(closeShapeTool_);
			}
			if (!flag5 && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_))
			{
				if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
				{
					return false;
				}
				if (closeShapeTool_.TopBevelCloseShape != null)
				{
					flag3 = true;
				}
				if (closeShapeTool_.BottomBevelCloseShape != null)
				{
					flag4 = true;
				}
				flag6 = true;
			}
		}
		IDrawObject idrawObject_1 = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
		if (!LastCutEdgeHelper.IsDrawingObjectEligible(idrawObject_1, closeShapeTool_.IsOuterShape))
		{
			return false;
		}
		int int32_ = class2.Int32_0;
		class1029_0 = new Class1029
		{
			String_0 = class2.CAMShapeTool_0.UniqueID,
			Int32_0 = int32_,
			CloseShapeTool_0 = closeShapeTool_
		};
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		LeadPoint leadPoint = null;
		LeadPoint leadPoint2 = null;
		LeadPoint leadPoint3 = null;
		leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_, BevelCuttingType.Side);
		if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
		{
			flag = true;
		}
		if (!flag)
		{
			leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.TopBevelCloseShape, BevelCuttingType.Top);
			leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.BottomBevelCloseShape, BevelCuttingType.Bottom);
		}
		if (leadPoint2 == null && leadPoint == null && leadPoint3 == null)
		{
			return false;
		}
		Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
		if (leadPoint != null)
		{
			int num2 = toolPath.IndexOf(leadPoint);
			if (num2 != -1)
			{
				dictionary.Add(num2, leadPoint);
			}
		}
		if (leadPoint2 != null)
		{
			int num3 = toolPath.IndexOf(leadPoint2);
			if (num3 != -1)
			{
				dictionary.Add(num3, leadPoint2);
			}
		}
		if (leadPoint3 != null)
		{
			int num4 = toolPath.IndexOf(leadPoint3);
			if (num4 != -1)
			{
				dictionary.Add(num4, leadPoint3);
			}
		}
		Dictionary<int, LeadPoint> dictionary2 = dictionary.OrderBy((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key).ToDictionary((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Value);
		int num5 = dictionary2.First().Key;
		if (num5 < 0)
		{
			return false;
		}
		if (flag5)
		{
			bool flag7 = false;
			for (int num6 = 0; num6 < closeShapeTool_.CloseShapeParam.DrawingObjects.Count; num6++)
			{
				IDrawObject drawObject2 = closeShapeTool_.CloseShapeParam.DrawingObjects[num6];
				if (drawObject2 != null && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
				{
					if (drawObject2.ShapeParam.Bevel == null)
					{
						flag7 = true;
						break;
					}
					if (!(drawObject2.ShapeParam.Bevel.SideHeight <= 0.0))
					{
						flag7 = true;
						break;
					}
				}
			}
			if (!flag7)
			{
				if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
				{
					return false;
				}
				if (closeShapeTool_.TopBevelCloseShape != null)
				{
					flag3 = true;
				}
				if (closeShapeTool_.BottomBevelCloseShape != null)
				{
					flag4 = true;
				}
				flag5 = false;
				flag6 = true;
			}
		}
		CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
		List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
		CloseShapeTool topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
		CloseShapeTool bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
		CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
		CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = true;
		MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_ = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(leadPoint);
		if (flag)
		{
			bool bool_4 = false;
			if (!LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint as LastCutCloseShapeLeadPoint, idrawObject_1, closeShapeTool3, flag2, flag3, flag4, ref bool_4, ref multipleLastCutEdgeClickOrder_))
			{
				return false;
			}
			flag10 = !bool_4;
		}
		else
		{
			if (flag2 && leadPoint != null)
			{
				LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint, idrawObject_1, closeShapeTool3, ref multipleLastCutEdgeClickOrder_);
			}
			if (leadPoint2 != null && (flag3 || flag6))
			{
				flag8 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint2, idrawObject_1, closeShapeTool3.TopBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
			}
			if (leadPoint3 != null && (flag4 || flag6))
			{
				flag9 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint3, idrawObject_1, closeShapeTool3.BottomBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
			}
			if (!flag8 && !flag9 && !flag5 && !flag6)
			{
				return false;
			}
		}
		NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, camshapeTool_0, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, wpfcamCanvas_0.ConfigurationSettings);
		List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
		newLeadPointInput.NestedShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
		LeadPoint leadPoint4 = null;
		LeadPoint leadPoint5 = null;
		LeadPoint leadPoint6 = null;
		LeadPoint leadPoint7 = null;
		if (flag10)
		{
			leadPoint7 = LeadHelper.smethod_41(newLeadPointInput, closeShapeTool3, multipleLastCutEdgeClickOrder_, class2.Boolean_0, flag2, flag3, flag4);
			if (leadPoint7 == null)
			{
				method_4();
				return false;
			}
			leadPoint7.OriginalDrawObject = closeShapeTool_;
			if (!LeadHelper.smethod_1(leadPoint7))
			{
				return false;
			}
		}
		else
		{
			if (flag2 && LeadHelper.smethod_43(closeShapeTool3))
			{
				leadPoint4 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Side, class2.Boolean_0);
				if (leadPoint4 == null)
				{
					method_4();
					return false;
				}
				leadPoint4.OriginalDrawObject = closeShapeTool_;
				if (!LeadHelper.smethod_1(leadPoint4))
				{
					return false;
				}
			}
			if (flag3)
			{
				leadPoint5 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Top, class2.Boolean_0);
				if (leadPoint5 == null)
				{
					method_4();
					return false;
				}
				if (!LeadHelper.smethod_1(leadPoint5))
				{
					return false;
				}
			}
			if (flag4)
			{
				leadPoint6 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Bottom, class2.Boolean_0);
				if (leadPoint6 == null)
				{
					method_4();
					return false;
				}
				if (!LeadHelper.smethod_1(leadPoint5))
				{
					return false;
				}
			}
		}
		ShapeHelper.ConvertCurveToArc(closeShapeTool3.CloseShapeParam.DrawingObjects, bool_0: true);
		if (flag3)
		{
			ShapeHelper.ConvertCurveToArc(closeShapeTool3.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
		}
		if (flag4)
		{
			ShapeHelper.ConvertCurveToArc(closeShapeTool3.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
		}
		foreach (KeyValuePair<int, LeadPoint> item in dictionary2)
		{
			if (item.Value != null)
			{
				toolPath.Remove(item.Value);
			}
		}
		if (flag10)
		{
			if (num5 >= toolPath.Count)
			{
				toolPath.Add(leadPoint7);
			}
			else
			{
				toolPath.Insert(num5, leadPoint7);
			}
		}
		else
		{
			List<LeadPoint> list = new List<LeadPoint>();
			List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
			foreach (BevelCuttingType item2 in bevelCuttingSequence)
			{
				switch (item2)
				{
				case BevelCuttingType.Side:
					if (leadPoint4 != null)
					{
						list.Add(leadPoint4);
					}
					break;
				case BevelCuttingType.Top:
					if (leadPoint5 != null)
					{
						list.Add(leadPoint5);
					}
					break;
				case BevelCuttingType.Bottom:
					if (leadPoint6 != null)
					{
						list.Add(leadPoint6);
					}
					break;
				}
			}
			for (int num7 = 0; num7 < list.Count; num7++)
			{
				if (num5 >= toolPath.Count)
				{
					toolPath.Add(list[num7]);
				}
				else
				{
					toolPath.Insert(num5, list[num7]);
				}
				num5++;
			}
		}
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closeShapeTool_.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
		camshapeTool_0.CloseShapesGeometry = null;
		return true;
	}

	private void method_9(List<CAMShapeTool> list_3, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1, Class1029 class1029_0, bool bool_3)
	{
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		for (int i = 0; i < list_3.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_3[i];
			try
			{
				if (BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3) && ReportHelper.CompareShapesForBevel(camshapeTool_0, cAMShapeTool))
				{
					CloseShapeTool closeShapeTool_ = class1029_0.CloseShapeTool_0;
					int int32_ = class1029_0.Int32_0;
					if (closeShapeTool_.IsOuterShape)
					{
						List<CloseShapeTool> list = new List<CloseShapeTool>();
						list.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
						List<CloseShapeTool> list_4 = list;
						method_11(wpfcamCanvas_, list_4, int32_);
					}
					else
					{
						method_10(wpfcamCanvas_, cAMShapeTool, closeShapeTool_, int32_);
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
	}

	public void ShowOptionsForSelection()
	{
		FrmBevelPartsSelectionDialog frmBevelPartsSelectionDialog = BevelShapeHelper.ShowSelectOperationDialog(this, null, CommonEnums.ApplyOperationMode.Cancel);
		if (!frmBevelPartsSelectionDialog.Applied)
		{
			ApplyOperationMode = CommonEnums.ApplyOperationMode.Cancel;
		}
		else
		{
			ApplyOperationMode = frmBevelPartsSelectionDialog.ApplyOperationMode;
		}
	}

	private void method_10(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, int int_0)
	{
		if (!closeShapeTool_0.IsOuterShape)
		{
			List<CloseShapeTool> list = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_0, BevelCuttingType.Side);
			List<CloseShapeTool> list2 = ShapeHelper.smethod_75(camshapeTool_0, list, BevelCuttingType.Side);
			if (!list2.IsNullOrEmpty())
			{
				method_11(wpfcamCanvas_0, list2, int_0);
			}
			ShapeHelper.smethod_79(list);
		}
	}

	private void method_11(WPFCamCanvas wpfcamCanvas_0, List<CloseShapeTool> list_3, int int_0)
	{
		for (int i = 0; i < list_3.Count; i++)
		{
			Class1029 class1029_ = null;
			CloseShapeTool closeShapeTool = list_3[i];
			IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects[int_0];
			UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
			method_8(wpfcamCanvas_0, bool_3: false, midPoint, out class1029_);
		}
	}

	[CompilerGenerated]
	private static int smethod_0(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_1(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static LeadPoint smethod_2(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static int smethod_3(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_4(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static LeadPoint smethod_5(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
	}

	[CompilerGenerated]
	private static int smethod_7(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static int smethod_8(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key;
	}

	[CompilerGenerated]
	private static LeadPoint smethod_9(KeyValuePair<int, LeadPoint> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}
}
