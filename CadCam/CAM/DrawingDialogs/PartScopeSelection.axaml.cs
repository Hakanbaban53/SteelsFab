using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using ApplyMode = SteelsFab.CadCam.Shared.Core.CommonEnums.ApplyOperationMode;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class PartScopeSelection : UserControl
    {
        private bool finished;

        internal string? Title => Resources["Title"] as string;
        internal bool Applied { get; private set; }
        internal ApplyMode Result => Applied ? Selection : ApplyMode.Cancel;
        internal event Action? Finished;

        internal ApplyMode Selection
        {
            get => rbtnApplyForSamePositionParts.IsChecked == true ? ApplyMode.SamePositionParts
                : rbtnApplyForAllIdenticalParts.IsChecked == true ? ApplyMode.AllIdenticalParts : ApplyMode.OnlyCurrentPart;
            set => GetOption(value).IsChecked = true;
        }

        internal PartScopeSelection(ApplyMode mode, bool showLeadPreviews = true)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmpartsselectiondialog");
            AddHandler(KeyDownEvent, ScopeKeyDown, RoutingStrategies.Tunnel);
            // The options sit in separate rows. A group of their own keeps two open pickers from sharing a selection.
            string group = Guid.NewGuid().ToString();
            rbtnApplyForThisPartOnly.GroupName = rbtnApplyForSamePositionParts.GroupName = rbtnApplyForAllIdenticalParts.GroupName = group;
            Selection = mode;
            if (showLeadPreviews)
            {
                option1.Child = new PartScopePreview(ApplyMode.OnlyCurrentPart);
                option2.Child = new PartScopePreview(ApplyMode.SamePositionParts);
                option3.Child = new PartScopePreview(ApplyMode.AllIdenticalParts);
            }
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            foreach (RadioButton option in new[] { rbtnApplyForThisPartOnly, rbtnApplyForSamePositionParts, rbtnApplyForAllIdenticalParts })
            {
                option.Classes.Add("radio-card");
                Grid? row = (Grid?)option.Parent;
                Control label = (Control?)option.Content ?? throw new UnreachableException("Content has no value.");
                Control preview = (row ?? throw new UnreachableException("row has no value.")).Children[1];
                option.Content = null;
                _ = row.Children.Remove(preview);
                row.ColumnDefinitions.Clear();
                option.Content = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("*,1.35*"),
                    ColumnSpacing = 6,
                    Children = { label, preview }
                };
            }
        }

        internal void SetBevelPreviews(BevelScopePreview.Operation operation)
        {
            option1.Child = new BevelScopePreview(operation, ApplyMode.OnlyCurrentPart);
            option2.Child = new BevelScopePreview(operation, ApplyMode.SamePositionParts);
            option3.Child = new BevelScopePreview(operation, ApplyMode.AllIdenticalParts);
        }

        internal void FocusSelection()
        {
            _ = GetOption(Selection).Focus();
        }

        private RadioButton GetOption(ApplyMode mode)
        {
            return mode switch
            {
                ApplyMode.SamePositionParts => rbtnApplyForSamePositionParts,
                ApplyMode.AllIdenticalParts => rbtnApplyForAllIdenticalParts,
                ApplyMode.Cancel or ApplyMode.OnlyCurrentPart or _ => rbtnApplyForThisPartOnly
            };
        }

        private void Apply(object sender, RoutedEventArgs e)
        {
            Finish(apply: true);
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            Finish(apply: false);
        }

        private void Finish(bool apply)
        {
            if (finished)
            {
                return;
            }

            finished = true;
            Applied = apply;
            Finished?.Invoke();
        }

        private void ScopeKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key is not (Key.Enter or Key.Escape))
            {
                return;
            }

            e.Handled = true;
            Finish(e.Key == Key.Enter && !btnCancel.IsKeyboardFocusWithin);
        }
    }
}
