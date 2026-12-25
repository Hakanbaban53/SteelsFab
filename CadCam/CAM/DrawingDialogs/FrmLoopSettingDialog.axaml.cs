using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmLoopSettingDialog : Window
    {
        private readonly LoopSettingForm form;

        public bool IsOkClicked => form.Accepted;

        public FrmLoopSettingDialog() : this(new LoopSetting())
        {
        }

        public FrmLoopSettingDialog(LoopSetting loopSetting)
            : this(new LoopSettingForm(loopSetting ?? throw new ArgumentNullException(nameof(loopSetting))))
        {
        }

        internal FrmLoopSettingDialog(LoopSettingForm form)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            this.form = form;
            Title = LoopSettingForm.Title;
            Content = form;
            FlowDirection = form.FlowDirection;
            Opened += (_, _) => form.FocusRadius();
            form.Finished += Close;
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
