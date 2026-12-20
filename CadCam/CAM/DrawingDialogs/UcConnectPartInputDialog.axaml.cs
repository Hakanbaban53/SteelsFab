using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcConnectPartInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private ConnectPartCommandHelper connectPartCommandHelper_0;

        private ConnectPartCommandHelper _ConnectPartCommandHelper
        {
            [CompilerGenerated]
            get
            {
                return connectPartCommandHelper_0;
            }
            [CompilerGenerated]
            set
            {
                connectPartCommandHelper_0 = value;
            }
        }

        public UcConnectPartInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcConnectPartInputDialog(ConnectPartCommandHelper connectPartCommandHelper_1) : this()
        {
            _ConnectPartCommandHelper = connectPartCommandHelper_1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = string.Empty;
            if (tbConnectionWidth.Name == controlName)
            {
                propertyName = tbConnectionWidth.Text;
                propertyDescription = Resources["ConnectWidthDesc"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _ConnectPartCommandHelper;
            FocusControl(txtConnectionWidth);
        }
    }
}
