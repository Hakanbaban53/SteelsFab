using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json.Serialization;

namespace SteelsFab.CadCam.CAM.Sheets
{
    /// <summary>The versioned stock file contract.</summary>
    public sealed class StockFile
    {
        /// <summary>File format version.</summary>
        [JsonRequired]
        public required int Version { get; set; }

        /// <summary>The stored sheets.</summary>
        [JsonRequired]
        public required Collection<StockFileSheet> StockSheetInfos { get; init; }

        internal static StockFile From(Collection<StockSheetInfo> sheets)
        {
            StockFile file = new() { Version = 1, StockSheetInfos = [] };
            foreach (StockSheetInfo sheet in sheets)
            {
                file.StockSheetInfos.Add(StockFileSheet.From(sheet));
            }

            return file;
        }
    }

    /// <summary>A stored sheet.</summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$sheet")]
    [JsonDerivedType(typeof(StockFileUsedSheet), "used")]
    public class StockFileSheet
    {
        /// <summary>Sheet number.</summary>
        [JsonRequired]
        public int StockSheetInfoId { get; set; }

        /// <summary>Sheet code.</summary>
        [JsonRequired]
        public string? Code { get; set; }

        /// <summary>Machine number.</summary>
        [JsonRequired]
        public int MachineId { get; set; }

        /// <summary>Machine name.</summary>
        [JsonRequired]
        public string? MachineName { get; set; }

        /// <summary>Material number.</summary>
        [JsonRequired]
        public int MaterialId { get; set; }

        /// <summary>Material name.</summary>
        [JsonRequired]
        public string? MaterialName { get; set; }

        /// <summary>Thickness number.</summary>
        [JsonRequired]
        public int MaterialThicknessId { get; set; }

        /// <summary>Thickness.</summary>
        [JsonRequired]
        public double MaterialThickness { get; set; }

        /// <summary>Height.</summary>
        [JsonRequired]
        public double Height { get; set; }

        /// <summary>Width.</summary>
        [JsonRequired]
        public double Width { get; set; }

        /// <summary>Sheets in stock.</summary>
        [JsonRequired]
        public int Quantity { get; set; } = 1;

        /// <summary>Free text.</summary>
        [JsonRequired]
        public string? UserData { get; set; }

        /// <summary>Whether the sheet is blocked.</summary>
        [JsonRequired]
        public bool IsBlocked { get; set; }

        /// <summary>Price.</summary>
        [JsonRequired]
        public double Cost { get; set; }

        /// <summary>When the sheet was added.</summary>
        [JsonRequired]
        public DateTime Date { get; set; } = DateTime.Now;

        /// <summary>Unit name.</summary>
        [JsonRequired]
        public string? MeasurementUnit { get; set; }

        internal static StockFileSheet From(StockSheetInfo sheet)
        {
            StockFileSheet file = sheet is StockUsedSheetInfo used ? StockFileUsedSheet.FromUsed(used) : new StockFileSheet();
            file.StockSheetInfoId = sheet.StockSheetInfoId;
            file.Code = sheet.Code;
            file.MachineId = sheet.MachineId;
            file.MachineName = sheet.MachineName;
            file.MaterialId = sheet.MaterialId;
            file.MaterialName = sheet.MaterialName;
            file.MaterialThicknessId = sheet.MaterialThicknessId;
            file.MaterialThickness = sheet.MaterialThickness;
            file.Height = sheet.Height;
            file.Width = sheet.Width;
            file.Quantity = sheet.Quantity;
            file.UserData = sheet.UserData;
            file.IsBlocked = sheet.IsBlocked;
            file.Cost = sheet.Cost;
            file.Date = sheet.Date;
            file.MeasurementUnit = sheet.MeasurementUnit.ToString();
            return file;
        }

        internal virtual StockSheetInfo ToSheet()
        {
            return Fill(new StockSheetInfo());
        }

        private protected StockSheetInfo Fill(StockSheetInfo sheet)
        {
            sheet.StockSheetInfoId = StockSheetInfoId;
            sheet.Code = Code;
            sheet.MachineId = MachineId;
            sheet.MachineName = MachineName;
            sheet.MaterialId = MaterialId;
            sheet.MaterialName = MaterialName;
            sheet.MaterialThicknessId = MaterialThicknessId;
            sheet.MaterialThickness = MaterialThickness;
            sheet.Height = Height;
            sheet.Width = Width;
            sheet.Quantity = Quantity;
            sheet.UserData = UserData;
            sheet.IsBlocked = IsBlocked;
            sheet.Cost = Cost;
            sheet.Date = Date;
            if (MeasurementUnit != null)
            {
                sheet.MeasurementUnit = Enum.Parse<CommonEnums.EMeasurementUnit>(MeasurementUnit);
            }

            return sheet;
        }
    }

