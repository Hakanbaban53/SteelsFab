using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class FrmDetectErrorDialog : Window
    {
        private readonly DetectErrorInput content;

        public bool IsOkClicked => content.IsOkClicked;

        public FrmDetectErrorDialog() : this(new DetectErrorInputParam())
        {
        }

        public FrmDetectErrorDialog(DetectErrorInputParam input)
            : this(new DetectErrorInput(input ?? throw new ArgumentNullException(nameof(input))))
        {
        }

        internal FrmDetectErrorDialog(DetectErrorInput content)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            this.content = content;
            Title = content.Title;
            FlowDirection = content.FlowDirection;
            Content = content;
            content.Finished += Close;
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            content.FocusTolerance();
        }
    }
}
