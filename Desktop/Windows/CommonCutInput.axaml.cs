using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal partial class CommonCutInput : Window
    {
        public CommonCutInput() : this(new CommonCutSelection())
        {
        }

        internal CommonCutInput(CommonCutSelection content)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "commoncutinput");
            FlowDirection = content.FlowDirection;
            Content = content;
            content.Finished += Close;
        }
    }
}
