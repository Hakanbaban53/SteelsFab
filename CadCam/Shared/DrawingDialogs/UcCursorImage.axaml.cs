using SteelsCAM.CadCam.Shared.Core;
using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal sealed partial class UcCursorImage : UserControl
    {
        private static readonly Lazy<Bitmap> Crosshair = new(() => LoadCursorImage("crosshair84x84.png"));
        private static readonly Lazy<Bitmap> ArrowWithSquare = new(() => LoadCursorImage("selection-arrow.png"));
        private static readonly Lazy<Bitmap> DefaultArrow = new(() => LoadCursorImage("DefaultArrow32x32.png"));
        private bool isCam;

        public UcCursorImage()
        {
            InitializeComponent();
        }

        internal bool IsCam
        {
            get => isCam;
            set
            {
                isCam = value;
                if (value)
                {
                    SetCursorImage(CommonEnums.CursorType.DefaultArrow);
                }
            }
        }

        internal Point Hotspot { get; private set; }

        internal void SetToolTip(string text)
        {
            toolTipText.Text = text?.Trim();
            labelToolTip.IsVisible = !string.IsNullOrEmpty(text);
        }

        internal void SetCursorImage(CommonEnums.CursorType type)
        {
            switch (type)
            {
                case CommonEnums.CursorType.DefaultArrow:
                    SetImage(DefaultArrow.Value, 32, default, new Thickness(-18, 0, 0, IsCam ? 10 : -10));
                    break;
                case CommonEnums.CursorType.ArrowWithSquare:
                    SetImage(ArrowWithSquare.Value, 32, new Point(4, 4),
                        IsCam ? new Thickness(-14, 0, 0, -12) : new Thickness(-10, 22, 0, 0));
                    break;
                case CommonEnums.CursorType.Crosshair:
                    SetImage(Crosshair.Value, 84, new Point(42, 42), new Thickness(-34, 0, 0, 8));
                    break;
                case CommonEnums.CursorType.None:
                case CommonEnums.CursorType.Move:
                case CommonEnums.CursorType.Rotate:
                case CommonEnums.CursorType.HourGlass:
                case CommonEnums.CursorType.Blank:
                case CommonEnums.CursorType.Hand:
                default:
                    break;
            }
        }

        private void SetImage(Bitmap bitmap, double size, Point hotspot, Thickness tipMargin)
        {
            cursorImage.Source = bitmap;
            cursorImage.Width = cursorImage.Height = size;
            Hotspot = hotspot;
            labelToolTip.Margin = tipMargin;
        }

        private static Bitmap LoadCursorImage(string file)
        {
            using Stream stream = AssetLoader.Open(new Uri($"avares://SteelsCAM.CadCam/Cursors/{file}"));
            return new Bitmap(stream);
        }
    }
}
