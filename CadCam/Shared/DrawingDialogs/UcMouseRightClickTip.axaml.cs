using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcMouseRightClickTip : Window
    {
        public UcMouseRightClickTip()
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "ucmouserightclicktip");
        }

        public UcMouseRightClickTip(CommonCanvas canvas) : this()
        {
            Closed += (_, _) => SavePreference(canvas);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SavePreference(CommonCanvas canvas)
        {
            Configuration configuration = canvas.ConfigurationSettings;
            bool showTip = chkDontShow.IsChecked != true;
            if (canvas is CamCanvas)
            {
                if (configuration.CAMMouseRightClickTipShow == showTip)
                {
                    return;
                }
                configuration.CAMMouseRightClickTipShow = showTip;
            }
            else
            {
                if (configuration.CADMouseRightClickTipShow == showTip)
                {
                    return;
                }
                configuration.CADMouseRightClickTipShow = showTip;
            }
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
        }
    }
}
