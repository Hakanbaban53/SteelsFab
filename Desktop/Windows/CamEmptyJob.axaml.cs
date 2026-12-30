using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>Covers the CAM canvas while no job is open and offers the ways to start one.</summary>
    internal partial class CamEmptyJob : UserControl
    {
        public CamEmptyJob()
        {
            InitializeComponent();
            // A phone on its side has room for one row of buttons only.
            SizeChanged += (_, args) =>
            {
                bool shallow = args.NewSize.Height < 320 && args.NewSize.Width >= 480;
                Icon.IsVisible = Hint.IsVisible = !shallow;
                Actions.Columns = shallow ? 3 : 1;
            };
        }

        internal void RefreshResources()
        {
            DialogHelper.ApplyThemeResources(this);
            DialogHelper.ApplyLocalizedResources(this, "mainwindow");
            Title.Text = LocalizedText.GetRequired("Cam.NoJob");
            Hint.Text = LocalizedText.GetRequired("Cam.NoJobHint");
        }
    }
}
