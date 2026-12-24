using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;
using ApplyMode = SteelsCAM.CadCam.Shared.Core.CommonEnums.ApplyOperationMode;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmPartsSelectionDialog : Window
    {
        private readonly PartScopeSelection form;

        public ApplyMode ApplyOperationMode
        {
            get => form.Selection;
            set => form.Selection = value;
        }

        public bool Applied => form.Applied;

        public FrmPartsSelectionDialog() : this(ApplyMode.OnlyCurrentPart)
        {
        }

        public FrmPartsSelectionDialog(ApplyMode mode) : this(new PartScopeSelection(mode))
        {
        }

        internal FrmPartsSelectionDialog(PartScopeSelection form)
        {
            InitializeComponent();
            this.form = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            Content = form;
            DialogHelper.ApplyDialogResources(this);
            form.Finished += Close;
            Opened += (_, _) => form.FocusSelection();
            Closed += (_, _) => form.Finished -= Close;
        }
    }
}