    /// <summary>A stored remnant sheet.</summary>
    public sealed class StockFileUsedSheet : StockFileSheet
    {
        /// <summary>The cut-away outlines.</summary>
        [JsonRequired]
        public StockFilePortion? UsedPortionInfo { get; set; }

        /// <summary>Remaining width.</summary>
        [JsonRequired]
        public double RemainingSheetWidth { get; set; }

        /// <summary>Remaining height.</summary>
        [JsonRequired]
        public double RemainingSheetHeight { get; set; }

        /// <summary>Remaining area.</summary>
        [JsonRequired]
        public StockFileRectangle RemainingSheetBoundingBox { get; set; } = new();

        /// <summary>Texts marked on the remnant.</summary>
        [JsonRequired]
        public Collection<StockFileMarkingText> RemnantMarkingTexts { get; init; } = [];

        /// <summary>Keeps an absent list apart from an empty one.</summary>
        [JsonRequired]
        public bool RemnantMarkingTextsSpecified { get; set; }

        internal static StockFileUsedSheet FromUsed(StockUsedSheetInfo sheet)
        {
            StockFileUsedSheet file = new()
            {
                UsedPortionInfo = sheet.UsedPortionInfo == null ? null : StockFilePortion.From(sheet.UsedPortionInfo),
                RemainingSheetWidth = sheet.RemainingSheetWidth,
                RemainingSheetHeight = sheet.RemainingSheetHeight,
                RemainingSheetBoundingBox = StockFileRectangle.From(sheet.RemainingSheetBoundingBox),
                RemnantMarkingTextsSpecified = sheet.RemnantMarkingTexts != null
            };
            foreach (RemnantTextMarkInfo text in sheet.RemnantMarkingTexts ?? [])
            {
                file.RemnantMarkingTexts.Add(StockFileMarkingText.From(text));
            }

            return file;
        }

        internal override StockSheetInfo ToSheet()
        {
            StockUsedSheetInfo sheet = new()
            {
                UsedPortionInfo = UsedPortionInfo?.ToPortion(),
                RemainingSheetWidth = RemainingSheetWidth,
                RemainingSheetHeight = RemainingSheetHeight,
                RemainingSheetBoundingBox = RemainingSheetBoundingBox.ToRectangle(),
                RemnantMarkingTexts = RemnantMarkingTextsSpecified || RemnantMarkingTexts.Count > 0
                    ? [.. RemnantMarkingTexts.Select(text => text.ToText())]
                    : null
            };
            return Fill(sheet);
        }
    }

    /// <summary>Stored outlines.</summary>
    public sealed class StockFilePortion
    {
        /// <summary>One list of points per outline.</summary>
        [JsonRequired]
        public Collection<Collection<StockFilePoint>> UsedSheetPoints { get; init; } = [];

        internal static StockFilePortion From(StockUsedPortionInfo portion)
        {
            StockFilePortion file = new();
            foreach (System.Collections.Generic.List<UnitPoint> outline in portion.UsedSheetPoints)
            {
                file.UsedSheetPoints.Add([.. outline.Select(StockFilePoint.From)]);
            }

            return file;
        }

        internal StockUsedPortionInfo ToPortion()
        {
            StockUsedPortionInfo portion = new();
            foreach (Collection<StockFilePoint> outline in UsedSheetPoints)
            {
                portion.UsedSheetPoints.Add([.. outline.Select(point => point.ToPoint())]);
            }

            return portion;
        }
    }

    /// <summary>A stored point. The rounded and full values share storage, so the later element wins.</summary>
    public sealed class StockFilePoint
    {
        /// <summary>Rounded X.</summary>
        [JsonIgnore]
        public double X { get => Math.Round(XWhole, 6); set => XWhole = value; }

        /// <summary>Rounded Y.</summary>
        [JsonIgnore]
        public double Y { get => Math.Round(YWhole, 6); set => YWhole = value; }

        /// <summary>Full X.</summary>
        [JsonRequired]
        public double XWhole { get; set; }

        /// <summary>Full Y.</summary>
        [JsonRequired]
        public double YWhole { get; set; }

        internal static StockFilePoint From(UnitPoint point)
        {
            return new StockFilePoint { XWhole = point.XWhole, YWhole = point.YWhole };
        }

        internal UnitPoint ToPoint()
        {
            return new UnitPoint(XWhole, YWhole);
        }
    }

