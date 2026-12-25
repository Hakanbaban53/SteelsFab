using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcConnectPartInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private ConnectPartCommandHelper? ConnectPartCommandHelper
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcConnectPartInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcConnectPartInputDialog(ConnectPartCommandHelper connectPartCommandHelper1) : this()
        {
            ConnectPartCommandHelper = connectPartCommandHelper1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbConnectionWidth.Name == controlName)
            {
                propertyName = tbConnectionWidth.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "ConnectWidthDesc");
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = ConnectPartCommandHelper;
            FocusControl(txtConnectionWidth);
        }
    }
}
