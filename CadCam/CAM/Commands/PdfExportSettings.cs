using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Avalonia.Media;
using SteelsCAM.CadCam.CAM.Parts;
using ProtoBuf;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Command
{
    [Serializable]
    [ProtoContract]
    public class PdfExportSettings
    {
        private const string DefaultNumbersFillColor = "#FF000000";
        [NonSerialized]
        private Dictionary<IPartInfo, string> _partNotes;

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
        public string SymbolBetweenFileNameAndNumber { get; set; }

        public Dictionary<IPartInfo, string> PartNotes
        {
            get
            {
                return _partNotes;
            }
            set
            {
                _partNotes = value;
            }
        }

        public string CustomerLogo
        {
            get
            {
                if (!File.Exists(mCustomerLogo))
                {
                    return ApplicationPaths.ReportLogo;
                }
                return mCustomerLogo;
            }
            set
            {
                mCustomerLogo = value;
            }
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
            set
            {
                mCustomerName = value;
            }
        }

        public Color NumbersFillColor
        {
            get
            {
                return Color.Parse((mNumbersFillColor ?? DefaultNumbersFillColor).Trim());
            }
            set
            {
                mNumbersFillColor = value.ToString("X", null);
            }
        }

        public bool ShowCuttingCost
        {
            get
            {
                return mShowCuttingCost;
            }
            set
            {
                mShowCuttingCost = value;
            }
        }

        public bool ShowTotalCutList
        {
            get
            {
                return mShowTotalCutList;
            }
            set
            {
                mShowTotalCutList = value;
            }
        }

        public bool ShowExtraCutting
        {
            get
            {
                return mShowExtraCutting;
            }
            set
            {
                mShowExtraCutting = value;
            }
        }

        public bool? ShowOnlyLeadGeneratedParts
        {
            get
            {
                return !mShowOnlyLeadGeneratedParts.HasValue || mShowOnlyLeadGeneratedParts.Value;
            }
            set
            {
                mShowOnlyLeadGeneratedParts = value;
            }
        }

        public bool? ShowPartCuttingTime
        {
            get
            {
                return !mShowPartCuttingTime.HasValue || mShowPartCuttingTime.Value;
            }
            set
            {
                mShowPartCuttingTime = value;
            }
        }

        public bool? ShowLeadInOutCuttingTime
        {
            get
            {
                return !mShowLeadInOutCuttingTime.HasValue || mShowLeadInOutCuttingTime.Value;
            }
            set
            {
                mShowLeadInOutCuttingTime = value;
            }
        }

        public bool? ShowRapidTraverseTime
        {
            get
            {
                return !mShowRapidTraverseTime.HasValue || mShowRapidTraverseTime.Value;
            }
            set
            {
                mShowRapidTraverseTime = value;
            }
        }

        public string FileNamePrefix
        {
            get
            {
                return "";
            }
            set
            {
                fileNamePrefix = value;
            }
        }

        [ProtoMember(21)]
        public int FileCounterV7
        {
            get
            {
                return mFileCounterV7;
            }
            set
            {
                mFileCounterV7 = value;
            }
        }

        public bool SavePdfSeparately
        {
            get
            {
                return savePdfSeparately;
            }
            set
            {
                savePdfSeparately = value;
            }
        }

        [ProtoMember(22)]
        public bool ShowPartBarcodeCode { get; set; }

        public bool ShowTotalJobList
        {
            get
            {
                return mShowTotalJobList;
            }
            set
            {
                mShowTotalJobList = value;
            }
        }

        private PdfExportSettings()
        {
            PartNotes = new Dictionary<IPartInfo, string>();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            if (FileCounterV7.Equals(0))
            {
                FileCounterV7 = 1;
            }
        }

        [ProtoAfterDeserialization]
        private void OnProtoDeserialized()
        {
            if (FileCounterV7.Equals(0))
            {
                FileCounterV7 = 1;
            }
            if (_partNotes == null)
            {
                _partNotes = new Dictionary<IPartInfo, string>();
            }
        }

        public static PdfExportSettings GetDefaultPdfExportSettings()
        {
            PdfExportSettings pdfExportSettings = new();
            pdfExportSettings.mShowExtraCutting = true;
            pdfExportSettings.mShowCuttingCost = true;
            pdfExportSettings.mShowTotalCutList = false;
            pdfExportSettings.mShowPartCuttingTime = true;
            pdfExportSettings.mShowLeadInOutCuttingTime = true;
            pdfExportSettings.mShowRapidTraverseTime = true;
            pdfExportSettings.mShowOnlyLeadGeneratedParts = true;
            pdfExportSettings.IsAddNumbersAllowed = true;
            pdfExportSettings.IsFillColorAllowed = true;
            pdfExportSettings.IsDrawToolPathAllowed = true;
            pdfExportSettings.mShowTotalJobList = false;
            pdfExportSettings.IsAddNumberCounterForFileName = true;
            pdfExportSettings.IsExcludeFirstFileFromCounting = false;
            pdfExportSettings.FileNamePrefix = string.Empty;
            return pdfExportSettings;
        }

        public string GetCustomerLogoLocalValue()
        {
            return mCustomerLogo;
        }
    }
}
