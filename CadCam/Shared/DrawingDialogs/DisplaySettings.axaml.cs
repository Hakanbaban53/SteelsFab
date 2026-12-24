using System.Linq;
using Avalonia;
using Avalonia.Controls;
using SteelsCAM.Data.Storage;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class DisplaySettings : UserControl
    {
        public DisplaySettings()
        {
            InitializeComponent();
            RefreshLanguage();
            RenderingMode = SceneRenderingPreference.Read();

            CanvasColorPicker[] pickers = [.. canvasColors.Children.OfType<CanvasColorPicker>()];
            void RefreshColorPreviews()
            {
                foreach (CanvasColorPicker picker in pickers)
                {
                    picker.CanvasBackground = cpBGColor.Color;
                }
            }

            cpBGColor.ColorChanged += (_, _) => RefreshColorPreviews();
            RefreshColorPreviews();
        }

        private void DisplaySizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged)
            {
                return;
            }

            bool narrow = e.NewSize.Width < 640;
            displayOptions.ColumnDefinitions[0].Width = new GridLength(narrow ? 1 : 2, GridUnitType.Star);
            displayOptions.ColumnDefinitions[1].Width = narrow ? new GridLength(0) : GridLength.Star;
            Grid.SetRow(displayValues, narrow ? 1 : 0);
            Grid.SetColumn(displayValues, narrow ? 0 : 1);
            displayValues.Margin = narrow ? new Thickness(0, 8, 0, 0) : new Thickness(10, 0, 0, 0);
            canvasColors.Columns = narrow ? 2 : 4;
        }

        internal SceneRenderingMode RenderingMode
        {
            get => (SceneRenderingMode)cmbRendering3d.SelectedIndex;
            set => cmbRendering3d.SelectedIndex = (int)value;
        }

        internal void RefreshLanguage()
        {
            rendering3dLabel.Text = LocalizedText.Get("Rendering3D.Mode");
            rendering3dRestart.Text = LocalizedText.Get("Rendering3D.Restart");
            int renderingIndex = cmbRendering3d.SelectedIndex;
            cmbRendering3d.ItemsSource = System.Enum.GetValues<SceneRenderingMode>()
                .Select(mode => LocalizedText.Get($"Rendering3D.{mode}")).ToArray();
            cmbRendering3d.SelectedIndex = renderingIndex;

            int rulerIndex = System.Math.Max(0, cmbRulerStyle.SelectedIndex);
            cmbRulerStyle.ItemsSource = new[]
            {
                LocalizedText.Get("Wpf.ucoptiondialog.ThinRuler"),
                LocalizedText.Get("Wpf.ucoptiondialog.ThickRuler")
            };
            cmbRulerStyle.SelectedIndex = rulerIndex;
        }
    }
}
