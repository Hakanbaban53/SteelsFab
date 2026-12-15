using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class TextCommandCAM : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1141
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
	private sealed class Class1142
	{
		public CAMShapeTool camshapeTool_0;
	}

	[CompilerGenerated]
	private sealed class Class1143
	{
		private sealed class Class1144
		{
			public Class1143 class1143_0;

			public Class1142 class1142_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1142 class1142_0;

		public UnitPoint unitPoint_0;

		public List<CloseShapeTool> list_0;

		public UnitPoint unitPoint_1;

		public List<CloseShapeTool> list_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			CloseShapeTool closeShapeTool = closeShapeTool_0.CloneWithSameId();
			UnitPoint unitPoint = class1142_0.camshapeTool_0.CenterOfGravityPoint - unitPoint_0;
			closeShapeTool.MoveShape(unitPoint);
			closeShapeTool.UpdateMeasurementsAndLocation();
			class1142_0.camshapeTool_0.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			list_0.Add(closeShapeTool_0.CloneWithSameId());
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			double num = class1142_0.camshapeTool_0.RotationAngle + class1142_0.camshapeTool_0.RotationAngleAdjusted;
			if (!num.EqualsInPrecision4(0.0))
			{
				closeShapeTool_0.RotateShape(num, unitPoint_1);
			}
		}

		public bool method_3(CloseShapeTool closeShapeTool_0)
		{
			Class1142 class1142_0 = this.class1142_0;
			return list_1.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1145
	{
		private sealed class Class1146
		{
			public Class1145 class1145_0;

			public Class1143 class1143_0;

			public Class1142 class1142_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1143 class1143_0;

		public Class1142 class1142_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1143 class1143_0 = this.class1143_0;
			Class1142 class1142_0 = this.class1142_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1147
	{
		private sealed class Class1148
		{
			public Class1147 class1147_0;

			public Class1143 class1143_0;

			public Class1142 class1142_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1143 class1143_0;

		public Class1142 class1142_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1143 class1143_0 = this.class1143_0;
			Class1142 class1142_0 = this.class1142_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1149
	{
		private sealed class Class1150
		{
			public Class1149 class1149_0;

			public Class1143 class1143_0;

			public Class1142 class1142_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1143 class1143_0;

		public Class1142 class1142_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1143 class1143_0 = this.class1143_0;
			Class1142 class1142_0 = this.class1142_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1151
	{
		public CAMShapeTool camshapeTool_0;
	}

	[CompilerGenerated]
	private sealed class Class1152
	{
		private sealed class Class1153
		{
			public Class1152 class1152_0;

			public Class1151 class1151_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1151 class1151_0;

		public List<CloseShapeTool> list_0;

		public List<CloseShapeTool> list_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			CloseShapeTool item = closeShapeTool_0.CloneWithSameId();
			class1151_0.camshapeTool_0.CAMShapeParam.MarkingShapes.Add(item);
			list_0.Add(item);
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			Class1151 class1151_0 = this.class1151_0;
			return list_1.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1154
	{
		private sealed class Class1155
		{
			public Class1154 class1154_0;

			public Class1152 class1152_0;

			public Class1151 class1151_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1152 class1152_0;

		public Class1151 class1151_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1152 class1152_0 = this.class1152_0;
			Class1151 class1151_0 = this.class1151_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1156
	{
		private sealed class Class1157
		{
			public Class1156 class1156_0;

			public Class1152 class1152_0;

			public Class1151 class1151_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1152 class1152_0;

		public Class1151 class1151_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1152 class1152_0 = this.class1152_0;
			Class1151 class1151_0 = this.class1151_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1158
	{
		private sealed class Class1159
		{
			public Class1158 class1158_0;

			public Class1152 class1152_0;

			public Class1151 class1151_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(CloseShapeTool closeShapeTool_1)
			{
				return closeShapeTool_1.Id == closeShapeTool_0.Id;
			}
		}

		public Class1152 class1152_0;

		public Class1151 class1151_0;

		public List<CloseShapeTool> list_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			Class1152 class1152_0 = this.class1152_0;
			Class1151 class1151_0 = this.class1151_0;
			return list_0.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1160
	{
		public List<CloseShapeTool> list_0;

		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
			UnitPoint unitPoint_ = camshapeTool_1.CenterOfGravityPoint - camshapeTool_0.CenterOfGravityPoint;
			closeShapeTool.MoveShape(unitPoint_);
			closeShapeTool.UpdateMeasurementsAndLocation();
			double num = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
			if (!num.EqualsInPrecision4(0.0))
			{
				closeShapeTool.RotateShape(num, camshapeTool_1.CenterOfGravityPoint);
			}
			camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
			list_0.Add(closeShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1161
	{
		public List<CloseShapeTool> list_0;

		public CAMShapeTool camshapeTool_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			camshapeTool_0.CAMShapeParam.MarkingShapes.Add(closeShapeTool_0);
			list_0.Add(closeShapeTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1162
	{
		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			CloseShapeTool closeShapeTool = closeShapeTool_0.CloneWithSameId();
			UnitPoint unitPoint_ = camshapeTool_1.CenterOfGravityPoint - camshapeTool_0.CenterOfGravityPoint;
			closeShapeTool.MoveShape(unitPoint_);
			closeShapeTool.UpdateMeasurementsAndLocation();
			camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1163
	{
		public Class1162 class1162_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			double num = class1162_0.camshapeTool_1.RotationAngle + class1162_0.camshapeTool_1.RotationAngleAdjusted;
			if (!num.EqualsInPrecision4(0.0))
			{
				closeShapeTool_0.RotateShape(num, unitPoint_0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1164
	{
		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, 0.5);
		}
	}

	[CompilerGenerated]
	private TextMarkType textMarkType_0;

	[CompilerGenerated]
	private object object_0;

	[CompilerGenerated]
	private TextCommand.TextToolsCommandType textToolsCommandType_0;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	[CompilerGenerated]
	private CommonEnums.TextMarkOperationType textMarkOperationType_0;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, WPFCommandHelper.PreparedDataShape> func_1;

	public TextMarkType TextMarkCommandType
	{
		[CompilerGenerated]
		get
		{
			return textMarkType_0;
		}
		[CompilerGenerated]
		set
		{
			textMarkType_0 = value;
		}
	}

	private object InputParam
	{
		[CompilerGenerated]
		get
		{
			return object_0;
		}
		[CompilerGenerated]
		set
		{
			object_0 = value;
		}
	}

	public TextCommand.TextToolsCommandType CommandType
	{
		[CompilerGenerated]
		get
		{
			return textToolsCommandType_0;
		}
		[CompilerGenerated]
		set
		{
			textToolsCommandType_0 = value;
		}
	}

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

	public CommonEnums.TextMarkOperationType OperationType
	{
		[CompilerGenerated]
		get
		{
			return textMarkOperationType_0;
		}
		[CompilerGenerated]
		set
		{
			textMarkOperationType_0 = value;
		}
	}

	public TextCommandCAM(TextCommand.TextToolsCommandType textToolsCommandType_1, CommonEnums.TextMarkOperationType textMarkOperationType_1)
	{
		CommandType = textToolsCommandType_1;
		CaptureSnapPoint = true;
		OperationType = textMarkOperationType_1;
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (OperationType == CommonEnums.TextMarkOperationType.InsertTextMark)
		{
			if (wPFCamCanvas.DataModel.SelectedCount == 0 && (wPFCamCanvas.RemnantShapes.IsNullOrEmpty() || wPFCamCanvas.RemnantShapes.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant).ToList().IsNullOrEmpty()))
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				CurrentCanvas.SetCommand(new SelectCommand());
				return false;
			}
			if (CurrentCanvas.DataModel.SelectedCount > 1)
			{
				CurrentCanvas.DataModel.RemoveSelectedObjects();
				CurrentCanvas.SetCommand(new SelectCommand());
				return false;
			}
		}
		else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark && wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (commandSenderType != CommandEnums.CommandSenderType.MouseDown)
		{
			return;
		}
		if (OperationType == CommonEnums.TextMarkOperationType.InsertTextMark)
		{
			double num = mousePoint.XWhole.RoundToThreePrecision();
			double num2 = mousePoint.YWhole.RoundToThreePrecision();
			UnitPoint unitPoint = new UnitPoint(num, num2);
			CAMShapeTool cAMShapeTool = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
			if (cAMShapeTool == null)
			{
				return;
			}
			if (!(cAMShapeTool.ShapeParam as CAMShapeParameter).ClosedShapeOuterLayer.IsPointInsideUsingWpfGeometry(unitPoint))
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return;
			}
			TextToolInputData textToolInputData = (TextToolInputData)InputParam;
			textToolInputData.XLocation = num;
			textToolInputData.YLocation = num2;
			textToolInputData.IsPickLocationPoint = false;
			InputParam = textToolInputData;
			if (!method_13(InputParam))
			{
				return;
			}
			if (!textToolInputData.IsPickLocationPoint)
			{
				if (TextMarkCommandType == TextMarkType.OnPart)
				{
					method_0();
				}
				else
				{
					method_1(CurrentCanvas as WPFCamCanvas);
				}
			}
		}
		else if (OperationType == CommonEnums.TextMarkOperationType.DeleteTextMark)
		{
			method_18(mousePoint);
		}
		else
		{
			_ = OperationType;
		}
		CurrentCanvas.SetCommand(new SelectCommand());
	}

	public override void Execute()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (!wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
		{
			TextMarkCommandType = TextMarkType.OnRemnantArea;
		}
		else
		{
			if (wPFCamCanvas.DataModel.SelectedCount <= 0)
			{
				return;
			}
			TextMarkCommandType = TextMarkType.OnPart;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		method_16();
		if (!method_13(InputParam))
		{
			return;
		}
		if (TextMarkCommandType == TextMarkType.OnPart)
		{
			if (!(InputParam as TextToolInputData).IsPickLocationPoint)
			{
				method_0();
				CurrentCanvas.SetCommand(new SelectCommand());
			}
		}
		else if (!(InputParam as TextToolInputData).IsPickLocationPoint)
		{
			method_1(CurrentCanvas as WPFCamCanvas);
		}
	}

	private void method_0()
	{
		if (CommandType != TextCommand.TextToolsCommandType.VectorTextTool && (InputParam as TextToolInputData).IsVector)
		{
			CommandType = TextCommand.TextToolsCommandType.VectorTextTool;
		}
		CAMShapeTool camshapeTool_0 = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().FirstOrDefault();
		if (camshapeTool_0 == null || CommandType != TextCommand.TextToolsCommandType.VectorTextTool)
		{
			return;
		}
		TextToolInputData textToolInputData = InputParam as TextToolInputData;
		VectorTextParam vectorTextParam = method_17(textToolInputData);
		MarkingFailtype markingFailtype_ = MarkingFailtype.None;
		List<CloseShapeTool> list_ = new List<CloseShapeTool>();
		UnitPoint unitPoint_ = new UnitPoint(textToolInputData.XLocation, textToolInputData.YLocation);
		_ = unitPoint_.IsZero;
		if (vectorTextParam == null)
		{
			return;
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		ApplyOperationMode = LeadSelectionHelper.ShowSelectOperationDialog(ApplyOperationMode);
		switch (ApplyOperationMode)
		{
		default:
			return;
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
			method_7(camshapeTool_0, vectorTextParam, unitPoint_, out markingFailtype_, out list_);
			break;
		case CommonEnums.ApplyOperationMode.SamePositionParts:
			method_7(camshapeTool_0, vectorTextParam, unitPoint_, out markingFailtype_, out list_);
			if (!list_.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_3 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
					where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
					select cAMShapeTool).ToList();
				method_8(camshapeTool_0, list_3, ApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts, list_, unitPoint_);
			}
			break;
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
			method_7(camshapeTool_0, vectorTextParam, unitPoint_, out markingFailtype_, out list_);
			if (!list_.IsNullOrEmpty())
			{
				List<CAMShapeTool> list_2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
					where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
					select cAMShapeTool).ToList();
				method_8(camshapeTool_0, list_2, ApplyOperationMode != CommonEnums.ApplyOperationMode.AllIdenticalParts, list_, unitPoint_);
			}
			break;
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_1(WPFCamCanvas wpfcamCanvas_0)
	{
		TextToolInputData textToolInputData = InputParam as TextToolInputData;
		VectorTextParam vectorTextParam = method_17(textToolInputData);
		MarkingFailtype markingFailtype_ = MarkingFailtype.None;
		new List<CloseShapeTool>();
		if (vectorTextParam == null)
		{
			return;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		RemnantTextInputParam remnantTextInputParam = new RemnantTextInputParam();
		remnantTextInputParam.FontAngle = vectorTextParam.FontAngle;
		remnantTextInputParam.FontHeight = vectorTextParam.FontHeight;
		remnantTextInputParam.SkewAngle = vectorTextParam.SkewAngle;
		remnantTextInputParam.Text = vectorTextParam.Text;
		remnantTextInputParam.TextWidth = vectorTextParam.TextWidth;
		remnantTextInputParam.Units = vectorTextParam.Units;
		remnantTextInputParam.VectorTextType = vectorTextParam.VectorTextType;
		RemnantTextInputParam textInputParameter = remnantTextInputParam;
		try
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			UnitPoint unitPoint = new UnitPoint(textToolInputData.XLocation, textToolInputData.YLocation);
			list2 = method_3(unitPoint, vectorTextParam);
			if (list2.IsNullOrEmpty())
			{
				return;
			}
			list2.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
			});
			list = MarkingHelper.GetMarkingShapes(list2);
			if (!list.IsNullOrEmpty())
			{
				if (!method_2(wpfcamCanvas_0, list, out markingFailtype_) && markingFailtype_ != MarkingFailtype.None)
				{
					string string_ = ((markingFailtype_ == MarkingFailtype.MarkingTextFailed) ? CommonFunction.GetUIMessage("REMNANT_MARKING_NOT_ALLOW") : CommonFunction.GetUIMessage("MARKING_OUT_OF_REMNANT"));
					Common.ShowMessage(string_, CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					list.ToList();
					list.Clear();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
					CurrentCanvas.SetCommand(new SelectCommand());
					return;
				}
				TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(list, textInputParameter, unitPoint));
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
				wpfcamCanvas_0.AddTextMark(textmarkShape, bool_12: true);
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			}
			CurrentCanvas.SetCommand(new SelectCommand());
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public void CreateAndAddRemnantTextsToCanvas(WPFCamCanvas wpfcamCanvas_0, List<RemnantTextMarkInfo> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		try
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			foreach (RemnantTextMarkInfo item in list_0)
			{
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				try
				{
					List<IDrawObject> list2 = new List<IDrawObject>();
					UnitPoint location = item.Location;
					VectorTextParam vectorTextParam = new VectorTextParam();
					vectorTextParam.FontAngle = item.TextInputParameter.FontAngle;
					vectorTextParam.FontHeight = item.TextInputParameter.FontHeight;
					vectorTextParam.SkewAngle = item.TextInputParameter.SkewAngle;
					vectorTextParam.Text = item.TextInputParameter.Text;
					vectorTextParam.TextWidth = item.TextInputParameter.TextWidth;
					vectorTextParam.Units = item.TextInputParameter.Units;
					vectorTextParam.VectorTextType = item.TextInputParameter.VectorTextType;
					VectorTextParam vectorTextParam_ = vectorTextParam;
					list2 = method_3(location, vectorTextParam_);
					if (list2.IsNullOrEmpty())
					{
						return;
					}
					list2.ForEach((IDrawObject idrawObject_0) =>
					{
						idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
					});
					list = MarkingHelper.GetMarkingShapes(list2);
					if (!list.IsNullOrEmpty())
					{
						TextMarkTool textmarkShape = TextMarkTool.GetTextmarkShape(new TextMarkParameters(list, item.TextInputParameter, location));
						wpfcamCanvas_0.AddTextMark(textmarkShape, bool_12: true);
					}
				}
				catch (Exception exception_)
				{
					ExceptionHelper.LogError(exception_);
				}
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
		catch (Exception exception_2)
		{
			ExceptionHelper.LogError(exception_2);
		}
	}

	private bool method_2(WPFCamCanvas wpfcamCanvas_0, List<CloseShapeTool> list_0, out MarkingFailtype markingFailtype_0)
	{
		markingFailtype_0 = MarkingFailtype.None;
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		StockHelper.DummyUsedSheetInfo dummyUsedSheetInfo = StockHelper.smethod_7(wpfcamCanvas_0);
		RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list_0);
		bool result = false;
		if (dummyUsedSheetInfo == null)
		{
			markingFailtype_0 = MarkingFailtype.MarkingTextFailed;
			return false;
		}
		foreach (CloseShapeTool reusableCloseShape in dummyUsedSheetInfo.ReusableCloseShapes)
		{
			CAMShapeTool camshapeTool_ = CAMShapeTool.CreateCAMShape(reusableCloseShape);
			if (method_5(boundingRectangleLightCached, camshapeTool_, out markingFailtype_0))
			{
				result = true;
			}
		}
		return result;
	}

	private List<IDrawObject> method_3(UnitPoint unitPoint_1, VectorTextParam vectorTextParam_0)
	{
		List<IDrawObject> vectorTextDrawObjs = VectorTextCommand.GetVectorTextDrawObjs(unitPoint_1, vectorTextParam_0);
		if (!vectorTextDrawObjs.Any())
		{
			return null;
		}
		return vectorTextDrawObjs;
	}

	private bool method_4(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, bool bool_3)
	{
		if (camshapeTool_0.FamilyId != camshapeTool_1.FamilyId)
		{
			return false;
		}
		if (bool_3)
		{
			double double_ = camshapeTool_0.RotationAngle % 360.0;
			double double_2 = camshapeTool_1.RotationAngle % 360.0;
			if (!double_.EqualsInPrecision(double_2, 1.0))
			{
				return false;
			}
		}
		return true;
	}

	private bool method_5(RectangleLight rectangleLight_0, CAMShapeTool camshapeTool_0, out MarkingFailtype markingFailtype_0)
	{
		markingFailtype_0 = MarkingFailtype.None;
		WPFCamCanvas sheetRectange = (WPFCamCanvas)CurrentCanvas;
		RectangleLight rectangleLight_1 = WPFCommandHelper.SetSheetRectange(sheetRectange);
		return smethod_0(camshapeTool_0, rectangleLight_0, rectangleLight_1, out markingFailtype_0);
	}

	[Obsolete]
	private bool method_6(CAMShapeTool camshapeTool_0, VectorTextParam vectorTextParam_0, out MarkingFailtype markingFailtype_0, out List<CloseShapeTool> list_0)
	{
		list_0 = new List<CloseShapeTool>();
		markingFailtype_0 = MarkingFailtype.None;
		Dictionary<string, List<CloseShapeTool>> dictionary = new Dictionary<string, List<CloseShapeTool>>();
		try
		{
			List<IDrawObject> list = new List<IDrawObject>();
			list = method_3(camshapeTool_0.CenterOfGravityPoint, vectorTextParam_0);
			if (list.IsNullOrEmpty())
			{
				return false;
			}
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
			UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(boundingRectangle);
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
			});
			list_0 = MarkingHelper.GetMarkingShapes(list);
			list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				CloseShapeTool closeShapeTool = closeShapeTool_0.CloneWithSameId();
				UnitPoint unitPoint = camshapeTool_0.CenterOfGravityPoint - unitPoint_0;
				closeShapeTool.MoveShape(unitPoint);
				closeShapeTool.UpdateMeasurementsAndLocation();
				camshapeTool_0.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
			});
			list_0.Clear();
			List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
			camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				list_1.Add(closeShapeTool_0.CloneWithSameId());
			});
			list_0.AddRange(list_1);
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(camshapeTool_0.CAMShapeParam.MarkingShapes.Cast<IDrawObject>().ToList());
			UnitPoint unitPoint_1 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
			camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				double num = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
				if (!num.EqualsInPrecision4(0.0))
				{
					closeShapeTool_0.RotateShape(num, unitPoint_1);
				}
			});
			boundingRectangle2 = RectangleHelper.GetBoundingRectangle(camshapeTool_0.CAMShapeParam.MarkingShapes.Cast<IDrawObject>().ToList());
			RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(camshapeTool_0.CAMShapeParam.MarkingShapes.ToList());
			if (!method_5(boundingRectangleLightCached, camshapeTool_0, out markingFailtype_0))
			{
				if (markingFailtype_0 == MarkingFailtype.MarkingShapeIsBigger)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_NOTFIT"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					List<CloseShapeTool> list_2 = list_0.ToList();
					camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_2.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
					list_0.Clear();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
					return false;
				}
				if (markingFailtype_0 == MarkingFailtype.MarkingShapeInterSectWithHole)
				{
					MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_INTERSECT_HOLE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.OkCancel, MessageBoxIcon.Warning);
					if (dialogResult == MessageBoxResult.Cancel)
					{
						List<CloseShapeTool> list_3 = list_0.ToList();
						camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_3.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
						list_0.Clear();
						return false;
					}
				}
				else if (markingFailtype_0 == MarkingFailtype.MarkingShapeIsOutOfShape)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					List<CloseShapeTool> list_4 = list_0.ToList();
					camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_4.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
					list_0.Clear();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
					return false;
				}
			}
			camshapeTool_0.SetDirtyFlagOn();
			camshapeTool_0.UpdateMeasurementsAndLocation();
			List<CloseShapeTool> list_5 = list_0.ToList();
			List<CloseShapeTool> value = camshapeTool_0.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => list_5.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id)).ToList();
			dictionary.Add(camshapeTool_0.UniqueID, value);
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(dictionary));
			CurrentCanvas.DoInvalidate();
		}
		catch (Exception exception_)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
			ExceptionHelper.LogError(exception_);
			return false;
		}
		return true;
	}

	private bool method_7(CAMShapeTool camshapeTool_0, VectorTextParam vectorTextParam_0, UnitPoint unitPoint_1, out MarkingFailtype markingFailtype_0, out List<CloseShapeTool> list_0)
	{
		list_0 = new List<CloseShapeTool>();
		markingFailtype_0 = MarkingFailtype.None;
		Dictionary<string, List<CloseShapeTool>> dictionary = new Dictionary<string, List<CloseShapeTool>>();
		try
		{
			double num = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
			camshapeTool_0.RotateShape(0.0 - num, camshapeTool_0.CenterOfGravityPoint);
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, camshapeTool_0.CenterOfGravityPoint, 0.0 - num);
			list_0 = method_12(rotatedPoint);
			if (list_0.IsNullOrEmpty())
			{
				return false;
			}
			List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
			list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				CloseShapeTool item = closeShapeTool_0.CloneWithSameId();
				camshapeTool_0.CAMShapeParam.MarkingShapes.Add(item);
				list_1.Add(item);
			});
			list_0.Clear();
			list_0.AddRange(list_1);
			RectangleLight boundingRectangleLightCached = RectangleHelper.GetBoundingRectangleLightCached(list_0.Cast<CloseShapeTool>().ToList());
			if (!method_5(boundingRectangleLightCached, camshapeTool_0, out markingFailtype_0))
			{
				camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
				if (markingFailtype_0 == MarkingFailtype.MarkingShapeIsBigger)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_NOTFIT"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					List<CloseShapeTool> list_2 = list_0.ToList();
					camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_2.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
					list_0.Clear();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
					return false;
				}
				if (markingFailtype_0 == MarkingFailtype.MarkingShapeInterSectWithHole)
				{
					MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_INTERSECT_HOLE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.OkCancel, MessageBoxIcon.Warning);
					if (dialogResult == MessageBoxResult.Cancel)
					{
						List<CloseShapeTool> list_3 = list_0.ToList();
						camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_3.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
						list_0.Clear();
						return false;
					}
				}
				else if (markingFailtype_0 == MarkingFailtype.MarkingShapeIsOutOfShape)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("MARKING_OUT_OF_SHAPE"), CommonFunction.GetUIMessage("MARKING_OPERATION_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					List<CloseShapeTool> list_4 = list_0.ToList();
					camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => list_4.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id));
					list_0.Clear();
					ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
					return false;
				}
			}
			camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
			camshapeTool_0.SetDirtyFlagOn();
			camshapeTool_0.UpdateMeasurementsAndLocation();
			List<CloseShapeTool> list_5 = list_0.ToList();
			List<CloseShapeTool> value = camshapeTool_0.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => list_5.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id == closeShapeTool_0.Id)).ToList();
			dictionary.Add(camshapeTool_0.UniqueID, value);
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(dictionary));
			CurrentCanvas.DoInvalidate();
		}
		catch (Exception exception_)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
			ExceptionHelper.LogError(exception_);
			return false;
		}
		return true;
	}

	private void method_8(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, bool bool_3, List<CloseShapeTool> list_1, UnitPoint unitPoint_1)
	{
		if (list_1.IsNullOrEmpty() || list_0.IsNullOrEmpty())
		{
			return;
		}
		Dictionary<string, List<CloseShapeTool>> dictionary = new Dictionary<string, List<CloseShapeTool>>();
		try
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				CAMShapeTool cAMShapeTool = list_0[i];
				if (method_4(cAMShapeTool, camshapeTool_0, bool_3) && cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)
				{
					List<CloseShapeTool> list = method_10(camshapeTool_0, cAMShapeTool, list_1, unitPoint_1);
					if (!list.IsNullOrEmpty())
					{
						List<CloseShapeTool> source = list;
						dictionary.Add(cAMShapeTool.UniqueID, source.ToList());
					}
				}
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoTextMark(dictionary));
		}
		catch (Exception exception_)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.OperationFailed);
			ExceptionHelper.LogError(exception_);
		}
		CurrentCanvas.DoInvalidate();
	}

	[Obsolete]
	private List<CloseShapeTool> method_9(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<CloseShapeTool> list_0)
	{
		List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
		try
		{
			list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
				UnitPoint unitPoint = camshapeTool_1.CenterOfGravityPoint - camshapeTool_0.CenterOfGravityPoint;
				closeShapeTool.MoveShape(unitPoint);
				closeShapeTool.UpdateMeasurementsAndLocation();
				double num = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
				if (!num.EqualsInPrecision4(0.0))
				{
					closeShapeTool.RotateShape(num, camshapeTool_1.CenterOfGravityPoint);
				}
				camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
				list_1.Add(closeShapeTool);
			});
			camshapeTool_1.SetDirtyFlagOn();
			camshapeTool_1.UpdateMeasurementsAndLocation();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list_1;
	}

	private List<CloseShapeTool> method_10(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<CloseShapeTool> list_0, UnitPoint unitPoint_1)
	{
		List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
		try
		{
			double num = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
			camshapeTool_0.RotateShape(0.0 - num, camshapeTool_0.CenterOfGravityPoint);
			UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, camshapeTool_0.CenterOfGravityPoint, 0.0 - num);
			UnitPoint unitPoint = new UnitPoint(camshapeTool_0.BoundingBox.Left, camshapeTool_0.BoundingBox.Top);
			UnitPoint unitPoint2 = rotatedPoint - unitPoint;
			camshapeTool_0.RotateShape(num, camshapeTool_0.CenterOfGravityPoint);
			double num2 = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
			camshapeTool_1.RotateShape(0.0 - num2, camshapeTool_1.CenterOfGravityPoint);
			UnitPoint unitPoint3 = new UnitPoint(camshapeTool_1.BoundingBox.Left, camshapeTool_1.BoundingBox.Top);
			UnitPoint unitPoint_2 = unitPoint3 + unitPoint2;
			List<CloseShapeTool> list = method_12(unitPoint_2);
			if (list.IsNullOrEmpty())
			{
				return null;
			}
			list.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool_0);
				list_1.Add(closeShapeTool_0);
			});
			camshapeTool_1.RotateShape(num2, camshapeTool_1.CenterOfGravityPoint);
			camshapeTool_1.SetDirtyFlagOn();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return list_1;
	}

	private void method_11(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, List<CloseShapeTool> list_0)
	{
		try
		{
			list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				CloseShapeTool closeShapeTool = closeShapeTool_0.CloneWithSameId();
				UnitPoint unitPoint = camshapeTool_1.CenterOfGravityPoint - camshapeTool_0.CenterOfGravityPoint;
				closeShapeTool.MoveShape(unitPoint);
				closeShapeTool.UpdateMeasurementsAndLocation();
				camshapeTool_1.CAMShapeParam.MarkingShapes.Add(closeShapeTool);
			});
			SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(camshapeTool_1.CAMShapeParam.MarkingShapes.Cast<IDrawObject>().ToList());
			UnitPoint unitPoint_0 = RectangleHelper.RectangleCenterPoint(boundingRectangle);
			camshapeTool_1.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				double num = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
				if (!num.EqualsInPrecision4(0.0))
				{
					closeShapeTool_0.RotateShape(num, unitPoint_0);
				}
			});
			camshapeTool_1.SetDirtyFlagOn();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private List<CloseShapeTool> method_12(UnitPoint unitPoint_1)
	{
		if (InputParam == null)
		{
			return null;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		TextToolInputData textToolInputData_ = InputParam as TextToolInputData;
		VectorTextParam vectorTextParam = method_17(textToolInputData_);
		if (vectorTextParam == null)
		{
			return null;
		}
		List<IDrawObject> list2 = method_3(unitPoint_1, vectorTextParam);
		if (list2.IsNullOrEmpty())
		{
			return null;
		}
		list2.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
		});
		list = MarkingHelper.GetMarkingShapes(list2);
		if (list == null)
		{
			return null;
		}
		return list;
	}

	private bool method_13(object object_1)
	{
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.TextSettings, object_1);
		bool value;
		if (!(value = frmPropertyGridDialog.ShowModal()))
		{
			CurrentCanvas.SetCommand(new SelectCommand());
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
			return value;
		}
		InputParam = frmPropertyGridDialog.GetModifiedData();
		method_14(InputParam);
		return value;
	}

	private void method_14(object object_1)
	{
		if (object_1 != null && object_1 is TextToolInputData textToolInputData && textToolInputData.FontFamily.IsStyleAvailable(FontStyle.Regular))
		{
			Font font = TextHelper.CreateFont(textToolInputData.FontFamily.Name, 10f, FontStyle.Regular);
			textToolInputData.Font = font;
		}
	}

	private void method_15()
	{
		if (InputParam is TextToolInputData textToolInputData && !string.IsNullOrEmpty(textToolInputData.Text))
		{
			CurrentCanvas.Other1 = textToolInputData;
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		}
		else
		{
			CurrentCanvas.SetCommand(new SelectCommand());
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
		}
	}

	private void method_16()
	{
		switch (CommandType)
		{
		case TextCommand.TextToolsCommandType.TextTool:
			if (InputParam == null)
			{
				InputParam = new TextToolInputData();
			}
			break;
		case TextCommand.TextToolsCommandType.VectorTextTool:
			if (InputParam == null)
			{
				InputParam = new TextToolInputData
				{
					IsVector = true,
					IsForCam = true,
					IsForRemnantMarking = true
				};
			}
			break;
		}
	}

	private VectorTextParam method_17(TextToolInputData textToolInputData_0)
	{
		if (textToolInputData_0 == null)
		{
			return null;
		}
		VectorTextParam vectorTextParam = new VectorTextParam();
		vectorTextParam.FontAngle = textToolInputData_0.FontAngle;
		vectorTextParam.FontHeight = textToolInputData_0.FontSize;
		vectorTextParam.SkewAngle = textToolInputData_0.SkewAngle;
		vectorTextParam.Text = textToolInputData_0.Text;
		vectorTextParam.TextWidth = textToolInputData_0.TextWidth;
		vectorTextParam.Units = textToolInputData_0.Units;
		vectorTextParam.VectorTextType = textToolInputData_0.VectorTextType;
		return vectorTextParam;
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("TEXTTOOLS");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TEXT_VARIABLE");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	private static bool smethod_0(CAMShapeTool camshapeTool_0, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1, out MarkingFailtype markingFailtype_0)
	{
		markingFailtype_0 = MarkingFailtype.None;
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Top), new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Top))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Top), new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Bottom))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Right, rectangleLight_0.Bottom), new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Bottom))));
		list.Add(LineTool.GetLine(new LineParameter(new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Bottom), new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Top))));
		CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(list);
		CloseShapeTool closeShapeTool = closeShapeTool_.CloneWithSameId();
		double degree = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
		UnitPoint referencePoint = new UnitPoint(rectangleLight_0.Left, rectangleLight_0.Top);
		closeShapeTool.RotateShape(degree, referencePoint);
		return smethod_1(closeShapeTool_, closeShapeTool, new List<CAMShapeTool> { camshapeTool_0 }, rectangleLight_0, rectangleLight_1, out markingFailtype_0);
	}

	private static bool smethod_1(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1, out MarkingFailtype markingFailtype_0)
	{
		markingFailtype_0 = MarkingFailtype.None;
		if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
		{
			markingFailtype_0 = MarkingFailtype.MarkingShapeIsBigger;
			return false;
		}
		if (list_0 == null)
		{
			return false;
		}
		List<CAMShapeTool> source = list_0.ToList();
		CloseShapeTool closeShapeTool = null;
		bool checkBothSideShapes = false;
		bool flag = false;
		List<WPFCommandHelper.PreparedDataShape> source2 = source.Select((CAMShapeTool camshapeTool_0) => WPFCommandHelper.PrepareSideData(camshapeTool_0)).ToList();
		if (flag = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
		{
			closeShapeTool = closeShapeTool_1.BottomBevelCloseShape;
			checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
		}
		WPFCommandHelper.PreparedData preparedData = new WPFCommandHelper.PreparedData();
		preparedData.sideShape = closeShapeTool_1;
		preparedData.sideBevelShape = closeShapeTool;
		preparedData.checkBothSideShapes = checkBothSideShapes;
		preparedData.shapeHasBottomBevel = flag;
		WPFCommandHelper.PreparedData outer = preparedData;
		WPFCommandHelper.PreparedDataShape preparedDataShape = new WPFCommandHelper.PreparedDataShape();
		preparedDataShape.Outer = outer;
		bool result = false;
		List<WPFCommandHelper.PreparedDataShape> list = source2.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			WPFCommandHelper.PreparedDataShape preparedDataShape2 = list[num];
			WPFCommandHelper.PreparedData outer2 = preparedDataShape2.Outer;
			switch (WPFCommandHelper.CheckIntersection(closeShapeTool_1, closeShapeTool, outer2.sideShape, outer2.sideBevelShape, checkBothSideShapes, flag, outer2.checkBothSideShapes, outer2.shapeHasBottomBevel))
			{
			case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
				markingFailtype_0 = MarkingFailtype.MarkingShapeIsOutOfShape;
				break;
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
				markingFailtype_0 = MarkingFailtype.None;
				result = true;
				foreach (WPFCommandHelper.PreparedData item in preparedDataShape2.Inner)
				{
					switch (WPFCommandHelper.CheckIntersection(closeShapeTool_1, closeShapeTool, item.sideShape, item.sideBevelShape, checkBothSideShapes, flag, item.checkBothSideShapes, item.shapeHasBottomBevel))
					{
					case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
						markingFailtype_0 = MarkingFailtype.None;
						break;
					case IntersectionDetectionHelper.IntersectionResult.Intersection:
						markingFailtype_0 = MarkingFailtype.MarkingShapeInterSectWithHole;
						return false;
					case IntersectionDetectionHelper.IntersectionResult.IsInside:
						markingFailtype_0 = MarkingFailtype.MarkingShapeIsOutOfShape;
						return false;
					}
				}
				break;
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				markingFailtype_0 = MarkingFailtype.MarkingShapeIsBigger;
				return false;
			}
		}
		return result;
	}

	private void method_18(UnitPoint unitPoint_1)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		TextMarkTool textMarkTool = method_19(wPFCamCanvas, unitPoint_1);
		if (textMarkTool == null)
		{
			return;
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		wPFCamCanvas.DeleteTextMarkShape(textMarkTool, bool_12: true);
		foreach (CloseShapeTool textMarkCloseShape in textMarkTool.TextMarkToolParam.TextMarkCloseShapes)
		{
			LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(textMarkCloseShape);
			if (leadPoint != null)
			{
				wPFCamCanvas.ToolPath.Remove(leadPoint);
			}
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		wPFCamCanvas.DoInvalidate();
	}

	private TextMarkTool method_19(WPFCamCanvas wpfcamCanvas_0, UnitPoint unitPoint_1)
	{
		if (wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
		{
			return null;
		}
		foreach (TextMarkTool remanantMarkingText in wpfcamCanvas_0.RemanantMarkingTexts)
		{
			if (remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.IsNullOrEmpty())
			{
				break;
			}
			RectangleHelper.GetBoundingRectangle(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
			RectangleHelper.GetBoundingRectangleLightCached(remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes.ToList());
			foreach (CloseShapeTool textMarkCloseShape in remanantMarkingText.TextMarkToolParam.TextMarkCloseShapes)
			{
				if (textMarkCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => ShapeHelper.smethod_105(idrawObject_0, unitPoint_1, 0.5)))
				{
					return remanantMarkingText;
				}
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static bool smethod_2(RemnantTool remnantTool_0)
	{
		return remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private static void smethod_3(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static void smethod_4(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static void smethod_5(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static void smethod_6(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static WPFCommandHelper.PreparedDataShape smethod_7(CAMShapeTool camshapeTool_0)
	{
		return WPFCommandHelper.PrepareSideData(camshapeTool_0);
	}
}
