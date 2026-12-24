using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Avalonia.Media;
using SteelsCAM.CadCam.CAM.Parts;
using ProtoBuf;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.CAM.Commands
{
    [Serializable]
    [ProtoContract]
    internal class PdfExportSettings
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            _partNotes ??= [];
        }

        private const string DefaultNumbersFillColor = "#FF000000";
        [NonSerialized]
        private Dictionary<IPartInfo, string> _partNotes = [];

        [ProtoMember(1)]
        private string mCustomerLogo = string.Empty;

        [ProtoMember(2)]
        private string mCustomerName = "";

        [ProtoMember(3)]
        private string mNumbersFillColor = DefaultNumbersFillColor;

        [ProtoMember(4)]
        private bool mShowCuttingCost;

        [ProtoMember(5)]
        private bool mShowTotalCutList;

        [ProtoMember(6)]
        private bool mShowExtraCutting;

        [ProtoMember(7)]
        private bool? mShowOnlyLeadGeneratedParts;

        [ProtoMember(8)]
        private bool? mShowPartCuttingTime;

        [ProtoMember(9)]
        private bool? mShowLeadInOutCuttingTime;

        [ProtoMember(10)]
        private bool? mShowRapidTraverseTime;

        [ProtoMember(14)]
        private string fileNamePrefix = "";

        [ProtoMember(15)]
        private bool savePdfSeparately;

        [ProtoMember(16)]
        private int mFileCounterV7 = 1;

        [ProtoMember(23)]
        public bool mShowTotalJobList;

        [ProtoMember(11)]
        [LocalizedDisplayName("Fill_Parts_With_Color")]
        public bool IsFillColorAllowed { get; set; }

        [LocalizedDisplayName("Show_Toolpath")]
        [ProtoMember(12)]
        public bool IsDrawToolPathAllowed { get; set; }

        [LocalizedDisplayName("Show_Part_Id")]
        [ProtoMember(13)]
        public bool IsAddNumbersAllowed { get; set; }

        [ProtoMember(17)]
        public int FileCounter { get; set; }

        [ProtoMember(18)]
        public bool IsAddNumberCounterForFileName { get; set; }

        [ProtoMember(19)]
        public bool IsExcludeFirstFileFromCounting { get; set; }

        [ProtoMember(20)]
        public string SymbolBetweenFileNameAndNumber { get; set; } = string.Empty;

        public Dictionary<IPartInfo, string> PartNotes
        {
            get => _partNotes; set => _partNotes = value;
        }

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

        public bool ShowCuttingCost
        {
            get => mShowCuttingCost; set => mShowCuttingCost = value;
        }

        public bool ShowTotalCutList
        {
            get => mShowTotalCutList; set => mShowTotalCutList = value;
        }

        public bool ShowExtraCutting
        {
            get => mShowExtraCutting; set => mShowExtraCutting = value;
        }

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

        public string FileNamePrefix
        {
            get => fileNamePrefix;
            set => fileNamePrefix = value;
        }

        [ProtoMember(21)]
        public int FileCounterV7
        {
            get => mFileCounterV7; set => mFileCounterV7 = value;
        }

        public bool SavePdfSeparately
        {
            get => savePdfSeparately; set => savePdfSeparately = value;
        }

        [ProtoMember(22)]
        public bool ShowPartBarcodeCode { get; set; }

        public bool ShowTotalJobList
        {
            get => mShowTotalJobList; set => mShowTotalJobList = value;
        }

        private PdfExportSettings()
        {
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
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
                mShowExtraCutting = true,
                mShowCuttingCost = true,
                mShowTotalCutList = false,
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
