using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Media;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class PdfExportSettings
    {
        // Empty lists are not stored, and loading skips the field initializers.
        internal void RestoreEmptyLists()
        {
            PartNotes ??= [];
        }

        private const string DefaultNumbersFillColor = "#FF000000";
        private string mCustomerLogo = string.Empty;

        private string mCustomerName = "";

        private string mNumbersFillColor = DefaultNumbersFillColor;
        private bool? mShowOnlyLeadGeneratedParts;

        private bool? mShowPartCuttingTime;

        private bool? mShowLeadInOutCuttingTime;

        private bool? mShowRapidTraverseTime;
        public bool mShowTotalJobList;

        [LocalizedDisplayName("Fill_Parts_With_Color")]
        public bool IsFillColorAllowed { get; set; }

        [LocalizedDisplayName("Show_Toolpath")]
        public bool IsDrawToolPathAllowed { get; set; }

        [LocalizedDisplayName("Show_Part_Id")]
        public bool IsAddNumbersAllowed { get; set; }

        public int FileCounter { get; set; }

        public bool IsAddNumberCounterForFileName { get; set; }

        public bool IsExcludeFirstFileFromCounting { get; set; }

        public string SymbolBetweenFileNameAndNumber { get; set; } = string.Empty;

        [field: NonSerialized]
        public Dictionary<IPartInfo, string> PartNotes { get; set; } = [];

        public string CustomerLogo
        {
            get => !File.Exists(mCustomerLogo) ? ApplicationPaths.ReportLogo : mCustomerLogo; set => mCustomerLogo = value;
        }

        public string CustomerName
        {
            get
            {
                if (string.IsNullOrEmpty(mCustomerName))
                {
                    mCustomerName = "";
                }
                return mCustomerName;
            }

            set => mCustomerName = value;
        }

        public Color NumbersFillColor
        {
            get => Color.Parse((mNumbersFillColor ?? DefaultNumbersFillColor).Trim()); set => mNumbersFillColor = value.ToString("X", null);
        }

        public bool ShowCuttingCost { get; set; }

        public bool ShowTotalCutList { get; set; }

        public bool ShowExtraCutting { get; set; }

        public bool? ShowOnlyLeadGeneratedParts
        {
            get => !mShowOnlyLeadGeneratedParts.HasValue || mShowOnlyLeadGeneratedParts.Value; set => mShowOnlyLeadGeneratedParts = value;
        }

        public bool? ShowPartCuttingTime
        {
            get => !mShowPartCuttingTime.HasValue || mShowPartCuttingTime.Value; set => mShowPartCuttingTime = value;
        }

        public bool? ShowLeadInOutCuttingTime
        {
            get => !mShowLeadInOutCuttingTime.HasValue || mShowLeadInOutCuttingTime.Value; set => mShowLeadInOutCuttingTime = value;
        }

        public bool? ShowRapidTraverseTime
        {
            get => !mShowRapidTraverseTime.HasValue || mShowRapidTraverseTime.Value; set => mShowRapidTraverseTime = value;
        }

        public string FileNamePrefix { get; set; } = "";

        public int FileCounterV7 { get; set; } = 1;

        public bool SavePdfSeparately { get; set; }

        public bool ShowPartBarcodeCode { get; set; }

        public bool ShowTotalJobList
        {
            get => mShowTotalJobList; set => mShowTotalJobList = value;
        }

        private PdfExportSettings()
        {
        }
        internal void OnDeserializing()
        {
            if (FileCounterV7.Equals(0))
            {
                FileCounterV7 = 1;
            }
        }

        public static PdfExportSettings GetDefaultPdfExportSettings()
        {
            PdfExportSettings pdfExportSettings = new()
            {
                ShowExtraCutting = true,
                ShowCuttingCost = true,
                ShowTotalCutList = false,
                mShowPartCuttingTime = true,
                mShowLeadInOutCuttingTime = true,
                mShowRapidTraverseTime = true,
                mShowOnlyLeadGeneratedParts = true,
                IsAddNumbersAllowed = true,
                IsFillColorAllowed = true,
                IsDrawToolPathAllowed = true,
                mShowTotalJobList = false,
                IsAddNumberCounterForFileName = true,
                IsExcludeFirstFileFromCounting = false,
                FileNamePrefix = string.Empty
            };
            return pdfExportSettings;
        }

        public string GetCustomerLogoLocalValue()
        {
            return mCustomerLogo;
        }
    }
}
