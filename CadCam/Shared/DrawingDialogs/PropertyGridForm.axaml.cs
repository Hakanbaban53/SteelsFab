using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.Localization;
using PropertyType = SteelsFab.CadCam.Shared.Core.CommonEnums.PropertyGridUserControlType;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class PropertyGridForm : UserControl
    {
        internal string Title { get; }
        internal bool Accepted { get; private set; }
        internal event Action? Finished;

        internal PropertyGridForm(PropertyType type, object input, bool useApplyButton)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmpropertygriddialog");
            Title = DialogHelper.FindLocalizedResource(this, type.ToString()) ?? string.Empty;

            PropertyDialogPanel? panel = type switch
            {
                PropertyType.TextSettings => new UcTextToolsInputDialog((TextToolInputData)input),
                PropertyType.SheetMargins => new UcSheetMarginsInputDialog((SheetMargins)input),
                PropertyType.SheetSize => new UcSheetSizeInputDialog((NewSheetSize)input),
                PropertyType.OffsetCAD => new UcOffsetInputDialog((OffsetShapeCadParam)input),
                PropertyType.SaveNesting => new UcSaveNestingInputDialog((SheetFileName)input),
                PropertyType.RotateWithAngle => new UcRotateByAngleInputDialog((Rotation)input),
                PropertyType.ConnectPartManually => new UcConnectPartInputDialog((ConnectPartCommandHelper)input),
                PropertyType.ReduceNodes => new UcReduceNodesInputDialog((ReduceNodesInputParam)input),
                PropertyType.ConvertToArcs => new UcConvertToArcsInputDialog((ConvertToArcsInputParam)input),
                PropertyType.LeadLength => new UcLeadLengthInputDialog((LeadLengthInputParam)input),
                PropertyType.MoveOrigin => new UcMoveOriginInputDialog((OriginDetails)input),
                PropertyType.Chamfer => new UcChamferInputDialog((DistanceInputParam)input),
                PropertyType.StepLine => new UcStepLineInputDialog((DistanceInputParam)input),
                PropertyType.RoundCorner => new UcRoundedCornerInputDialog((DistanceInputParam)input),
                PropertyType.PipeSheetMargins => new UcPipeMarginInputDialog((SheetMargins)input),
                PropertyType.PipeSheetSize => new UcPipeSizeInputDialog((NewSheetSize)input),
                _ => null
            };
            controlContainer.Content = panel;
            btnOk.IsVisible = btnOk.IsDefault = !useApplyButton;
            btnApply.IsVisible = btnApply.IsDefault = useApplyButton;
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            if (controlContainer.Content is Control panel)
            {
                panel.MinWidth = 0;
                panel.Classes.Add("touch");
            }
            validationMessage.Text = LocalizedText.Get("Messages.INVALID_PROPERTY_VALUE_MESSAGE");
            AddHandler(TextBox.TextChangedEvent, (_, _) => validationMessage.IsVisible = false);
            Loaded += ConfigureKeyboards;
        }

        internal void SetSideActions(bool shortWide)
        {
            if (controlContainer.Content is not UcTextToolsInputDialog textSettings ||
                Classes.Contains("side-actions") == shortWide)
            {
                return;
            }

            Classes.Set("side-actions", shortWide);
            DockPanel.SetDock(actionFooter, shortWide ? Dock.Right : Dock.Bottom);
            actions.VerticalAlignment = shortWide ? VerticalAlignment.Center : VerticalAlignment.Stretch;
            textSettings.SetShortLayout(shortWide);
            if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox field &&
                this.IsVisualAncestorOf(field))
            {
                Dispatcher.UIThread.Post(field.BringIntoView, DispatcherPriority.Loaded);
            }
        }

        private void ConfigureKeyboards(object? sender, RoutedEventArgs e)
        {
            Loaded -= ConfigureKeyboards;
            foreach (PropertyInputBox editor in controlContainer.GetVisualDescendants().OfType<PropertyInputBox>())
            {
                if (editor.Rule != PropertyInputRule.RequiredText)
                {
                    TextInputOptions.SetContentType(editor, TextInputContentType.Number);
                }
            }
        }

        internal void SetDescription(string? name, string? description)
        {
            helpName.Text = name;
            helpDescription.Text = description;
            propertyHelp.IsVisible = !string.IsNullOrEmpty(description);
        }

        internal bool Accept()
        {
            if (Accepted)
            {
                return false;
            }

            foreach (PropertyInputBox editor in controlContainer.GetVisualDescendants().OfType<PropertyInputBox>())
            {
                if (editor.IsEffectivelyVisible && editor.IsEffectivelyEnabled && !editor.IsReadOnly && !editor.TryCommit())
                {
                    DialogHelper.ReportInvalidNumber(editor);
                    validationMessage.IsVisible = Classes.Contains("touch");
                    return false;
                }
            }

            Accepted = true;
            Finished?.Invoke();
            return true;
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            _ = Accept();
        }

        private void OnNoClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }
    }
}
