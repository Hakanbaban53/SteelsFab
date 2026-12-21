using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcTextToolsInputDialog : PropertyDialogPanel
    {
        private readonly TextToolInputData input;

        public UcTextToolsInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcTextToolsInputDialog(TextToolInputData input) : this()
        {
            this.input = input;
            cbVectorType.ItemsSource = Enum.GetValues<VectorTextParam.VectorType>();
            cbTextStyle.ItemsSource = Enum.GetValues<CadFontStyle>();
            ArgumentNullException.ThrowIfNull(input);
            cbFontFamily.ItemsSource = TextHelper.SystemFontNames(input.FontFamily);
            cbFontFamily.SelectedItem = input.FontFamily;
            cbFontFamily.SelectionChanged += FontFamily_SelectionChanged;
            DataContext = input;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(txtText);
        }

        internal void SetShortLayout(bool shortLayout)
        {
            Classes.Set("short", shortLayout);
            DockPanel.SetDock(textLabel, shortLayout ? Dock.Right : Dock.Top);
        }

        private void UpdateTouchColumns(object sender, SizeChangedEventArgs e)
        {
            if (Classes.Contains("touch"))
            {
                textDimensions.Columns = e.NewSize.Width < 380 ? 2 : 3;
            }
        }

        private void FontFamily_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (cbFontFamily.SelectedItem is string name && name != input.FontFamily)
            {
                input.FontFamily = name;
            }
        }

        private void btnPickLocation_Click(object sender, RoutedEventArgs e)
        {
            input.IsPickLocationPoint = true;
            if (!AcceptDialog())
            {
                input.IsPickLocationPoint = false;
            }
        }
    }
}
