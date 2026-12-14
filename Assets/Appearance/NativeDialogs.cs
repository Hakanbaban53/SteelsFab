using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SteelsCAM.Appearance;

internal static class NativeDialogs
{
    [Flags]
    internal enum CommonButtons : uint
    {
        Ok = 1,
        Yes = 2,
        No = 4,
        Cancel = 8,
        Retry = 16
    }

    [Flags]
    private enum DialogFlags : uint
    {
        UseIconHandle = 0x0002,
        AllowCancel = 0x0008,
        CenterOnOwner = 0x1000,
        RightToLeft = 0x2000
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
    private struct TaskDialogConfig
    {
        internal int Size;
        internal IntPtr Owner;
        internal IntPtr Instance;
        internal DialogFlags Flags;
        internal CommonButtons Buttons;
        internal string Title;
        internal IntPtr Icon;
        internal string Instruction;
        internal string Content;
        internal uint CustomButtonCount;
        internal IntPtr CustomButtons;
        internal int DefaultButton;
        internal uint RadioButtonCount;
        internal IntPtr RadioButtons;
        internal int DefaultRadioButton;
        internal string Verification;
        internal string ExpandedInformation;
        internal string ExpandedLabel;
        internal string CollapsedLabel;
        internal IntPtr FooterIcon;
        internal string Footer;
        internal IntPtr Callback;
        internal IntPtr CallbackData;
        internal uint Width;
    }

    private sealed class DialogOwner : IWin32Window
    {
        internal DialogOwner(IntPtr handle) => Handle = handle;
        public IntPtr Handle { get; }
    }

    internal static DialogResult Show(IntPtr owner, string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
    {
        if (TryShow(owner, message, caption, buttons, icon, null, out var result, out _))
        {
            return result;
        }

        var options = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft
            ? MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
            : 0;
        return MessageBox.Show(owner == IntPtr.Zero ? null : new DialogOwner(owner),
            message, caption, buttons, icon, MessageBoxDefaultButton.Button1, options);
    }

    internal static bool TryShow(IntPtr owner, string message, string caption, MessageBoxButtons buttons,
        MessageBoxIcon icon, string verification, out DialogResult result, out bool verified)
    {
        result = DialogResult.None;
        verified = false;
        var common = GetButtons(buttons);
        if (common == 0)
        {
            return false;
        }

        var config = new TaskDialogConfig
        {
            Size = Marshal.SizeOf<TaskDialogConfig>(),
            Owner = owner,
            Flags = owner == IntPtr.Zero ? 0 : DialogFlags.CenterOnOwner,
            Buttons = common,
            Title = caption,
            Content = message,
            Verification = verification,
            Icon = GetIcon(icon)
        };
        if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
        {
            config.Flags |= DialogFlags.RightToLeft;
        }
        if (buttons == MessageBoxButtons.OK)
        {
            config.Flags |= DialogFlags.AllowCancel;
        }
        if (icon == MessageBoxIcon.Question)
        {
            config.Flags |= DialogFlags.UseIconHandle;
            config.Icon = SystemIcons.Question.Handle;
        }

        try
        {
            if (TaskDialogIndirect(ref config, out int button, IntPtr.Zero, out verified) != 0)
            {
                return false;
            }
            result = buttons == MessageBoxButtons.OK && button == (int)DialogResult.Cancel
                ? DialogResult.OK
                : (DialogResult)button;
            return true;
        }
        catch (EntryPointNotFoundException)
        {
            // Hosts without common controls v6 still have the native Win32 message box.
            return false;
        }
    }

    internal static CommonButtons GetButtons(MessageBoxButtons buttons) => buttons switch
    {
        MessageBoxButtons.OK => CommonButtons.Ok,
        MessageBoxButtons.OKCancel => CommonButtons.Ok | CommonButtons.Cancel,
        MessageBoxButtons.YesNo => CommonButtons.Yes | CommonButtons.No,
        MessageBoxButtons.YesNoCancel => CommonButtons.Yes | CommonButtons.No | CommonButtons.Cancel,
        MessageBoxButtons.RetryCancel => CommonButtons.Retry | CommonButtons.Cancel,
        _ => 0
    };

    private static IntPtr GetIcon(MessageBoxIcon icon) => icon switch
    {
        MessageBoxIcon.Warning => new IntPtr(0xffff),
        MessageBoxIcon.Error => new IntPtr(0xfffe),
        MessageBoxIcon.Information => new IntPtr(0xfffd),
        _ => IntPtr.Zero
    };

    [DllImport("comctl32.dll", ExactSpelling = true)]
    private static extern int TaskDialogIndirect(ref TaskDialogConfig config, out int button, IntPtr radioButton,
        [MarshalAs(UnmanagedType.Bool)] out bool verified);

    [DllImport("user32.dll", ExactSpelling = true)]
    internal static extern IntPtr GetActiveWindow();
}
