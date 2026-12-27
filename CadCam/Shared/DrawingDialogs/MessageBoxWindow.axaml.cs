using System;
using Avalonia.Controls;
using Buttons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using IconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using Result = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class MessageBoxWindow : Window
    {
        private readonly DialogMessage message;

        internal Result Outcome { get; private set; }

        public MessageBoxWindow() : this(string.Empty, string.Empty, Buttons.Ok, IconKind.None)
        {
        }

        internal MessageBoxWindow(string? text, string caption, Buttons buttons, IconKind icon, string? verification = null,
            bool noIsCancel = false) : this(new DialogMessage(text, buttons, icon, verification, noIsCancel), caption)
        {
        }

        internal MessageBoxWindow(DialogMessage message, string? caption)
        {
            InitializeComponent();
            Title = caption;
            this.message = message;
            Content = message;
            FlowDirection = message.FlowDirection;
            message.Finished += Close;
        }

        internal void SetChoiceLabels(string primary, string secondary)
        {
            message.SetChoiceLabels(primary, secondary);
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            message.FocusPrimaryAction();
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            if (message.Outcome == Result.None && message.RequireChoice && !e.IsProgrammatic &&
                e.CloseReason is WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
            if (!e.Cancel)
            {
                Outcome = message.Outcome == Result.None ? message.CloseResult : message.Outcome;
            }
        }
    }
}
