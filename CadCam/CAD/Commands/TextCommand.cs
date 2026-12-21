using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam.Command
{
    public class TextCommand : BaseCommand
    {
        public enum TextToolsCommandType
        {
            TextToVectorTool,
            TextTool,
            VectorTextTool
        }

        private bool editingSettings;

        [field: CompilerGenerated]
        public TextToolsCommandType CommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private object InputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public TextCommand(TextToolsCommandType textToolsCommandType1)
        {
            CommandType = textToolsCommandType1;
            CaptureSnapPoint = true;
        }

        public TextCommand(TextToolsCommandType textToolsCommandType1, TextTool textTool1)
            : this(textToolsCommandType1)
        {
        }

        public override async void Execute()
        {
            if (editingSettings)
            {
                return;
            }

            editingSettings = true;
            try
            {
                await StartText().ConfigureAwait(false);
            }
            finally
            {
                editingSettings = false;
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CommandType is TextToolsCommandType.TextTool or TextToolsCommandType.TextToVectorTool)
            {
                method_2(mousePoint, commandSenderType);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CommandType is TextToolsCommandType.TextTool or TextToolsCommandType.TextToVectorTool)
            {
                method_2(mousePoint, commandSenderType);
            }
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
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_START_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private void method_2(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (editingSettings || CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }

            switch (commandSenderType_0)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    if (CurrentCanvas.NewDrawingObject == null && InputParam is TextToolInputData textToolInputData)
                    {
                        textToolInputData.Font = new CadFont(textToolInputData.FontFamily, (float)textToolInputData.FontSize, textToolInputData.FontStyle);
                        unitPoint_1 = new UnitPoint(unitPoint_1.XWhole, unitPoint_1.YWhole + textToolInputData.FontSize);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Text, new TextParameter(unitPoint_1, textToolInputData.Text.Trim(), 0.0, textToolInputData.SkewAngle, textToolInputData.Font, textToolInputData.FontStyle, textToolInputData.FontSize, textToolInputData.TextWidth, 0.0));
                        if (CommandType == TextToolsCommandType.TextToVectorTool)
                        {
                            CurrentCanvas.DataModel.AddObjectToSelectedList(CurrentCanvas.NewDrawingObject);
                            TextToVectorCommand textToVectorCommand = new()
                            {
                                SkewAngle = textToolInputData.SkewAngle,
                                TextSize = new Avalonia.Size(textToolInputData.TextWidth, textToolInputData.FontSize)
                            };
                            CurrentCanvas.SetCommand(textToVectorCommand);
                            textToVectorCommand.Execute();
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                        }
                        else
                        {
                            CurrentCanvas.NewDrawingObject.IsSelected = false;
                            CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, CurrentCanvas.NewDrawingObject);
                            CurrentCanvas.NewDrawingObject = null;
                            CurrentCanvas.DoInvalidate();
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                        }
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    CurrentCanvas.DoInvalidate();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
        }

        private void method_3()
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

        private async Task StartText()
        {
            if (CurrentCanvas.DataModel.SelectedObjects.Count() == 1 && CurrentCanvas.DataModel.SelectedObjects.First() is TextTool)
            {
                await EditSelectedText().ConfigureAwait(false);
                if (CurrentCanvas.CurrentCommand == this)
                {
                    CurrentCanvas.SetCommand(new SelectCommand());
                }

                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            _ = CommandType;
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            method_5();
            if (!await EditTextSettings(InputParam).ConfigureAwait(false))
            {
                return;
            }
            if (CommandType != TextToolsCommandType.VectorTextTool && (InputParam as TextToolInputData).IsVector)
            {
                CommandType = TextToolsCommandType.VectorTextTool;
            }
            if (CommandType == TextToolsCommandType.VectorTextTool)
            {
                TextToolInputData? textToolInputData_ = InputParam as TextToolInputData;
                VectorTextParam vectorTextParam = method_8(textToolInputData_);
                if (vectorTextParam != null)
                {
                    CurrentCanvas.SetCommand(new VectorTextCommand(vectorTextParam));
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    return;
                }
            }
            method_3();
        }

        private void method_5()
        {
            switch (CommandType)
            {
                case TextToolsCommandType.TextToVectorTool:
                    InputParam ??= new TextToolInputData();
                    break;
                case TextToolsCommandType.TextTool:
                    InputParam ??= new TextToolInputData();
                    break;
                case TextToolsCommandType.VectorTextTool:
                    InputParam ??= new TextToolInputData
                    {
                        IsVector = true
                    };
                    break;
                default:
                    break;
            }
        }

        private async Task<bool> EditTextSettings(object input)
        {
            bool accepted = await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.TextSettings, input).ConfigureAwait(false);
            if (CurrentCanvas.CurrentCommand != this)
            {
                return false;
            }

            if (!accepted)
            {
                CurrentCanvas.SetCommand(new SelectCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Select);
                return false;
            }
            InputParam = input;
            method_9(InputParam);
            return true;
        }

        private async Task EditSelectedText()
        {
            TextTool? textTool = CurrentCanvas.DataModel.SelectedObjects.First() as TextTool;
            IShapeParameter oldShapeParam = textTool.TextParam.CloneParameter();
            TextToolInputData? textToolInputData = new()
            {
                Font = textTool.TextParam.TextFont,
                FontFamily = textTool.TextParam.TextFont.FamilyName,
                FontSize = textTool.TextParam.FontSize,
                TextWidth = textTool.TextParam.TextWidth,
                FontStyle = textTool.TextParam.FontStyle,
                Text = textTool.TextParam.Text,
                SkewAngle = textTool.TextParam.ObliqueAngle
            };
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            if (!await EditTextSettings(textToolInputData).ConfigureAwait(false))
            {
                return;
            }
            if (CommandType != TextToolsCommandType.VectorTextTool && (InputParam as TextToolInputData).IsVector)
            {
                CommandType = TextToolsCommandType.VectorTextTool;
            }
            if (CommandType == TextToolsCommandType.TextTool)
            {
                textToolInputData = InputParam as TextToolInputData;
                textTool.TextParam.ObliqueAngle = textToolInputData.SkewAngle;
                textTool.TextParam.TextFont = textToolInputData.Font;
                textTool.TextParam.FontSize = textToolInputData.FontSize;
                textTool.TextParam.TextWidth = textToolInputData.TextWidth;
                if (textToolInputData.TextWidth <= 0.0)
                {
                    textTool.TextParam.XScaleFactor = 1.0;
                }
                textTool.TextParam.FontStyle = textToolInputData.FontStyle;
                textTool.TextParam.Text = textToolInputData.Text;
                textTool.UpdateInRTree();
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPropertyEdit(textTool.Id, oldShapeParam, textTool.ShapeParam));
                CurrentCanvas.DoInvalidate();
            }
            else if (CommandType == TextToolsCommandType.VectorTextTool)
            {
                TextToolInputData? textToolInputData_ = InputParam as TextToolInputData;
                VectorTextParam vectorTextParam = method_8(textToolInputData_);
                if (vectorTextParam != null)
                {
                    UnitPoint unitPoint_ = new(textTool.GetBoundingRect().Location);
                    CurrentCanvas.DataModel.DeleteObject(textTool);
                    CurrentCanvas.DataModel.RemoveSelectedObjects();
                    VectorTextCommand vectorTextCommand = new(vectorTextParam, unitPoint_);
                    CurrentCanvas.SetCommand(vectorTextCommand);
                    vectorTextCommand.Execute();
                }
            }
            else if (CommandType == TextToolsCommandType.TextToVectorTool)
            {
                textToolInputData = InputParam as TextToolInputData;
                textTool.TextParam.TextFont = textToolInputData.Font;
                textTool.TextParam.FontSize = textToolInputData.FontSize;
                textTool.TextParam.FontStyle = textToolInputData.FontStyle;
                textTool.TextParam.Text = textToolInputData.Text;
                TextToVectorCommand textToVectorCommand = new();
                CurrentCanvas.SetCommand(textToVectorCommand);
                textToVectorCommand.Execute();
            }
        }

        private static VectorTextParam? method_8(TextToolInputData textToolInputData_0)
        {
            if (textToolInputData_0 == null)
            {
                return null;
            }
            VectorTextParam vectorTextParam = new()
            {
                FontAngle = textToolInputData_0.FontAngle,
                FontHeight = textToolInputData_0.FontSize,
                SkewAngle = textToolInputData_0.SkewAngle,
                Text = textToolInputData_0.Text,
                TextWidth = textToolInputData_0.TextWidth,
                Units = textToolInputData_0.Units,
                VectorTextType = textToolInputData_0.VectorTextType
            };
            return vectorTextParam;
        }

        private static void method_9(object object_1)
        {
            if (object_1 != null && object_1 is TextToolInputData textToolInputData && TextHelper.IsStyleAvailable(textToolInputData.FontFamily, CadFontStyle.Regular))
            {
                CadFont font = new(textToolInputData.FontFamily, 10f);
                textToolInputData.Font = font;
            }
        }
    }
}
