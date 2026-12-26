using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoSheetMargin(CommonEnums.MarginType marginType0, double oldValue, double newValue) : IUndoRedoBase
    {
        [ProtoMember(1)]
        [LegacyName("_marginType")]
        private CommonEnums.MarginType MarginType { get; set; } = marginType0;

        [ProtoMember(2)]
        [LegacyName("_oldMarginValue")]
        private double OldMarginValue { get; set; } = oldValue;

        [ProtoMember(3)]
        [LegacyName("_newMarginValue")]
        private double NewMarginValue { get; set; } = newValue;

        public static IEnumerable<UndoRedoSheetMargin> Changes(SheetMargins previous, SheetMargins next)
        {
            ArgumentNullException.ThrowIfNull(previous);
            ArgumentNullException.ThrowIfNull(next);
            yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Left, previous.Left, next.Left);
            yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Top, previous.Top, next.Top);
            yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Right, previous.Right, next.Right);
            yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Bottom, previous.Bottom, next.Bottom);
        }

        internal void Apply(SheetMargins margins, bool undo)
        {
            double value = undo ? OldMarginValue : NewMarginValue;
            switch (MarginType)
            {
                case CommonEnums.MarginType.Left: margins.Left = value; break;
                case CommonEnums.MarginType.Top: margins.Top = value; break;
                case CommonEnums.MarginType.Right: margins.Right = value; break;
                case CommonEnums.MarginType.Bottom: margins.Bottom = value; break;
                default:
                    break;
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            return canvas is CamCanvas camCanvas && ApplyMargin(camCanvas, OldMarginValue);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return canvas is CamCanvas camCanvas && ApplyMargin(camCanvas, NewMarginValue);
        }

        private bool ApplyMargin(CamCanvas canvas, double margin)
        {
            Configuration configurationSettings = canvas.ConfigurationSettings;
            if (configurationSettings == null)
            {
                return false;
            }
            switch (MarginType)
            {
                case CommonEnums.MarginType.Left:
                    configurationSettings.SheetLeftMargin = margin;
                    break;
                case CommonEnums.MarginType.Top:
                    configurationSettings.SheetTopMargin = margin;
                    break;
                case CommonEnums.MarginType.Right:
                    configurationSettings.SheetRightMargin = margin;
                    break;
                case CommonEnums.MarginType.Bottom:
                    configurationSettings.SheetBottomMargin = margin;
                    break;
                default:
                    break;
            }
            ManualNesting.SetSheetRectange(canvas);
            return true;
        }
    }
}
