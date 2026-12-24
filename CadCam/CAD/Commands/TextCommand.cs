using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class TextCommand : BaseCommand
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
        private TextToolInputData? InputParam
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

        public override async void Execute()
        {
            await OpenSettingsAsync().ConfigureAwait(true);
        }

        internal async Task OpenSettingsAsync()
        {
            if (editingSettings)
            {
                return;
            }

            editingSettings = true;
            try
            {
                await StartText().ConfigureAwait(true);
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
                Method2(mousePoint, commandSenderType);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CommandType is TextToolsCommandType.TextTool or TextToolsCommandType.TextToVectorTool)
            {
                Method2(mousePoint, commandSenderType);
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

        private void Method2(UnitPoint unitPoint_1, CommandEnums.CommandSenderType commandSenderType_0)
        {
            if (editingSettings || CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }

            switch (commandSenderType_0)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    if (CurrentCanvas.NewDrawingObject == null && InputParam is { } textToolInputData)
                    {
                        textToolInputData.Font = new CadFont(textToolInputData.FontFamily, (float)textToolInputData.FontSize, textToolInputData.FontStyle);
                        unitPoint_1 = new UnitPoint(unitPoint_1.XWhole, unitPoint_1.YWhole + textToolInputData.FontSize);
                        CurrentCanvas.NewDrawingObject = ShapeFactory.CreateShape(CommonEnums.EShape.Text, new TextParameter(unitPoint_1, (textToolInputData.Text ?? throw new UnreachableException("Text has no value.")).Trim(), 0.0, textToolInputData.SkewAngle, textToolInputData.Font, textToolInputData.FontStyle, textToolInputData.FontSize, textToolInputData.TextWidth, 0.0));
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

        private void Method3()
        {
            if (InputParam is { } textToolInputData && !string.IsNullOrEmpty(textToolInputData.Text))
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
            if (CurrentCanvas.DataModel.SelectedObjects.Count() == 1 && CurrentCanvas.DataModel.SelectedObjects.First() is TextTool selected)
            {
                await EditSelectedText(selected).ConfigureAwait(true);
                if (CurrentCanvas.CurrentCommand == this)
                {
                    CurrentCanvas.SetCommand(new SelectCommand());
                }

                return;
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            TextToolInputData input = InputParam ??= new TextToolInputData
            {
                IsVector = CommandType == TextToolsCommandType.VectorTextTool
            };
            if (!await EditTextSettings(input).ConfigureAwait(true))
            {
                return;
            }
            if (input.IsVector)
            {
                CommandType = TextToolsCommandType.VectorTextTool;
            }
            if (CommandType == TextToolsCommandType.VectorTextTool)
            {
                CurrentCanvas.SetCommand(new VectorTextCommand(CreateVectorTextParam(input)));
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            Method3();
        }

        private async Task<bool> EditTextSettings(TextToolInputData input)
        {
            bool accepted = await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.TextSettings, input).ConfigureAwait(true);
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
            if (TextHelper.IsStyleAvailable(input.FontFamily, CadFontStyle.Regular))
            {
                input.Font = new CadFont(input.FontFamily, 10f);
            }
            return true;
        }

        private async Task EditSelectedText(TextTool textTool)
        {
            IShapeParameter oldShapeParam = textTool.TextParam.CloneParameter();
            TextToolInputData textToolInputData = new()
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
            if (!await EditTextSettings(textToolInputData).ConfigureAwait(true))
            {
                return;
            }
            if (textToolInputData.IsVector)
            {
                CommandType = TextToolsCommandType.VectorTextTool;
            }
            if (CommandType == TextToolsCommandType.TextTool)
            {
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
                UnitPoint location = new(textTool.GetBoundingRect().Location);
                CurrentCanvas.DataModel.DeleteObject(textTool);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                VectorTextCommand vectorTextCommand = new(CreateVectorTextParam(textToolInputData), location);
                CurrentCanvas.SetCommand(vectorTextCommand);
                vectorTextCommand.Execute();
            }
            else if (CommandType == TextToolsCommandType.TextToVectorTool)
            {
                textTool.TextParam.TextFont = textToolInputData.Font;
                textTool.TextParam.FontSize = textToolInputData.FontSize;
                textTool.TextParam.FontStyle = textToolInputData.FontStyle;
                textTool.TextParam.Text = textToolInputData.Text;
                TextToVectorCommand textToVectorCommand = new();
                CurrentCanvas.SetCommand(textToVectorCommand);
                textToVectorCommand.Execute();
            }
        }

        private static VectorTextParam CreateVectorTextParam(TextToolInputData input)
        {
            return new VectorTextParam
            {
                FontAngle = input.FontAngle,
                FontHeight = input.FontSize,
                SkewAngle = input.SkewAngle,
                Text = input.Text,
                TextWidth = input.TextWidth,
                Units = input.Units,
                VectorTextType = input.VectorTextType
            };
        }
    }
}
