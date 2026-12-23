using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcConnectPartInputDialog : PropertyDialogPanel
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