    /// <summary>A stored rectangle.</summary>
    public sealed class StockFileRectangle
    {
        /// <summary>Identifier.</summary>
        [JsonRequired]
        public int ID { get; set; }

        /// <summary>Left.</summary>
        [JsonRequired]
        public double X { get => Location.X; set => Location.X = value; }

        /// <summary>Top.</summary>
        [JsonRequired]
        public double Y { get => Location.Y; set => Location.Y = value; }

        /// <summary>Width.</summary>
        [JsonRequired]
        public double Width { get => Size.Width; set => Size.Width = value; }

        /// <summary>Height.</summary>
        [JsonRequired]
        public double Height { get => Size.Height; set => Size.Height = value; }

        /// <summary>Corner, as also stored.</summary>
        [JsonRequired]
        public StockFileCorner Location { get; set; } = new();

        /// <summary>Extent, as also stored.</summary>
        [JsonRequired]
        public StockFileExtent Size { get; set; } = new();

        internal static StockFileRectangle From(RectangleF rectangle)
        {
            return new StockFileRectangle { ID = rectangle.ID, X = rectangle.X, Y = rectangle.Y, Width = rectangle.Width, Height = rectangle.Height };
        }

        internal RectangleF ToRectangle()
        {
            return new RectangleF(X, Y, Width, Height) { ID = ID };
        }
    }

    /// <summary>A stored corner.</summary>
    public sealed class StockFileCorner
    {
        /// <summary>X.</summary>
        [JsonRequired]
        public double X { get; set; }

        /// <summary>Y.</summary>
        [JsonRequired]
        public double Y { get; set; }
    }

    /// <summary>A stored extent.</summary>
    public sealed class StockFileExtent
    {
        /// <summary>Width.</summary>
        [JsonRequired]
        public double Width { get; set; }

        /// <summary>Height.</summary>
        [JsonRequired]
        public double Height { get; set; }
    }

    /// <summary>A stored marking text and where it sits.</summary>
    public sealed class StockFileMarkingText
    {
        /// <summary>The text.</summary>
        [JsonRequired]
        public StockFileTextInput? TextInputParameter { get; set; }

        /// <summary>Its position.</summary>
        [JsonRequired]
        public StockFilePoint Location { get; set; } = new();

        internal static StockFileMarkingText From(RemnantTextMarkInfo mark)
        {
            return new StockFileMarkingText
            {
                TextInputParameter = mark.TextInputParameter is { } input ? StockFileTextInput.From(input) : null,
                Location = StockFilePoint.From(mark.Location)
            };
        }

        internal RemnantTextMarkInfo ToText()
        {
            return new RemnantTextMarkInfo { TextInputParameter = TextInputParameter?.ToInput(), Location = Location.ToPoint() };
        }
    }

    /// <summary>The stored settings of a marking text.</summary>
    public sealed class StockFileTextInput
    {
        /// <summary>Text.</summary>
        [JsonRequired]
        public string? Text { get; set; }

        /// <summary>Font height.</summary>
        [JsonRequired]
        public double FontHeight { get; set; } = 10.0;

        /// <summary>Text width.</summary>
        [JsonRequired]
        public double TextWidth { get; set; }

        /// <summary>Skew angle.</summary>
        [JsonRequired]
        public double SkewAngle { get; set; }

        /// <summary>Font angle.</summary>
        [JsonRequired]
        public double FontAngle { get; set; }

        /// <summary>Vector text type name.</summary>
        [JsonRequired]
        public string? VectorTextType { get; set; }

        /// <summary>Unit name.</summary>
        [JsonRequired]
        public string? Units { get; set; }

        internal static StockFileTextInput From(RemnantTextInputParam input)
        {
            return new StockFileTextInput
            {
                Text = input.Text,
                FontHeight = input.FontHeight,
                TextWidth = input.TextWidth,
                SkewAngle = input.SkewAngle,
                FontAngle = input.FontAngle,
                VectorTextType = input.VectorTextType.ToString(),
                Units = input.Units.ToString()
            };
        }

        internal RemnantTextInputParam ToInput()
        {
            RemnantTextInputParam input = new()
            {
                Text = Text,
                FontHeight = FontHeight,
                TextWidth = TextWidth,
                SkewAngle = SkewAngle,
                FontAngle = FontAngle
            };
            if (VectorTextType != null)
            {
                input.VectorTextType = Enum.Parse<VectorTextParam.VectorType>(VectorTextType);
            }

            if (Units != null)
            {
                input.Units = Enum.Parse<CommonEnums.EMeasurementUnit>(Units);
            }

            return input;
        }
    }
}
