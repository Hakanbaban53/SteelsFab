using System;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class FrmDetectErrorDialog : Window
    {
        private readonly DetectErrorInput content;
        private readonly DetectErrorInputParam input;

        public bool IsOkClicked => content.IsOkClicked;

        public FrmDetectErrorDialog() : this(new DetectErrorInputParam())
        {
        }

        public FrmDetectErrorDialog(DetectErrorInputParam input) : this(new DetectErrorInput(input), input)
        {
        }

        internal FrmDetectErrorDialog(DetectErrorInput content, DetectErrorInputParam input)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            this.content = content;
            this.input = input;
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
