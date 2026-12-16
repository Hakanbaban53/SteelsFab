using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class BevelCommand : BaseCommand
{
	private class Class756
	{
		private double double_0;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private double double_2;

		[CompilerGenerated]
		private double double_3;

		[CompilerGenerated]
		private double double_4;

		[CompilerGenerated]
		private double double_5;

		[CompilerGenerated]
		private BevelMode bevelMode_0;

		[LocCategory("Top Bevel")]
		[LocalizedDisplayName("Top_Bevel_Angle")]
		public double Double_0
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		[LocCategory("Top Bevel")]
		[LocalizedDisplayName("Top_Bevel_Height")]
		public double Double_1
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		[LocalizedDisplayName("Bottom_Bevel_Angle")]
		[LocCategory("Bottom Bevel")]
		public double Double_2
		{
			[CompilerGenerated]
			get
			{
				return double_3;
			}
			[CompilerGenerated]
			set
			{
				double_3 = value;
			}
		}

		[LocCategory("Bottom Bevel")]
		[LocalizedDisplayName("Bottom_Bevel_Height")]
		public double Double_3
		{
			[CompilerGenerated]
			get
			{
				return double_4;
			}
			[CompilerGenerated]
			set
			{
				double_4 = value;
			}
		}

		[LocCategory("Side Bevel")]
		[LocalizedDisplayName("Side_Height")]
		public double Double_4
		{
			[CompilerGenerated]
			get
			{
				return double_5;
			}
			[CompilerGenerated]
			set
			{
				double_5 = value;
			}
		}

		[LocalizedDisplayName("Bevel_Mode")]
		[TypeConverter(typeof(Class775))]
		public BevelMode BevelMode_0
		{
			[CompilerGenerated]
			get
			{
				return bevelMode_0;
			}
			[CompilerGenerated]
			set
			{
				bevelMode_0 = value;
			}
		}

		public Class756(double double_6)
		{
			double_0 = double_6;
		}
	}

	[CompilerGenerated]
	private static class Class757
	{
		public static CallSite<Action<CallSite, Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>, CloseShapeTool, object>> callSite_0;

		public static CallSite<Action<CallSite, Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>, CloseShapeTool, object>> callSite_1;
	}

	[CompilerGenerated]
	private sealed class Class758
	{
		public WPFCamCanvas camCanvas;

		public List<string> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID == camCanvas.CurrentBevelCamShapeId;
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Add(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class759
	{
		public Class758 class758_0;

		public IDrawObject idrawObject_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.CloseShapeParam.DrawingObjects.Contains(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class760
	{
		private sealed class Class761
		{
			public Class760 class760_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0);
			}
		}

		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Any((IDrawObject idrawObject_1) => ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class762
	{
		public Dictionary<string, int> dictionary_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return dictionary_0.ContainsKey(camshapeTool_0.UniqueID);
		}
	}

	[CompilerGenerated]
	private sealed class Class763
	{
		public Class762 class762_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class764
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class765
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class766
	{
		public Class765 class765_0;

		public List<string> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return list_0.Contains(camshapeTool_0.UniqueID);
		}
	}

	[CompilerGenerated]
	private sealed class Class767
	{
		public Class765 class765_0;

		public List<string> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return list_0.Contains(camshapeTool_0.UniqueID);
		}
	}

	[CompilerGenerated]
	private sealed class Class768
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class769
	{
		public Class768 class768_0;

		public List<string> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return list_0.Contains(camshapeTool_0.UniqueID);
		}
	}

	[CompilerGenerated]
	private sealed class Class770
	{
		public Class768 class768_0;

		public List<string> list_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return list_0.Contains(camshapeTool_0.UniqueID);
		}
	}

	[CompilerGenerated]
	private sealed class Class771
	{
		public List<string> list_0;

		public bool method_0(string string_0)
		{
			return !list_0.Contains(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class772
	{
		public KeyValuePair<int, string> keyValuePair_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			string id = idrawObject_0.Id;
			KeyValuePair<int, string> keyValuePair = keyValuePair_0;
			return id == keyValuePair.Value;
		}
	}

	[CompilerGenerated]
	private sealed class Class773
	{
		public List<string> list_0;

		public bool method_0(string string_0)
		{
			return !list_0.Contains(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class774
	{
		public Class773 class773_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(CloseShapeTool closeShapeTool_1)
		{
			return closeShapeTool_1.FamilyId == closeShapeTool_0.FamilyId;
		}
	}

	private int int_0;

	private int int_1;

	private double double_0;

	private double double_1;

	private double double_2;

	private double double_3;

	private double double_4;

	private string string_0 = string.Empty;

	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	[CompilerGenerated]
	private Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> dictionary_0;

	[CompilerGenerated]
	private Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> dictionary_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<IPartInfo, int>, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<LeadPoint, Class2613<string>> func_6;

	[CompilerGenerated]
	private static Func<KeyValuePair<int, IDrawObject>, string> func_7;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, UnitPoint>, string> func_8;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, UnitPoint>, string> func_9;

	private bool mIsCanceled
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public bool IsCanceled => mIsCanceled;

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

	public Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>> CloseShapeBevelShapeIndexMapping
	{
		[CompilerGenerated]
		get
		{
			return dictionary_0;
		}
		[CompilerGenerated]
		set
		{
			dictionary_0 = value;
		}
	}

	public Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> InnerCloseShapeBevelShapeIndexMapping
	{
		[CompilerGenerated]
		get
		{
			return dictionary_1;
		}
		[CompilerGenerated]
		set
		{
			dictionary_1 = value;
		}
	}

	public BevelCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public override void Execute()
	{
		mIsCanceled = true;
		if (!CanExecute())
		{
			return;
		}
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		bool isBevelEdgeSelectionModeOn;
		if (!(isBevelEdgeSelectionModeOn = camCanvas.IsBevelEdgeSelectionModeOn) && camCanvas.DataModel.SelectedCount > 1)
		{
			method_2(camCanvas, isBevelEdgeSelectionModeOn);
			return;
		}
		CAMShapeTool cAMShapeTool = null;
		List<string> list_0 = new List<string>();
		BevelCuttingSequence bevelCuttingSequence_ = null;
		CloseShapeCuttingSequence closeShapeCuttingSequence = null;
		if (isBevelEdgeSelectionModeOn)
		{
			cAMShapeTool = (from camshapeTool_0 in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
				where camshapeTool_0.UniqueID == camCanvas.CurrentBevelCamShapeId
				select camshapeTool_0).FirstOrDefault();
			camCanvas.DataModel.SelectedObjects.ToList().ForEach((IDrawObject drawObject2) =>
			{
				list_0.Add(drawObject2.Id);
			});
			int_1 = 0;
			IDrawObject idrawObject_0 = camCanvas.DataModel.SelectedObjects.Last();
			CloseShapeTool closeShapeTool = null;
			closeShapeTool = ((!cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Contains(idrawObject_0)) ? cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault((CloseShapeTool closeShapeTool2) => closeShapeTool2.CloseShapeParam.DrawingObjects.Contains(idrawObject_0)) : cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
			if (closeShapeTool != null)
			{
				closeShapeCuttingSequence = closeShapeTool.CloseShapeCuttingSequence;
			}
		}
		else
		{
			cAMShapeTool = camCanvas.DataModel.SelectedObjects.First() as CAMShapeTool;
			int_1 = 2;
			if (cAMShapeTool != null)
			{
				closeShapeCuttingSequence = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeCuttingSequence;
			}
		}
		if (cAMShapeTool == null)
		{
			method_2(camCanvas, isBevelEdgeSelectionModeOn);
			return;
		}
		if (!CloseShapeCuttingSequence.IsNullOrEmpty(closeShapeCuttingSequence) && closeShapeCuttingSequence.BevelCuttingSequence.Count() == 3)
		{
			List<BevelCuttingType> list = closeShapeCuttingSequence.BevelCuttingSequence.ToList();
			bevelCuttingSequence_ = new BevelCuttingSequence(new KeyValuePair<BevelCuttingType, string>(list[0], list[0].ToString()), new KeyValuePair<BevelCuttingType, string>(list[1], list[1].ToString()), new KeyValuePair<BevelCuttingType, string>(list[2], list[2].ToString()));
		}
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(cAMShapeTool);
		Dictionary<IPartInfo, int> partInfosFromCamShapes = PartPanelHelper.GetPartInfosFromCamShapes(list2, camCanvas);
		if (partInfosFromCamShapes != null && partInfosFromCamShapes.Count > 0 && partInfosFromCamShapes.Any((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key is ConnectedPartInfo))
		{
			DialogHelper.ShowMessage(CurrentCanvas.GetOwnerWindow(), CommonFunction.GetUIMessage("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			method_2(camCanvas, isBevelEdgeSelectionModeOn);
			return;
		}
		string text = new MaterialThickness().FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
		double_2 = text.ConvertToDoubleSafe();
		BevelOffsetInput bevelOffsetInput = new BevelOffsetInput();
		bevelOffsetInput.TopAngle = double_0;
		bevelOffsetInput.TopHeight = double_1;
		bevelOffsetInput.SideHeight = double_2;
		bevelOffsetInput.BottomAngle = double_3;
		bevelOffsetInput.BottomHeight = double_4;
		bevelOffsetInput.Type = int_0;
		bevelOffsetInput.Mode = int_1;
		BevelOffsetInput bevelOffsetInput_ = bevelOffsetInput;
		IDrawObject drawObject = null;
		if (!isBevelEdgeSelectionModeOn)
		{
			drawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null).FirstOrDefault();
		}
		else if (IsSameBevelParameters(camCanvas.DataModel.SelectedObjects.ToList()))
		{
			drawObject = camCanvas.DataModel.SelectedObjects.FirstOrDefault();
		}
		if (drawObject != null && drawObject.ShapeParam.Bevel != null)
		{
			BevelOffsetInput bevelOffsetInput2 = new BevelOffsetInput();
			bevelOffsetInput2.TopAngle = drawObject.ShapeParam.Bevel.TopAngle;
			bevelOffsetInput2.TopHeight = drawObject.ShapeParam.Bevel.TopHeight;
			bevelOffsetInput2.SideHeight = drawObject.ShapeParam.Bevel.SideHeight;
			bevelOffsetInput2.BottomAngle = drawObject.ShapeParam.Bevel.BottomAngle;
			bevelOffsetInput2.BottomHeight = drawObject.ShapeParam.Bevel.BottomHeight;
			bevelOffsetInput2.Type = int_0;
			bevelOffsetInput2.Mode = int_1;
			bevelOffsetInput_ = bevelOffsetInput2;
		}
		if (BevelOffset.CurrentCanvas == null)
		{
			BevelOffset.CurrentCanvas = CurrentCanvas;
		}
		BevelOffset.FetchMaterialThicknessDetails();
		FrmBevelInputDialogWithPriview frmBevelInputDialogWithPriview = new FrmBevelInputDialogWithPriview(CurrentCanvas, bevelOffsetInput_, cAMShapeTool, text.ConvertToDoubleSafe(), list_0, bevelCuttingSequence_);
		DialogHelper.ShowAvaloniaDialog(null, frmBevelInputDialogWithPriview);
		if (frmBevelInputDialogWithPriview.IsCancel && !frmBevelInputDialogWithPriview.IsInputTaken)
		{
			method_2(camCanvas, isBevelEdgeSelectionModeOn);
			return;
		}
		BevelVGroove bevelVGroove = new BevelVGroove();
		bevelVGroove.TopAngle = frmBevelInputDialogWithPriview.BevelOffsetInput.TopAngle % 360.0;
		bevelVGroove.TopHeight = frmBevelInputDialogWithPriview.BevelOffsetInput.TopHeight;
		bevelVGroove.SideHeight = frmBevelInputDialogWithPriview.BevelOffsetInput.SideHeight;
		bevelVGroove.BottomAngle = frmBevelInputDialogWithPriview.BevelOffsetInput.BottomAngle % 360.0;
		bevelVGroove.BottomHeight = frmBevelInputDialogWithPriview.BevelOffsetInput.BottomHeight;
		bevelVGroove.AppliedOn = frmBevelInputDialogWithPriview.BevelOffsetInput.Mode;
		BevelVGroove ibevel_ = bevelVGroove;
		cAMShapeTool.NeedToPreviewBevel = true;
		int_0 = frmBevelInputDialogWithPriview.BevelOffsetInput.Type;
		int_1 = frmBevelInputDialogWithPriview.BevelOffsetInput.Mode;
		double_0 = frmBevelInputDialogWithPriview.BevelOffsetInput.TopAngle % 360.0;
		double_1 = frmBevelInputDialogWithPriview.BevelOffsetInput.TopHeight;
		double_2 = frmBevelInputDialogWithPriview.BevelOffsetInput.SideHeight;
		double_3 = frmBevelInputDialogWithPriview.BevelOffsetInput.BottomAngle % 360.0;
		double_4 = frmBevelInputDialogWithPriview.BevelOffsetInput.BottomHeight;
		ApplyOperationMode = frmBevelInputDialogWithPriview.ApplyOperationMode;
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		switch (int_1)
		{
		case 0:
		{
			CloseShapeBevelShapeIndexMapping = new Dictionary<CloseShapeTool, Dictionary<int, IDrawObject>>();
			InnerCloseShapeBevelShapeIndexMapping = new Dictionary<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>>();
			Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.smethod_15(cAMShapeTool, list_0);
			foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
			{
				CloseShapeTool key = item.Key;
				List<IDrawObject> list_1 = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
				CloseShapeTool closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
				CloseShapeTool closeShapeTool_2 = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
				foreach (IDrawObject item2 in item.Value)
				{
					method_6(item2, ibevel_);
				}
				List<string> list_2 = item.Value.Select((IDrawObject drawObject2) => drawObject2.Id).ToList();
				dynamic val;
				if (key.IsOuterShape)
				{
					val = new Dictionary<int, IDrawObject>();
					val = method_0(key, list_2);
				}
				else
				{
					val = new Dictionary<IDrawObject, UnitPoint>();
					val = method_1(key, list_2);
				}
				if (key.IsOuterShape)
				{
					if (!CloseShapeBevelShapeIndexMapping.ContainsKey(key))
					{
						CloseShapeBevelShapeIndexMapping.Add(key, val);
					}
				}
				else if (!InnerCloseShapeBevelShapeIndexMapping.ContainsKey(key))
				{
					InnerCloseShapeBevelShapeIndexMapping.Add(key, val);
				}
				method_7(ibevel_, item.Value, key.CloseShapeParam.DrawingObjects);
				if (bool_3)
				{
					CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(cAMShapeTool.UniqueID, key.Id, closeShapeTool_, closeShapeTool_2, list_1));
				}
				if (int_0 == 0 || int_0 == 2)
				{
					BevelCuttingType bevelCuttingType = BevelCuttingType.Top;
					if (int_0 == 2)
					{
						bevelCuttingType = BevelCuttingType.Bottom;
					}
					BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, bevelCuttingType, bool_1: true);
					switch (bevelCuttingType)
					{
					case BevelCuttingType.Top:
						if (item.Key.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetBottomBevel))
						{
							BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Bottom, bool_1: true);
						}
						break;
					case BevelCuttingType.Bottom:
						if (item.Key.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject2) => drawObject2.ShapeParam.Bevel != null && drawObject2.ShapeParam.Bevel.OffsetTopBevel))
						{
							BevelShapeHelper.UpdateOffsetBevelProperty(item.Key, BevelCuttingType.Top, bool_1: true);
						}
						break;
					}
				}
				CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
			}
			break;
		}
		case 2:
			method_4(cAMShapeTool, ibevel_);
			CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
			break;
		}
		if (BevelOffset.CurrentCanvas == null)
		{
			BevelOffset.CurrentCanvas = CurrentCanvas;
		}
		if (camCanvas.IsBevelEdgeSelectionModeOn)
		{
			method_13(cAMShapeTool, list_0, ibevel_);
		}
		else
		{
			method_11(cAMShapeTool, ibevel_, bool_5: true);
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		method_2(camCanvas, isBevelEdgeSelectionModeOn);
		mIsCanceled = false;
		CurrentCanvas.DoInvalidate();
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
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			method_2(wPFCamCanvas, wPFCamCanvas.IsBevelEdgeSelectionModeOn);
			return false;
		}
		return true;
	}

	private Dictionary<int, IDrawObject> method_0(CloseShapeTool closeShapeTool_0, List<string> list_0)
	{
		Dictionary<int, IDrawObject> dictionary = new Dictionary<int, IDrawObject>();
		for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
			if (list_0.Contains(drawObject.Id))
			{
				dictionary.Add(i, drawObject);
			}
		}
		return dictionary;
	}

	private Dictionary<IDrawObject, UnitPoint> method_1(CloseShapeTool closeShapeTool_0, List<string> list_0)
	{
		Dictionary<IDrawObject, UnitPoint> dictionary = new Dictionary<IDrawObject, UnitPoint>();
		for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
			if (list_0.Contains(drawObject.Id))
			{
				UnitPoint midPoint = ShapeHelper.GetMidPoint(drawObject);
				dictionary.Add(drawObject, midPoint);
			}
		}
		return dictionary;
	}

	private void method_2(WPFCamCanvas wpfcamCanvas_0, bool bool_5)
	{
		wpfcamCanvas_0.SetCommand(new SelectCommand());
		wpfcamCanvas_0.IsBevelEdgeSelectionModeOn = bool_5;
	}

	private void SetBevelParameter(IDrawObject drawingObject, IBevel newBevel)
	{
		if (!BevelShapeHelper.bool_0 && drawingObject.ShapeParam.IsGeneratedObject())
		{
			return;
		}
		if (drawingObject.ShapeParam.Bevel != null && drawingObject.ShapeParam.HasBevel())
		{
			IBevel bevel = BevelShapeHelper.CloneBevelParameters(drawingObject.ShapeParam.Bevel);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (bevel.AppliedOn != newBevel.AppliedOn)
			{
				bool_3 = true;
				drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
			}
			if (bevel.TopAngle != newBevel.TopAngle || bevel.TopHeight != newBevel.TopHeight)
			{
				flag = true;
				bool_3 = true;
				drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
				drawingObject.ShapeParam.Bevel.TopAngle = newBevel.TopAngle;
				drawingObject.ShapeParam.Bevel.TopHeight = newBevel.TopHeight;
				drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
			}
			if (bevel.SideHeight != newBevel.SideHeight)
			{
				flag2 = true;
				bool_3 = true;
				drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
				drawingObject.ShapeParam.Bevel.SideHeight = newBevel.SideHeight;
			}
			if (bevel.BottomAngle != newBevel.BottomAngle || bevel.BottomHeight != newBevel.BottomHeight)
			{
				flag3 = true;
				bool_3 = true;
				drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
				drawingObject.ShapeParam.Bevel.BottomAngle = newBevel.BottomAngle;
				drawingObject.ShapeParam.Bevel.BottomHeight = newBevel.BottomHeight;
				drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
			}
			if (!flag3 && (flag || flag2))
			{
				flag3 = true;
				bool_3 = true;
				drawingObject.ShapeParam.Bevel.AppliedOn = newBevel.AppliedOn;
				drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
			}
		}
		else
		{
			drawingObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(newBevel);
			drawingObject.ShapeParam.Bevel.OffsetTopBevel = true;
			if (newBevel.TopAngle == 0.0 || newBevel.TopHeight == 0.0)
			{
				drawingObject.ShapeParam.Bevel.OffsetTopBevel = false;
			}
			drawingObject.ShapeParam.Bevel.OffsetBottomBevel = true;
			if (newBevel.BottomAngle == 0.0 || newBevel.BottomHeight == 0.0)
			{
				drawingObject.ShapeParam.Bevel.OffsetBottomBevel = false;
			}
			bool_3 = true;
		}
	}

	private void method_3(CAMShapeTool camshapeTool_0, IBevel ibevel_0)
	{
		Configuration.GetConfiguration();
		CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
		CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
		foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
		{
			SetBevelParameter(drawingObject, ibevel_0);
		}
		if (bool_3)
		{
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
		}
		bool_3 = false;
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, bool_0: true);
			drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
			topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
			bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
			foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
			{
				SetBevelParameter(drawingObject2, ibevel_0);
			}
			if (bool_3)
			{
				CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closedShapeInnerObject.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
			}
			bool_3 = false;
		}
	}

	private void method_4(CAMShapeTool camshapeTool_0, IBevel ibevel_0)
	{
		Configuration.GetConfiguration();
		CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
		List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
		CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
		CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
		if (BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
		{
			bool_3 = true;
		}
		if (bool_3)
		{
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
		}
		bool_3 = false;
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject, bool_0: true);
			drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
			topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
			bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
			if (BevelShapeHelper.HasAnyBevelCloseShape(closedShapeInnerObject))
			{
				bool_3 = true;
			}
			if (bool_3)
			{
				CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closedShapeInnerObject.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
			}
			bool_3 = false;
		}
		DeleteBevelCommand deleteBevelCommand = new DeleteBevelCommand();
		deleteBevelCommand.CurrentCanvas = CurrentCanvas;
		DeleteBevelCommand deleteBevelCommand2 = deleteBevelCommand;
		deleteBevelCommand2.DeleteBothBevelForBevelCommand(camshapeTool_0);
		foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
		{
			SetBevelParameter(drawingObject, ibevel_0);
		}
		foreach (CloseShapeTool closedShapeInnerObject2 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeInnerObject2, bool_0: true);
			drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
			topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
			bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
			foreach (IDrawObject drawingObject2 in closedShapeInnerObject2.CloseShapeParam.DrawingObjects)
			{
				SetBevelParameter(drawingObject2, ibevel_0);
			}
			bool_3 = false;
		}
	}

	private void method_5(CloseShapeTool closeShapeTool_0, IBevel ibevel_0)
	{
		Configuration.GetConfiguration();
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			SetBevelParameter(drawingObject, ibevel_0);
		}
	}

	private void method_6(IDrawObject idrawObject_0, IBevel ibevel_0)
	{
		SetBevelParameter(idrawObject_0, ibevel_0);
	}

	private void method_7(IBevel ibevel_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		if (list_1.IsNullOrEmpty())
		{
			return;
		}
		IEnumerable<IDrawObject> enumerable = list_1.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGeneratedObject());
		if (enumerable.IsNullOrEmpty())
		{
			return;
		}
		enumerable = enumerable.Where((IDrawObject idrawObject_0) => list_0.Any((IDrawObject idrawObject_1) => ShapeHelper.IsObjectsConnected(idrawObject_1, idrawObject_0)));
		if (ibevel_0.TopHeight > 0.0)
		{
			method_8(BevelCuttingType.Top, ibevel_0, enumerable, list_1);
		}
		if (ibevel_0.BottomHeight > 0.0)
		{
			method_8(BevelCuttingType.Bottom, ibevel_0, enumerable, list_1);
		}
	}

	private void method_8(BevelCuttingType bevelCuttingType_0, IBevel ibevel_0, IEnumerable<IDrawObject> ienumerable_0, IEnumerable<IDrawObject> ienumerable_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		switch (bevelCuttingType_0)
		{
		case BevelCuttingType.Top:
			list = BevelShapeHelper.smethod_17(BevelCuttingType.Top, ibevel_0.TopAngle, ibevel_0.TopHeight, ienumerable_1);
			break;
		case BevelCuttingType.Bottom:
			list = BevelShapeHelper.smethod_17(BevelCuttingType.Bottom, ibevel_0.BottomAngle, ibevel_0.BottomHeight, ienumerable_1);
			break;
		}
		if (list.IsNullOrEmpty())
		{
			return;
		}
		Dictionary<IDrawObject, int> dictionary = new Dictionary<IDrawObject, int>();
		foreach (IDrawObject item in list)
		{
			if (item.ShapeParam.IsGeneratedObject())
			{
				continue;
			}
			foreach (IDrawObject item2 in ienumerable_0)
			{
				if (ShapeHelper.IsObjectsConnected(item, item2))
				{
					int value = 0;
					if (dictionary.TryGetValue(item2, out value))
					{
						dictionary[item2] = value + 1;
					}
					else
					{
						dictionary.Add(item2, 1);
					}
				}
			}
		}
		if (dictionary.IsNullOrEmpty())
		{
			return;
		}
		foreach (KeyValuePair<IDrawObject, int> item3 in dictionary)
		{
			if (item3.Value >= 2)
			{
				SetBevelParameter(item3.Key, ibevel_0);
			}
		}
	}

	private bool IsSameBevelParameters(List<IDrawObject> drawingObjects)
	{
		if (drawingObjects != null && drawingObjects.Count != 0)
		{
			int num = 0;
			while (true)
			{
				if (num < drawingObjects.Count)
				{
					IBevel bevel = drawingObjects[num].ShapeParam.Bevel;
					if (bevel != null)
					{
						int index = (num + 1) % drawingObjects.Count;
						IBevel bevel2 = drawingObjects[index].ShapeParam.Bevel;
						if (bevel2 != null)
						{
							if (bevel.AppliedOn == bevel2.AppliedOn)
							{
								if (bevel.BottomAngle == bevel2.BottomAngle)
								{
									if (bevel.BottomHeight == bevel2.BottomHeight)
									{
										if (bevel.SideHeight == bevel2.SideHeight)
										{
											if (bevel.TopAngle == bevel2.TopAngle)
											{
												if (bevel.TopHeight != bevel2.TopHeight)
												{
													break;
												}
												num++;
												continue;
											}
											return false;
										}
										return false;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private void method_9(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();
		using (List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<LeadPoint, bool> func = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
				List<LeadPoint> list = toolPath.Where(func).ToList();
				if (!list.IsNullOrEmpty())
				{
					int num = toolPath.IndexOf(list.First());
					if (num >= 0)
					{
						dictionary_0.Add(camshapeTool_0.UniqueID, num);
					}
				}
			}
		}
		if (dictionary_0.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool cAMShapeTool) => dictionary_0.ContainsKey(cAMShapeTool.UniqueID)).ToList();
		List<LeadPoint> list3 = LeadHelper.smethod_45(wpfcamCanvas_0, list2);
		if (list3.IsNullOrEmpty())
		{
			return;
		}
		IEnumerable<IGrouping<Class2613<string>, LeadPoint>> enumerable = from leadPoint_0 in list3
			group leadPoint_0 by new Class2613<string>(leadPoint_0.CamShape.UniqueID);
		foreach (CAMShapeTool item in list2)
		{
			toolPath.DeleteAllLeadsOfCamShape(item);
		}
		foreach (IGrouping<Class2613<string>, LeadPoint> item2 in enumerable)
		{
			int num2 = dictionary_0[item2.Key.UniqueID];
			List<LeadPoint> list4 = item2.ToList();
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				if (num2 >= toolPath.Count)
				{
					toolPath.Add(list4[num3]);
				}
				else
				{
					toolPath.Insert(num2, list4[num3]);
				}
				num2++;
			}
		}
		toolPath.UpdateToolPathDrawing();
	}

	private void method_10(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return;
		}
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		int num = toolPath.IndexOf(list.First());
		if (num < 0)
		{
			return;
		}
		List<LeadPoint> list2 = LeadHelper.smethod_44(wpfcamCanvas_0, camshapeTool_0);
		if (list2.IsNullOrEmpty())
		{
			return;
		}
		toolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			if (num >= toolPath.Count)
			{
				toolPath.Add(list2[num2]);
			}
			else
			{
				toolPath.Insert(num, list2[num2]);
			}
			num++;
		}
		toolPath.UpdateToolPathDrawing();
	}

	private void method_11(CAMShapeTool camshapeTool_0, IBevel ibevel_0, bool bool_5)
	{
		switch (ApplyOperationMode)
		{
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
			method_23(camshapeTool_0, CurrentCanvas as WPFCamCanvas);
			break;
		case CommonEnums.ApplyOperationMode.SamePositionParts:
		{
			method_23(camshapeTool_0, CurrentCanvas as WPFCamCanvas);
			List<CAMShapeTool> list2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
				where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
				select cAMShapeTool).ToList();
			List<string> list_2 = method_12(list2, camshapeTool_0, ibevel_0, bool_5: true);
			if (!list_2.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_3 = list2.Where((CAMShapeTool cAMShapeTool) => list_2.Contains(cAMShapeTool.UniqueID)).ToList();
				method_9(CurrentCanvas as WPFCamCanvas, list_3);
			}
			break;
		}
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
		{
			method_23(camshapeTool_0, CurrentCanvas as WPFCamCanvas);
			List<CAMShapeTool> list = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
				where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
				select cAMShapeTool).ToList();
			List<string> list_0 = method_12(list, camshapeTool_0, ibevel_0, bool_5: false);
			if (!list_0.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_1 = list.Where((CAMShapeTool cAMShapeTool) => list_0.Contains(cAMShapeTool.UniqueID)).ToList();
				method_9(CurrentCanvas as WPFCamCanvas, list_1);
			}
			break;
		}
		}
	}

	private List<string> method_12(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, IBevel ibevel_0, bool bool_5)
	{
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		List<string> list = new List<string>();
		for (int i = 0; i < list_0.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_0[i];
			try
			{
				if (BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_5))
				{
					method_3(cAMShapeTool, ibevel_0);
					CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(cAMShapeTool, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
					method_23(cAMShapeTool, wpfcamCanvas_);
					if (!list.Contains(cAMShapeTool.UniqueID))
					{
						list.Add(cAMShapeTool.UniqueID);
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		return list;
	}

	private void method_13(CAMShapeTool camshapeTool_0, List<string> list_0, IBevel ibevel_0)
	{
		switch (ApplyOperationMode)
		{
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
		{
			method_23(camshapeTool_0, CurrentCanvas as WPFCamCanvas);
			List<CAMShapeTool> list3 = new List<CAMShapeTool>();
			list3.Add(camshapeTool_0);
			List<CAMShapeTool> list_5 = list3;
			method_9(CurrentCanvas as WPFCamCanvas, list_5);
			break;
		}
		case CommonEnums.ApplyOperationMode.SamePositionParts:
		{
			if (!method_14(camshapeTool_0, ibevel_0, bool_5: true))
			{
				break;
			}
			List<CAMShapeTool> list2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
				where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
				select cAMShapeTool).ToList();
			List<string> list_3 = method_19(list2, camshapeTool_0, ibevel_0, bool_5: true);
			if (!list_3.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_4 = list2.Where((CAMShapeTool cAMShapeTool) => list_3.Contains(cAMShapeTool.UniqueID)).ToList();
				method_9(CurrentCanvas as WPFCamCanvas, list_4);
			}
			break;
		}
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
		{
			if (!method_14(camshapeTool_0, ibevel_0, bool_5: false))
			{
				break;
			}
			List<CAMShapeTool> list = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
				where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
				select cAMShapeTool).ToList();
			List<string> list_1 = method_19(list, camshapeTool_0, ibevel_0, bool_5: false);
			if (!list_1.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_2 = list.Where((CAMShapeTool cAMShapeTool) => list_1.Contains(cAMShapeTool.UniqueID)).ToList();
				method_9(CurrentCanvas as WPFCamCanvas, list_2);
			}
			break;
		}
		case CommonEnums.ApplyOperationMode.Cancel:
			break;
		}
	}

	private bool method_14(CAMShapeTool camshapeTool_0, IBevel ibevel_0, bool bool_5)
	{
		List<string> list_0 = new List<string>();
		CloseShapeTool closeShapeTool = null;
		foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
		{
			closeShapeTool = item.Key;
			Dictionary<int, IDrawObject> value = item.Value;
			List<string> collection = value.Select((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value.Id).ToList();
			list_0.AddRange(collection);
		}
		foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in InnerCloseShapeBevelShapeIndexMapping)
		{
			closeShapeTool = item2.Key;
			Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
			value2.Select((KeyValuePair<IDrawObject, UnitPoint> keyValuePair_0) => keyValuePair_0.Key.Id).ToList();
			if (closeShapeTool.IsOuterShape)
			{
				continue;
			}
			List<UnitPoint> list_1 = method_20(value2, camshapeTool_0, camshapeTool_0);
			List<string> list = method_18(closeShapeTool, list_1, closeShapeTool);
			if (!list.IsNullOrEmpty())
			{
				list_0.AddRange(list);
			}
			List<CloseShapeTool> list_2 = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool, BevelCuttingType.Side);
			List<CloseShapeTool> list2 = ShapeHelper.smethod_75(camshapeTool_0, list_2, BevelCuttingType.Side);
			if (!list2.IsNullOrEmpty())
			{
				list_1 = method_20(value2, camshapeTool_0, camshapeTool_0);
				List<string> list3 = method_16(list2, list_1, closeShapeTool);
				if (!list3.IsNullOrEmpty())
				{
					List<string> collection2 = list3.Where((string string_0) => !list_0.Contains(string_0)).ToList();
					list_0.AddRange(collection2);
				}
			}
			ShapeHelper.smethod_79(list_2);
		}
		if (!list_0.IsNullOrEmpty() && method_21(camshapeTool_0, list_0, ibevel_0))
		{
			return method_22(camshapeTool_0, list_0, ibevel_0);
		}
		return false;
	}

	private List<string> method_15(List<CloseShapeTool> list_0, Dictionary<int, IDrawObject> dictionary_2, CloseShapeTool closeShapeTool_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < list_0.Count; i++)
		{
			List<string> list2 = new List<string>();
			CloseShapeTool closeShapeTool_1 = list_0[i];
			List<string> list3 = method_17(closeShapeTool_1, dictionary_2, closeShapeTool_0);
			if (!list3.IsNullOrEmpty())
			{
				list2.AddRange(list3);
			}
			if (!list2.IsNullOrEmpty())
			{
				List<string> list4 = list2;
				if (!list4.IsNullOrEmpty())
				{
					list.AddRange(list4);
				}
			}
		}
		return list;
	}

	private List<string> method_16(List<CloseShapeTool> list_0, List<UnitPoint> list_1, CloseShapeTool closeShapeTool_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < list_0.Count; i++)
		{
			List<string> list2 = new List<string>();
			CloseShapeTool closeShapeTool_1 = list_0[i];
			List<string> list3 = method_18(closeShapeTool_1, list_1, closeShapeTool_0);
			if (!list3.IsNullOrEmpty())
			{
				list2.AddRange(list3);
			}
			if (!list2.IsNullOrEmpty())
			{
				List<string> list4 = list2;
				if (!list4.IsNullOrEmpty())
				{
					list.AddRange(list4);
				}
			}
		}
		return list;
	}

	private List<string> method_17(CloseShapeTool closeShapeTool_0, Dictionary<int, IDrawObject> dictionary_2, CloseShapeTool closeShapeTool_1)
	{
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		List<string> list = new List<string>();
		if (closeShapeTool_1.CloseShapeParam.DrawingObjects.Count == drawingObjects.Count)
		{
			for (int i = 0; i < drawingObjects.Count; i++)
			{
				IDrawObject drawObject = drawingObjects[i];
				if (dictionary_2.ContainsKey(i))
				{
					IDrawObject drawObject2 = dictionary_2[i];
					if (drawObject2 != null && drawObject2.ObjectType == drawObject.ObjectType)
					{
						list.Add(drawObject.Id);
					}
				}
			}
		}
		else
		{
			Dictionary<int, IDrawObject>.ValueCollection values = dictionary_2.Values;
			List<int> list2 = new List<int>();
			using (Dictionary<int, string>.Enumerator enumerator = closeShapeTool_1.CloseShapeParam.OriginalDrawingObjectMapping.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<IDrawObject, bool> func = null;
					KeyValuePair<int, string> keyValuePair_0 = enumerator.Current;
					func = (IDrawObject idrawObject_0) =>
					{
						string id = idrawObject_0.Id;
						KeyValuePair<int, string> keyValuePair2 = keyValuePair_0;
						return id == keyValuePair2.Value;
					};
					if (values.Any(func))
					{
						KeyValuePair<int, string> keyValuePair = keyValuePair_0;
						list2.Add(keyValuePair.Key);
					}
				}
			}
			for (int num = 0; num < drawingObjects.Count; num++)
			{
				IDrawObject drawObject3 = drawingObjects[num];
				if (list2.Contains(num))
				{
					list.Add(drawObject3.Id);
				}
			}
		}
		return list;
	}

	private List<string> method_18(CloseShapeTool closeShapeTool_0, List<UnitPoint> list_0, CloseShapeTool closeShapeTool_1)
	{
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		double hitWidth = (CurrentCanvas as WPFCamCanvas).CoOrdinateSys.GetHitWidth();
		List<string> list = new List<string>();
		hitWidth = 0.1;
		if (!closeShapeTool_1.IsOuterShape && !closeShapeTool_0.IsOuterShape)
		{
			foreach (UnitPoint item3 in list_0)
			{
				UnitPoint unitPoint = item3;
				UnitPoint unitPoint2 = closeShapeTool_0.CenterOfGravityPoint - closeShapeTool_1.CenterOfGravityPoint;
				UnitPoint unitPoint3 = unitPoint;
				if (!object.ReferenceEquals(closeShapeTool_1, closeShapeTool_0) && !closeShapeTool_0.RotationAngle.EqualsInPrecision4(0.0))
				{
					unitPoint3 = PointHelper.GetRotatedPoint(unitPoint3, closeShapeTool_1.CenterOfGravityPoint, 0.0 - closeShapeTool_0.RotationAngle);
				}
				UnitPoint unitPoint4 = unitPoint3 + unitPoint2;
				Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(drawingObjects, unitPoint4, hitWidth);
				if (tuple != null)
				{
					int item = tuple.Item1;
					if (item != -1)
					{
						IDrawObject item2 = tuple.Item2;
						list.Add(item2.Id);
					}
				}
			}
		}
		return list;
	}

	private List<string> method_19(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0, IBevel ibevel_0, bool bool_5)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < list_0.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_0[i];
			try
			{
				List<string> list_1 = new List<string>();
				if (!BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_5))
				{
					continue;
				}
				CloseShapeTool closeShapeTool_0 = null;
				foreach (KeyValuePair<CloseShapeTool, Dictionary<int, IDrawObject>> item in CloseShapeBevelShapeIndexMapping)
				{
					closeShapeTool_0 = item.Key;
					Dictionary<int, IDrawObject> value = item.Value;
					List<CloseShapeTool> list2 = new List<CloseShapeTool>();
					list2.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
					List<CloseShapeTool> list_2 = list2;
					List<string> list3 = method_15(list_2, value, closeShapeTool_0);
					if (!list3.IsNullOrEmpty())
					{
						list_1.AddRange(list3);
					}
				}
				foreach (KeyValuePair<CloseShapeTool, Dictionary<IDrawObject, UnitPoint>> item2 in InnerCloseShapeBevelShapeIndexMapping)
				{
					closeShapeTool_0 = item2.Key;
					Dictionary<IDrawObject, UnitPoint> value2 = item2.Value;
					value2.Select((KeyValuePair<IDrawObject, UnitPoint> keyValuePair_0) => keyValuePair_0.Key.Id).ToList();
					if (closeShapeTool_0.IsOuterShape)
					{
						continue;
					}
					CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FirstOrDefault((CloseShapeTool closeShapeTool2) => closeShapeTool2.FamilyId == closeShapeTool_0.FamilyId);
					List<UnitPoint> list_3 = method_20(value2, camshapeTool_0, cAMShapeTool);
					List<string> list4 = method_18(closeShapeTool, list_3, closeShapeTool);
					if (!list4.IsNullOrEmpty())
					{
						list_1.AddRange(list4);
					}
					List<CloseShapeTool> list_4 = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_0, BevelCuttingType.Side);
					List<CloseShapeTool> list5 = ShapeHelper.smethod_75(cAMShapeTool, list_4, BevelCuttingType.Side);
					if (!list5.IsNullOrEmpty())
					{
						list_3 = method_20(value2, camshapeTool_0, cAMShapeTool);
						List<string> list6 = method_16(list5, list_3, closeShapeTool);
						if (!list6.IsNullOrEmpty())
						{
							List<string> collection = list6.Where((string string_0) => !list_1.Contains(string_0)).ToList();
							list_1.AddRange(collection);
						}
					}
					ShapeHelper.smethod_79(list_4);
					ShapeHelper.smethod_79(list5);
				}
				method_22(cAMShapeTool, list_1, ibevel_0);
				if (!list.Contains(cAMShapeTool.UniqueID))
				{
					list.Add(cAMShapeTool.UniqueID);
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		return list;
	}

	private List<UnitPoint> method_20(Dictionary<IDrawObject, UnitPoint> dictionary_2, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		Configuration configuration = Configuration.GetConfiguration();
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		UnitPoint unitPoint_3 = UnitPoint.Empty;
		UnitPoint unitPoint_4 = UnitPoint.Empty;
		double num = 0.0;
		foreach (KeyValuePair<IDrawObject, UnitPoint> item2 in dictionary_2)
		{
			UnitPoint value = item2.Value;
			if (camshapeTool_0.RotationAngle != 0.0)
			{
				num = camshapeTool_0.RotationAngle;
				unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FirstRotation - num);
				unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.SecondRotation - num);
				unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
				unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, (double)configuration.FourthRotation - num);
			}
			else
			{
				switch (camshapeTool_0.Rotation)
				{
				case 0:
				case 1:
					num = configuration.FirstRotation;
					unitPoint_ = value;
					unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
					unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
					unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
					break;
				case 2:
					num = configuration.SecondRotation;
					unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
					unitPoint_2 = value;
					unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
					unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
					break;
				case 3:
					num = configuration.ThirdRotation;
					unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
					unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
					unitPoint_3 = value;
					unitPoint_4 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
					break;
				case 4:
					num = configuration.FourthRotation;
					unitPoint_ = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
					unitPoint_2 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
					unitPoint_3 = PointHelper.GetRotatedPoint(value, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
					unitPoint_4 = value;
					break;
				}
			}
			UnitPoint item = LeadHelper.smethod_124(camshapeTool_0, camshapeTool_1, centerOfGravityPoint, value, unitPoint_, unitPoint_2, unitPoint_3, unitPoint_4, num);
			list.Add(item);
		}
		return list;
	}

	public void DeleteBevelData(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.HasBevel())
		{
			idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.TopHeight;
			idrawObject_0.ShapeParam.Bevel.SideHeight += idrawObject_0.ShapeParam.Bevel.BottomHeight;
			idrawObject_0.ShapeParam.Bevel.TopAngle = 0.0;
			idrawObject_0.ShapeParam.Bevel.TopHeight = 0.0;
			idrawObject_0.ShapeParam.Bevel.BottomAngle = 0.0;
			idrawObject_0.ShapeParam.Bevel.BottomHeight = 0.0;
			idrawObject_0.BevelObjects.TopBevelObject = null;
			idrawObject_0.BevelObjects.TopBevelAttachedObjects = null;
			idrawObject_0.BevelObjects.BottomBevelObject = null;
			idrawObject_0.BevelObjects.BottomBevelAttachedObjects = null;
			idrawObject_0.BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
		}
	}

	public void DeletCloseShapeBevelData(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return;
		}
		for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
			if (drawObject.ShapeParam.HasBevel())
			{
				DeleteBevelData(drawObject);
			}
		}
		closeShapeTool_0.IsTopBevelDirty = true;
		closeShapeTool_0.IsBottomBevelDirty = true;
	}

	public void DeleteAndApplyBevel(CAMShapeTool camshapeTool_0, List<string> list_0, IBevel ibevel_0)
	{
		Dictionary<CloseShapeTool, List<IDrawObject>> dictionary = BevelOffset.smethod_15(camshapeTool_0, list_0);
		foreach (KeyValuePair<CloseShapeTool, List<IDrawObject>> item in dictionary)
		{
			CloseShapeTool key = item.Key;
			List<IDrawObject> list_1 = key.CloseShapeParam.DrawingObjects.CloneWithSameId();
			CloseShapeTool closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(key.TopBevelCloseShape);
			CloseShapeTool closeShapeTool_2 = ShapeHelper.CloneCloseShapeWithSameId(key.BottomBevelCloseShape);
			DeletCloseShapeBevelData(key);
			if (BevelShapeHelper.HasAnyBevelCloseShape(key))
			{
				key.IsTopBevelDirty = true;
				key.IsBottomBevelDirty = true;
			}
			foreach (IDrawObject item2 in item.Value)
			{
				method_6(item2, ibevel_0);
			}
			method_7(ibevel_0, item.Value, key.CloseShapeParam.DrawingObjects);
			CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(key, CurrentCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
			if (bool_3)
			{
				CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, key.Id, closeShapeTool_, closeShapeTool_2, list_1));
			}
		}
	}

	private bool method_21(CAMShapeTool camshapeTool_0, List<string> list_0, IBevel ibevel_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		try
		{
			if (method_24(camshapeTool_0, ibevel_0, list_0, CurrentCanvas.ConfigurationSettings.CuttingOffset))
			{
				return true;
			}
			Common.ShowMessage(CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
			return false;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return false;
	}

	private bool method_22(CAMShapeTool camshapeTool_0, List<string> list_0, IBevel ibevel_0)
	{
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		DeleteAndApplyBevel(camshapeTool_0, list_0, ibevel_0);
		return method_23(camshapeTool_0, wpfcamCanvas_);
	}

	private bool method_23(CAMShapeTool camshapeTool_0, WPFCamCanvas wpfcamCanvas_0)
	{
		bool result;
		if (result = BevelOffset.ApplyBevelOffset(camshapeTool_0, bool_3: false, bool_4: true))
		{
			BevelShapeHelper.AssignBevelOnRemainingObjects(camshapeTool_0, int_1);
			LoopHelper.CreateLoopsAutomaticOnBevelOperation(CurrentCanvas, camshapeTool_0);
			BevelShapeHelper.DisableSideCutting(camshapeTool_0);
			BevelShapeHelper.AdjustCamShapeInsideSheet(wpfcamCanvas_0, camshapeTool_0);
			camshapeTool_0.SetDirtyFlagOn();
		}
		return result;
	}

	private bool method_24(CAMShapeTool camshapeTool_0, IBevel ibevel_0, List<string> list_0, double double_5)
	{
		string text = new MaterialThickness().FetchThicknessByMaterialThicknessID(CurrentCanvas.ConfigurationSettings.MaterialThicknessId);
		Preview3DBevelHelper.Initialize3DPreview(CurrentCanvas, camshapeTool_0, ibevel_0.AppliedOn, text.ConvertToDoubleSafe(), list_0, double_5);
		Preview3DBevelHelper.GeneratePreviewDataOnDemand(ibevel_0);
		Preview3DBevelHelper.Dispose();
		return method_25();
	}

	private bool method_25()
	{
		if (Preview3DBevelHelper.IsTopBevelProper)
		{
			return Preview3DBevelHelper.IsBottomBevelProper;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_0(KeyValuePair<IPartInfo, int> keyValuePair_0)
	{
		return keyValuePair_0.Key is ConnectedPartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Bevel != null;
	}

	[CompilerGenerated]
	private static string smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id;
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return idrawObject_0.ShapeParam.Bevel.OffsetBottomBevel;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_4(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ShapeParam.Bevel != null)
		{
			return idrawObject_0.ShapeParam.Bevel.OffsetTopBevel;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsGeneratedObject();
	}

	[CompilerGenerated]
	private static Class2613<string> smethod_6(LeadPoint leadPoint_0)
	{
		return new Class2613<string>(leadPoint_0.CamShape.UniqueID);
	}

	[CompilerGenerated]
	private static string smethod_7(KeyValuePair<int, IDrawObject> keyValuePair_0)
	{
		return keyValuePair_0.Value.Id;
	}

	[CompilerGenerated]
	private static string smethod_8(KeyValuePair<IDrawObject, UnitPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key.Id;
	}

	[CompilerGenerated]
	private static string smethod_9(KeyValuePair<IDrawObject, UnitPoint> keyValuePair_0)
	{
		return keyValuePair_0.Key.Id;
	}
}
