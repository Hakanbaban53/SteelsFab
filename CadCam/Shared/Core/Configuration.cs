using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Data;
using SteelsCAM.Data.Storage;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    public sealed partial class Configuration
    {
        public enum ConfigurationType
        {
            CAD,
            CAM,
            PIPE
        }

        public const string PipeConfigurationFile = "PipeConfigSetting.xml";

        public const string CAMConfigurationFile = "CamConfigSetting.xml";

        public const string CADConfigurationFile = "CadConfigSetting.xml";

        public const string ConfigurationFile = "AppConfigSetting.xml";

        public const int NewAddedObjectsMaxCountCadCanavs = 50;

        public const int MaxSelectedCountToShowSnapPoint = 100;

        private static Configuration objConfiguration;

        private static Configuration objCadConfiguration;

        private static Configuration objPipeConfiguration;

        private static Configuration objCAMConfiguration;

        private static string strConfigurationFileName = string.Empty;

        private static string strCadConfigurationFileName = string.Empty;

        private static string strPipeConfigurationFileName = string.Empty;

        private static string strCamConfigurationFileName = string.Empty;

        [ProtoMember(24, IsRequired = true)]
        private double mSheetTopMargin = CAM.Sheets.SheetInfo.DefaultMargin;

        [ProtoMember(25, IsRequired = true)]
        private double mSheetLeftMargin = CAM.Sheets.SheetInfo.DefaultMargin;

        [ProtoMember(26, IsRequired = true)]
        private double mSheetBottomMargin = CAM.Sheets.SheetInfo.DefaultMargin;

        [ProtoMember(27, IsRequired = true)]
        private double mSheetRightMargin = CAM.Sheets.SheetInfo.DefaultMargin;

        [ProtoMember(30, IsRequired = true)]
        private double mDistanceBetweenShapes = CAM.Sheets.SheetInfo.DefaultPartSpacing;

        [ProtoMember(32)]
        private double mLeadInOutThickness = 1.0;

        [ProtoMember(33)]
        private double mLeadCuttingOffset;

        [ProtoMember(34)]
        private double mConnectPartOffset = 2.0;

        [ProtoMember(36)]
        private bool mUseManualLeadInLeadOutSettings;

        [ProtoMember(37)]
        private bool mDoNotShowUseManualLeadInLeadOutSettingsWarning;

        [ProtoMember(38)]
        private bool mDoNotUseLeadCuttingOffsetFromDatabase;

        [ProtoMember(39)]
        private bool mDoNotUseMicroJointThicknessFromDatabase;

        [ProtoMember(41)]
        private bool mAllowLeadOutsideSheet;

        [ProtoMember(46)]
        private CommonEnums.eLanguare mCurrentLanguage;

        [ProtoMember(47)]
        private int mintNoOfRotations = 4;

        [ProtoMember(48)]
        private float mfltFirstRotation;

        [ProtoMember(49)]
        private float mfltSecondRotation = 90f;

        [ProtoMember(50)]
        private float mfltThirdRotation = 180f;

        [ProtoMember(51)]
        private float mfltFourthRotation = 270f;

        [ProtoMember(52)]
        private double mdblHorizontalScanningDistance = 1.0;

        [ProtoMember(53)]
        private double mdblVerticalScanningDistance = 0.03;

        [ProtoMember(54)]
        private double mRotationAngle = 90.0;

        [ProtoMember(55)]
        private double mToleranceValue = 0.1;

        [ProtoMember(56)]
        [OptionalField]
        private double mReduceNodesTolerance = 0.1;

        [ProtoMember(57)]
        [OptionalField]
        private double mConvertToArcsTolerance = 0.5;

        [ProtoMember(59)]
        private CommonEnums.eUITheme mUITheme;

        [ProtoMember(60, AsReference = true)]
        private ConfigMeasurementUnitConverter mMUnitConverter = new();

        [ProtoMember(61)]
        private long mExportFileNumber = 1L;

        [ProtoMember(62, AsReference = true)]
        private PdfExportSettings mPdfExportSettings;

        [ProtoMember(63, AsReference = true)]
        private SnapPointSettings mSnapPointSettings = new(bool_0: true);

        [ProtoMember(64)]
        private bool mIsRulerVisible;

        [ProtoMember(65)]
        [DefaultValue(false)]
        private bool mIsReverseZoom;

        [ProtoMember(66)]
        private double mPointRadius = 0.3;

        [ProtoMember(67)]
        private double mMicroJointLength = 5.0;

        [ProtoMember(71)]
        private bool mIsAdminUseOnly;

        [ProtoMember(72, AsReference = true)]
        private LoopSetting mLoopSetting = LoopSetting.DefaultSetting();

        [ProtoMember(75)]
        private bool? mShowBevelTopObjects = null;

        [ProtoMember(76)]
        private bool? mShowBevelSideObjects = null;

        [ProtoMember(77)]
        private bool? mShowBevelBottomObjects = null;

        [ProtoMember(78, AsReference = true)]
        private OffsetShapeCadParam mOffsetInputCadParam = new();

        [ProtoMember(79, AsReference = true)]
        private RoundCornerLinesInputValues mRoundCorner;

        [ProtoMember(80, AsReference = true)]
        private ChamferInputValues mChamfer;

        [ProtoMember(81, AsReference = true)]
        private StepLinesInputValues mStepLine;

        [ProtoMember(82, AsReference = true)]
        private ScaleInputParam mScaleInput;

        [ProtoMember(83)]
        private bool? mCADMouseRightClickTipShow;

        [ProtoMember(84)]
        private bool? mCAMMouseRightClickTipShow;

        [ProtoMember(85)]
        private string mOpenFileDialogFolderPath = string.Empty;

        [ProtoMember(86)]
        private int mZoomFactor = 20;

        [ProtoMember(87, AsReference = true)]
        private LeadSettings mDefaultLeadSettings = new();

        [ProtoMember(88, AsReference = true)]
        private LeadSettings mAlternativeLeadSettings = new();

        [ProtoMember(89)]
        private CommonEnums.RulerStyle mRulerStyle;

        [ProtoMember(90)]
        private string mExportDirectoryPath = string.Empty;

        [ProtoMember(91)]
        private bool? mIsFillPartsWithColor = null;

        [ProtoMember(92)]
        private double mEssiDistanceTolerance = 0.1;

        [ProtoMember(93)]
        private bool? mIsCrossHairLinesVisible = null;

        [ProtoMember(94)]
        private bool? mGenerateLeadOppositeToCuttingStrategy = null;

        [ProtoMember(114)]
        private MarkigOptionSettingValue _markigOptionValueSetting;

        [ProtoMember(115)]
        private double mPipeDiameter = 100.0;

        [ProtoMember(116)]
        private double mPipeCAxis = 90.0;

        [ProtoMember(117)]
        private double mPipeMinDAxis = -45.0;

        [ProtoMember(118)]
        private double mPipeMaxDAxis = 45.0;

        [ProtoMember(119, IsRequired = true)]
        private bool mZeroLeadInOut = true;

        [ProtoMember(120, IsRequired = true)]
        private double mPipeSegmentLength = 2.0;

        [ProtoMember(121)]
        private double mDaibValue = 0.2;

        [ProtoMember(122)]
        private bool mergeLinesHavingSameDAngle;

        [ProtoMember(123, AsReference = true)]
        private PdfExportSettings mExcelExportSettings;

        [ProtoMember(124, IsRequired = true)]
        private double minCAxisInterpolation = 1.2;

        [ProtoMember(125, IsRequired = true)]
        private double maxCAxisInterpolation = 20.0;

        [ProtoMember(127, IsRequired = true)]
        private bool isNewTorch = true;

        [ProtoMember(128, IsRequired = true)]
        private string sheetStockHoldingDirectoryPath = ApplicationPaths.SheetStockDirectory;

        [ProtoMember(129, IsRequired = true)]
        private double essiCodeXYTolerance = 0.0001;

        [ProtoMember(130, IsRequired = true)]
        private CommonEnums.FileExtension defaultSaveFileTypeExtension = CommonEnums.FileExtension.ESSI_PDF;

        [ProtoMember(100, AsReference = true)]
        public List<NestingShape> LastNestingShapes { get; set; }

        [ProtoMember(101)]
        public string OutputFilePrefix { get; set; }

        [ProtoMember(102)]
        public int ShapesDisplayCount { get; set; }

        [ProtoMember(103)]
        public bool RoundESSI { get; set; }

        [ProtoMember(105)]
        public CommonEnums.CuttingStrategy CuttingStrategy { get; set; }

        [ProtoMember(106)]
        public CommonEnums.AxisDirection XAxisDirection { get; set; }

        [ProtoMember(107)]
        public CommonEnums.AxisDirection YAxisDirection { get; set; }

        [ProtoMember(108)]
        public CommonEnums.CuttingStrategy InnerCuttingStrategy { get; set; }

        [ProtoMember(109)]
        public CommonEnums.AxisDirection InnerXAxisDirection { get; set; }

        [ProtoMember(110)]
        public CommonEnums.AxisDirection InnerYAxisDirection { get; set; }

        [ProtoMember(111)]
        public CommonEnums.CommonCutType CommonCutStrategy { get; set; }

        [ProtoMember(112)]
        public bool IsHardwareFailed { get; set; }

        [ProtoMember(113)]
        public bool SuppressHardwareFailWarning { get; set; }

        public MarkigOptionSettingValue MarkigOptionValueSetting
        {
            get
            {
                if (_markigOptionValueSetting != null)
                {
                    return _markigOptionValueSetting;
                }
                _markigOptionValueSetting = new MarkigOptionSettingValue();
                _markigOptionValueSetting = _markigOptionValueSetting.GetDefaultSettingValue(mMUnitConverter);
                return _markigOptionValueSetting;
            }
            set
            {
                _markigOptionValueSetting = value;
            }
        }

        public double PipeDiameter
        {
            get
            {
                return mPipeDiameter;
            }
            set
            {
                mPipeDiameter = value;
            }
        }

        public double PipeCAxis
        {
            get
            {
                return mPipeCAxis;
            }
            set
            {
                mPipeCAxis = value;
            }
        }

        public double PipeMinDAxis
        {
            get
            {
                return mPipeMinDAxis;
            }
            set
            {
                mPipeMinDAxis = value;
            }
        }

        public double PipeMaxDAxis
        {
            get
            {
                return mPipeMaxDAxis;
            }
            set
            {
                mPipeMaxDAxis = value;
            }
        }

        public bool PipeZeroLeadInOut
        {
            get
            {
                return mZeroLeadInOut;
            }
            set
            {
                mZeroLeadInOut = value;
            }
        }

        public double PipeSegmentLength
        {
            get
            {
                return mPipeSegmentLength;
            }
            set
            {
                mPipeSegmentLength = (value == 0.0) ? (3.0 * CommonConstants.MMScan) : value;
            }
        }

        public double DAngleIncreaseByValue
        {
            get
            {
                return mDaibValue;
            }
            set
            {
                mDaibValue = value;
            }
        }

        public bool MergeLinesHavingSameDAngle
        {
            get
            {
                return mergeLinesHavingSameDAngle;
            }
            set
            {
                mergeLinesHavingSameDAngle = value;
            }
        }

        public int SelectedEssiFileMethodType { get; set; }

        public double MinCAxisInterpolationAngle
        {
            get
            {
                return minCAxisInterpolation;
            }
            set
            {
                minCAxisInterpolation = value;
            }
        }

        public double MaxCAxisInterpolationAngle
        {
            get
            {
                return maxCAxisInterpolation;
            }
            set
            {
                maxCAxisInterpolation = value;
            }
        }

        public bool IsNewTorch
        {
            get
            {
                return isNewTorch;
            }
            set
            {
                isNewTorch = value;
            }
        }

        public double EssiCodeXYTolerance
        {
            get
            {
                return essiCodeXYTolerance;
            }
            set
            {
                essiCodeXYTolerance = value;
            }
        }

        public CommonEnums.FileExtension DefaultSaveFileTypeExtension
        {
            get
            {
                return defaultSaveFileTypeExtension;
            }
            set
            {
                defaultSaveFileTypeExtension = value;
            }
        }

        public bool? CADMouseRightClickTipShow
        {
            get
            {
                return !mCADMouseRightClickTipShow.HasValue || mCADMouseRightClickTipShow.Value;
            }
            set
            {
                mCADMouseRightClickTipShow = value;
            }
        }

        public bool? CAMMouseRightClickTipShow
        {
            get
            {
                return !mCAMMouseRightClickTipShow.HasValue || mCAMMouseRightClickTipShow.Value;
            }
            set
            {
                mCAMMouseRightClickTipShow = value;
            }
        }

        public string OpenFileDialogFolderPath
        {
            get
            {
                if (string.IsNullOrEmpty(mOpenFileDialogFolderPath))
                {
                    mOpenFileDialogFolderPath = ApplicationPaths.DefaultUserDirectory();
                }
                return mOpenFileDialogFolderPath;
            }
            set
            {
                mOpenFileDialogFolderPath = value;
            }
        }

        public double PointRadius
        {
            get
            {
                if (mPointRadius != 0.0)
                {
                    return mPointRadius;
                }
                return 0.3;
            }
            set
            {
                mPointRadius = value;
            }
        }

        public int ZoomFactor
        {
            get
            {
                if (mZoomFactor != 0)
                {
                    return mZoomFactor;
                }
                return 20;
            }
            set
            {
                mZoomFactor = value;
            }
        }

        public double MicroJointLength
        {
            get
            {
                if (mMicroJointLength != 0.0)
                {
                    return mMicroJointLength;
                }
                return 5.0;
            }
            set
            {
                mMicroJointLength = value;
            }
        }

        public bool IsAdminUseOnly
        {
            get
            {
                return mIsAdminUseOnly;
            }
            set
            {
                mIsAdminUseOnly = value;
            }
        }

        public LeadSettings DefaultLeadSettings
        {
            get
            {
                return mDefaultLeadSettings;
            }
            set
            {
                mDefaultLeadSettings = value;
            }
        }

        public LeadSettings AlternativeLeadSettings
        {
            get
            {
                return mAlternativeLeadSettings;
            }
            set
            {
                mAlternativeLeadSettings = value;
            }
        }

        public double DistanceBetweenShapes
        {
            get
            {
                return mDistanceBetweenShapes;
            }
            set
            {
                mDistanceBetweenShapes = value;
            }
        }

        public double SheetTopMargin
        {
            get
            {
                return mSheetTopMargin;
            }
            set
            {
                mSheetTopMargin = value;
            }
        }

        public double SheetLeftMargin
        {
            get
            {
                return mSheetLeftMargin;
            }
            set
            {
                mSheetLeftMargin = value;
            }
        }

        public double SheetBottomMargin
        {
            get
            {
                return mSheetBottomMargin;
            }
            set
            {
                mSheetBottomMargin = value;
            }
        }

        public double SheetRightMargin
        {
            get
            {
                return mSheetRightMargin;
            }
            set
            {
                mSheetRightMargin = value;
            }
        }

        public double SheetWidth
        {
            get
            {
                return GetValidWidth(mSheetWidth);
            }
            set
            {
                mSheetWidth = GetValidWidth(value);
            }
        }

        public double SheetHeight
        {
            get
            {
                return GetValidHeight(mSheetHeight);
            }
            set
            {
                mSheetHeight = GetValidHeight(value);
            }
        }

        public double LeadInOutThickness
        {
            get
            {
                return mLeadInOutThickness;
            }
            set
            {
                mLeadInOutThickness = value;
            }
        }

        public double CuttingOffset
        {
            get
            {
                return mCuttingOffset;
            }
            set
            {
                mCuttingOffset = value;
                SetLeadCuttingOffset(value);
            }
        }

        public double LeadCuttingOffset => mLeadCuttingOffset;

        public bool DoNotUseLeadCuttingOffsetFromDatabase
        {
            get
            {
                return mDoNotUseLeadCuttingOffsetFromDatabase;
            }
            set
            {
                mDoNotUseLeadCuttingOffsetFromDatabase = value;
            }
        }

        public bool DoNotUseMicroJointThicknessFromDatabase
        {
            get
            {
                return mDoNotUseMicroJointThicknessFromDatabase;
            }
            set
            {
                mDoNotUseMicroJointThicknessFromDatabase = value;
            }
        }

        public bool UseManualLeadInLeadOutSettings
        {
            get
            {
                return mUseManualLeadInLeadOutSettings;
            }
            set
            {
                mUseManualLeadInLeadOutSettings = value;
            }
        }

        public bool DoNotShowUseManualLeadInLeadOutSettingsWarning
        {
            get
            {
                return mDoNotShowUseManualLeadInLeadOutSettingsWarning;
            }
            set
            {
                mDoNotShowUseManualLeadInLeadOutSettingsWarning = value;
            }
        }

        public bool AllowLeadOutsideSheet
        {
            get
            {
                return mAllowLeadOutsideSheet;
            }
            set
            {
                mAllowLeadOutsideSheet = value;
            }
        }

        public double ConnectPartOffset
        {
            get
            {
                return mConnectPartOffset;
            }
            set
            {
                mConnectPartOffset = value;
            }
        }

        public CommonEnums.eLanguare CurrentLanguage
        {
            get
            {
                return mCurrentLanguage;
            }
            set
            {
                mCurrentLanguage = value;
            }
        }

        public int NoOfRotations
        {
            get
            {
                return mintNoOfRotations;
            }
            set
            {
                mintNoOfRotations = value;
            }
        }

        public float FirstRotation
        {
            get
            {
                return mfltFirstRotation;
            }
            set
            {
                mfltFirstRotation = value;
            }
        }

        public float SecondRotation
        {
            get
            {
                return mfltSecondRotation;
            }
            set
            {
                mfltSecondRotation = value;
            }
        }

        public float ThirdRotation
        {
            get
            {
                return mfltThirdRotation;
            }
            set
            {
                mfltThirdRotation = value;
            }
        }

        public float FourthRotation
        {
            get
            {
                return mfltFourthRotation;
            }
            set
            {
                mfltFourthRotation = value;
            }
        }

        public double HorizontalScanDistance
        {
            get
            {
                return mdblHorizontalScanningDistance;
            }
            set
            {
                mdblHorizontalScanningDistance = value;
            }
        }

        public double VerticalScanDistance
        {
            get
            {
                return mdblVerticalScanningDistance;
            }
            set
            {
                mdblVerticalScanningDistance = value;
            }
        }

        public static string ConfigurationFileName
        {
            get
            {
                if (string.IsNullOrEmpty(strConfigurationFileName))
                {
                    strConfigurationFileName = UserSettingsPaths.LegacyConfiguration(SettingsProfile.Application);
                }
                return strConfigurationFileName;
            }
        }

        public static string CadConfigurationFileName
        {
            get
            {
                if (string.IsNullOrEmpty(strCadConfigurationFileName))
                {
                    strCadConfigurationFileName = UserSettingsPaths.LegacyConfiguration(SettingsProfile.Cad);
                }
                return strCadConfigurationFileName;
            }
        }

        public static string PipeConfigurationFileName
        {
            get
            {
                if (string.IsNullOrEmpty(strPipeConfigurationFileName))
                {
                    strPipeConfigurationFileName = UserSettingsPaths.LegacyConfiguration(SettingsProfile.Pipe);
                }
                return strPipeConfigurationFileName;
            }
        }

        public static string CAMConfigurationFileName
        {
            get
            {
                if (string.IsNullOrEmpty(strCamConfigurationFileName))
                {
                    strCamConfigurationFileName = UserSettingsPaths.LegacyConfiguration(SettingsProfile.Cam);
                }
                return strCamConfigurationFileName;
            }
        }

        public string ExportDirectoryPath
        {
            get
            {
                if (string.IsNullOrEmpty(mExportDirectoryPath))
                {
                    mExportDirectoryPath = ApplicationPaths.DefaultUserDirectory();
                }
                return mExportDirectoryPath;
            }
            set
            {
                mExportDirectoryPath = value;
            }
        }

        public double EssiDistanceTolerance
        {
            get
            {
                return mEssiDistanceTolerance;
            }
            set
            {
                mEssiDistanceTolerance = value;
            }
        }

        public double RotationAngle
        {
            get
            {
                return mRotationAngle;
            }
            set
            {
                mRotationAngle = value;
            }
        }

        public double ToleranceValue
        {
            get
            {
                return mToleranceValue;
            }
            set
            {
                mToleranceValue = value;
            }
        }

        public double ReduceNodesTolerance
        {
            get
            {
                return mReduceNodesTolerance;
            }
            set
            {
                mReduceNodesTolerance = value;
            }
        }

        public double ConvertToArcsTolerance
        {
            get
            {
                return mConvertToArcsTolerance;
            }
            set
            {
                mConvertToArcsTolerance = value;
            }
        }

        public bool GenerateLeadOppositeToCuttingStrategy
        {
            get
            {
                if (mGenerateLeadOppositeToCuttingStrategy.HasValue)
                {
                    return mGenerateLeadOppositeToCuttingStrategy.Value;
                }
                return false;
            }
            set
            {
                mGenerateLeadOppositeToCuttingStrategy = value;
            }
        }

        public CommonEnums.eMeasurementUnit MeasurementUnit
        {
            get
            {
                return mMeasurementUnit;
            }
            set
            {
                if (mMeasurementUnit != value)
                {
                    mMeasurementUnit = value;
                    mMUnitConverter.CurrentMeasurementUnit = mMeasurementUnit;
                    SetMeasurementValues();
                }
            }
        }

        public CommonEnums.eUITheme UITheme
        {
            get
            {
                return mUITheme;
            }
            set
            {
                mUITheme = value;
            }
        }

        public long ExportFileNumber
        {
            get
            {
                return mExportFileNumber;
            }
            set
            {
                mExportFileNumber = value;
            }
        }

        public PdfExportSettings PdfExportSettings
        {
            get
            {
                return mPdfExportSettings;
            }
            set
            {
                mPdfExportSettings = value;
            }
        }

        public PdfExportSettings ExcelExportSettings
        {
            get
            {
                return mExcelExportSettings;
            }
            set
            {
                mExcelExportSettings = value;
            }
        }

        public SnapPointSettings SnapPointSettings
        {
            get
            {
                return mSnapPointSettings;
            }
            set
            {
                mSnapPointSettings = value;
            }
        }

        public CommonEnums.RulerStyle RulerStyle
        {
            get
            {
                return mRulerStyle;
            }
            set
            {
                mRulerStyle = value;
            }
        }

        [DefaultValue(true)]
        public bool IsRulerVisible
        {
            get
            {
                return mIsRulerVisible;
            }
            set
            {
                mIsRulerVisible = value;
            }
        }

        public bool IsReverseZoom
        {
            get
            {
                return mIsReverseZoom;
            }
            set
            {
                mIsReverseZoom = value;
            }
        }

        public bool IsFillPartsWithColor
        {
            get
            {
                if (mIsFillPartsWithColor.HasValue)
                {
                    return mIsFillPartsWithColor.Value;
                }
                return true;
            }
            set
            {
                mIsFillPartsWithColor = value;
            }
        }

        public bool IsCrossHairLinesVisible
        {
            get
            {
                if (mIsCrossHairLinesVisible.HasValue)
                {
                    return mIsCrossHairLinesVisible.Value;
                }
                return true;
            }
            set
            {
                mIsCrossHairLinesVisible = value;
            }
        }

        public string SheetStockHoldingDirectoryPath
        {
            get
            {
                if (string.IsNullOrEmpty(sheetStockHoldingDirectoryPath))
                {
                    sheetStockHoldingDirectoryPath = ApplicationPaths.DefaultUserDirectory();
                }
                return sheetStockHoldingDirectoryPath;
            }
            set
            {
                sheetStockHoldingDirectoryPath = value;
            }
        }

        public LoopSetting LoopSetting
        {
            get
            {
                if (mLoopSetting == null)
                {
                    mLoopSetting = LoopSetting.DefaultSetting();
                }
                return mLoopSetting;
            }
            set
            {
                mLoopSetting = value;
            }
        }

        public bool ShowBevelTopObjects
        {
            get
            {
                if (mShowBevelTopObjects.HasValue)
                {
                    return mShowBevelTopObjects.Value;
                }
                return true;
            }
            set
            {
                mShowBevelTopObjects = value;
            }
        }

        public bool ShowBevelSideObjects
        {
            get
            {
                if (mShowBevelSideObjects.HasValue)
                {
                    return mShowBevelSideObjects.Value;
                }
                return true;
            }
            set
            {
                mShowBevelSideObjects = value;
            }
        }

        public bool ShowBevelBottomObjects
        {
            get
            {
                if (mShowBevelBottomObjects.HasValue)
                {
                    return mShowBevelBottomObjects.Value;
                }
                return true;
            }
            set
            {
                mShowBevelBottomObjects = value;
            }
        }

        public OffsetShapeCadParam OffsetInputCadParam
        {
            get
            {
                if (mOffsetInputCadParam == null)
                {
                    mOffsetInputCadParam = new OffsetShapeCadParam();
                }
                return mOffsetInputCadParam;
            }
            set
            {
                mOffsetInputCadParam = value;
            }
        }

        public RoundCornerLinesInputValues RoundCorner
        {
            get
            {
                if (mRoundCorner == null)
                {
                    mRoundCorner = RoundCornerLinesInputValues.DefaultSetting();
                }
                return mRoundCorner;
            }
            set
            {
                mRoundCorner = value;
            }
        }

        public ChamferInputValues Chamfer
        {
            get
            {
                if (mChamfer == null)
                {
                    mChamfer = ChamferInputValues.DefaultSetting();
                }
                return mChamfer;
            }
            set
            {
                mChamfer = value;
            }
        }

        public StepLinesInputValues StepLine
        {
            get
            {
                if (mStepLine == null)
                {
                    mStepLine = StepLinesInputValues.DefaultSetting();
                }
                return mStepLine;
            }
            set
            {
                mStepLine = value;
            }
        }

        public ScaleInputParam ScaleInput
        {
            get
            {
                if (mScaleInput == null)
                {
                    mScaleInput = new ScaleInputParam();
                }
                return mScaleInput;
            }
            set
            {
                mScaleInput = value;
            }
        }

        private Configuration()
        {
        }

        internal static Configuration CreateApplicationDefaults()
        {
            Configuration configuration = CreateSimulationDefaults();
            configuration.ShapesDisplayCount = 1;
            configuration.IsRulerVisible = true;
            configuration.IsReverseZoom = false;
            configuration.CuttingStrategy = CommonEnums.CuttingStrategy.Strategy2;
            configuration.XAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.InnerCuttingStrategy = CommonEnums.CuttingStrategy.Strategy5;
            configuration.InnerXAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.InnerYAxisDirection = CommonEnums.AxisDirection.Positive;
            configuration.PdfExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.ExcelExportSettings = PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.PointRadius = 0.3;
            configuration.EssiDistanceTolerance = 0.1;
            configuration.PipeDiameter = 100.0;
            string desktop = ApplicationPaths.DefaultUserDirectory();
            configuration.mOpenFileDialogFolderPath = desktop;
            configuration.mExportDirectoryPath = desktop;
            configuration.sheetStockHoldingDirectoryPath = desktop;
            return configuration;
        }

        public static void ValidateConfiguration()
        {
            try
            {
                Configuration configuration = GetConfiguration();
                if (configuration == null)
                {
                    return;
                }
                bool corrected = false;
                if (configuration.SheetWidth >= CommonConstants.MaximumSheetLength)
                {
                    configuration.SheetWidth = CommonConstants.DefaultSheetLength;
                    corrected = true;
                }
                if (configuration.SheetHeight >= CommonConstants.MaximumSheetHeight)
                {
                    configuration.SheetHeight = CommonConstants.DefaultSheetHeight;
                    corrected = true;
                }
                if (!string.IsNullOrEmpty(configuration.ExportDirectoryPath) && !Directory.Exists(configuration.ExportDirectoryPath))
                {
                    configuration.ExportDirectoryPath = ApplicationPaths.DefaultUserDirectory();
                    corrected = true;
                }
                if (configuration.LastNestingShapes != null && configuration.LastNestingShapes.Any())
                {
                    List<NestingShape> list = new();
                    foreach (NestingShape lastNestingShape in configuration.LastNestingShapes)
                    {
                        string shapeFilePath = lastNestingShape.ShapeFilePath;
                        if (File.Exists(shapeFilePath))
                        {
                            list.Add(lastNestingShape);
                        }
                    }
                    if (list.Count != configuration.LastNestingShapes.Count)
                    {
                        configuration.LastNestingShapes = list;
                        corrected = true;
                    }
                }
                string desktop = ApplicationPaths.DefaultUserDirectory();
                if (configuration.OpenFileDialogFolderPath != desktop && !Directory.Exists(configuration.OpenFileDialogFolderPath))
                {
                    configuration.OpenFileDialogFolderPath = desktop;
                    corrected = true;
                }
                if (corrected)
                {
                    Save(configuration);
                    SetAllSheetStockDetails();
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Error occured while validating configuration", exception_);
            }
        }

        public static void SetAllSheetStockDetails()
        {
            string text = ApplicationExtensions.SheetStockHoldingDirectory();
            List<string> list = Directory.GetFiles(text, string.Format("*{0}", ".SSH".ToLower())).ToList();
            foreach (string item in list)
            {
                SheetStockDetails sheetStockDetails = SerializationHelper.ProtoDeserialize<SheetStockDetails>(item);
                if (sheetStockDetails == null)
                {
                    continue;
                }
                Console.Write(sheetStockDetails.SheetFilePath);
                string directoryName = Path.GetDirectoryName(sheetStockDetails.SheetFilePath);
                if (!string.IsNullOrEmpty(directoryName) && !string.Equals(text, directoryName, StringComparison.InvariantCultureIgnoreCase))
                {
                    string fileName = Path.GetFileName(sheetStockDetails.SheetFilePath);
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        sheetStockDetails.SheetFilePath = Path.Combine(text, fileName);
                        SerializationHelper.ProtoSerialize(sheetStockDetails, item);
                    }
                }
            }
        }

        public static Configuration GetConfigurationByApplicationMode(CommonEnums.eApplicationMode currentApplicationMode)
        {
            switch (currentApplicationMode)
            {
                case CommonEnums.eApplicationMode.PipeCam:
                    ReadAndUpdateConfigFromLastJob(ConfigurationType.PIPE);
                    break;
                case CommonEnums.eApplicationMode.CAM:
                    ReadAndUpdateConfigFromLastJob(ConfigurationType.CAM);
                    break;
                case CommonEnums.eApplicationMode.CAD:
                    GetConfiguration().ActivateMeasurementContext();
                    break;
            }
            return GetConfiguration();
        }

        public static Configuration GetConfiguration()
        {
            if (objConfiguration != null)
            {
                return objConfiguration;
            }
            objConfiguration = LoadConfiguration();
            objConfiguration.ActivateMeasurementContext();
            objConfiguration.InitializeSettingsFromDB();
            return objConfiguration;
        }

        public static Configuration GetPipeConfiguration()
        {
            if (objPipeConfiguration != null)
            {
                return objPipeConfiguration;
            }
            objPipeConfiguration = LoadPipeConfiguration();
            return objPipeConfiguration;
        }

        public static Configuration GetCAMConfiguration()
        {
            if (objCAMConfiguration != null)
            {
                return objCAMConfiguration;
            }
            objCAMConfiguration = LoadCAMConfiguration();
            return objCAMConfiguration;
        }

        public static void CopyOld(Configuration source, Configuration destination)
        {
            destination.AcquiredSnapPointColor = source.AcquiredSnapPointColor;
            destination.AllowLeadOutsideSheet = source.AllowLeadOutsideSheet;
            destination.AlternativeLeadSettings = source.AlternativeLeadSettings;
            destination.BackgroundColor = source.BackgroundColor;
            destination.BevelPiercingHoleColor = source.BevelPiercingHoleColor;
            destination.BevelSetting = source.BevelSetting;
            destination.BottomBevelColor = source.BottomBevelColor;
            destination.CADMouseRightClickTipShow = source.CADMouseRightClickTipShow;
            destination.CAMMouseRightClickTipShow = source.CAMMouseRightClickTipShow;
            destination.Chamfer = source.Chamfer;
            destination.CommonCutStrategy = source.CommonCutStrategy;
            destination.ConnectPartOffset = source.ConnectPartOffset;
            destination.ConvertToArcsTolerance = source.ConvertToArcsTolerance;
            destination.CrossHairLinesColor = source.CrossHairLinesColor;
            destination.CurrentLanguage = source.CurrentLanguage;
            destination.CutEdgeColor = source.CutEdgeColor;
            destination.CuttingOffset = source.CuttingOffset;
            destination.CuttingStrategy = source.CuttingStrategy;
            destination.DefaultLeadSettings = source.DefaultLeadSettings.Clone();
            destination.DimensionColor = source.DimensionColor;
            destination.DistanceBetweenShapes = source.DistanceBetweenShapes;
            destination.DoNotShowUseManualLeadInLeadOutSettingsWarning = source.DoNotShowUseManualLeadInLeadOutSettingsWarning;
            destination.DoNotUseLeadCuttingOffsetFromDatabase = source.DoNotUseLeadCuttingOffsetFromDatabase;
            destination.DoNotUseMicroJointThicknessFromDatabase = source.DoNotUseMicroJointThicknessFromDatabase;
            destination.DrawingColor = source.DrawingColor;
            destination.EssiDistanceTolerance = source.EssiDistanceTolerance;
            destination.ExportDirectoryPath = source.ExportDirectoryPath;
            destination.ExportFileNumber = source.ExportFileNumber;
            destination.FirstRotation = source.FirstRotation;
            destination.FourthRotation = source.FourthRotation;
            destination.GenerateLeadOppositeToCuttingStrategy = source.GenerateLeadOppositeToCuttingStrategy;
            destination.GuideLineColor = source.GuideLineColor;
            destination.HorizontalScanDistance = source.HorizontalScanDistance;
            destination.InnerCuttingStrategy = source.InnerCuttingStrategy;
            destination.InnerXAxisDirection = source.InnerXAxisDirection;
            destination.InnerYAxisDirection = source.InnerYAxisDirection;
            destination.InvalidRemnantColor = source.InvalidRemnantColor;
            destination.IsAdminUseOnly = source.IsAdminUseOnly;
            destination.IsCrossHairLinesVisible = source.IsCrossHairLinesVisible;
            destination.IsFillPartsWithColor = source.IsFillPartsWithColor;
            destination.IsHardwareFailed = source.IsHardwareFailed;
            destination.IsLaserMachine = source.IsLaserMachine;
            destination.IsMute = source.IsMute;
            destination.IsReverseZoom = source.IsReverseZoom;
            destination.IsRulerVisible = source.IsRulerVisible;
            if (!source.LastNestingShapes.IsNullOrEmpty())
            {
                destination.LastNestingShapes = new List<NestingShape>(source.LastNestingShapes);
            }
            destination.LastNestingShapes = source.LastNestingShapes;
            destination.LeadInColor = source.LeadInColor;
            destination.LeadInOutThickness = source.LeadInOutThickness;
            destination.LeadOutColor = source.LeadOutColor;
            destination.LoopSetting = source.LoopSetting;
            destination.MachineId = source.MachineId;
            destination.MarkigOptionValueSetting = source.MarkigOptionValueSetting;
            destination.MarkingColor = source.MarkingColor;
            destination.MaterialId = source.MaterialId;
            destination.MaterialThicknessId = source.MaterialThicknessId;
            destination.MaterialTypeId = source.MaterialTypeId;
            destination.mMeasurementUnit = source.MeasurementUnit;
            destination.MicroJointLength = source.MicroJointLength;
            destination.NoOfRotations = source.NoOfRotations;
            destination.NotCutEdgeColor = source.NotCutEdgeColor;
            destination.OffsetInputCadParam = source.OffsetInputCadParam;
            destination.OpenFileDialogFolderPath = source.OpenFileDialogFolderPath;
            destination.OpenShapeColor = source.OpenShapeColor;
            destination.OutputFilePrefix = source.OutputFilePrefix;
            destination.PdfExportSettings = source.PdfExportSettings;
            destination.PiercingHoleColor = source.PiercingHoleColor;
            destination.PipeDiameter = source.PipeDiameter;
            destination.PointRadius = source.PointRadius;
            destination.ReduceNodesTolerance = source.ReduceNodesTolerance;
            destination.RemnantColor = source.RemnantColor;
            destination.RotationAngle = source.RotationAngle;
            destination.RoundCorner = source.RoundCorner;
            destination.RoundESSI = source.RoundESSI;
            destination.RulerStyle = source.RulerStyle;
            destination.ScaleInput = source.ScaleInput;
            destination.SecondRotation = source.SecondRotation;
            destination.SelectedObjectColor = source.SelectedObjectColor;
            destination.ShapesDisplayCount = source.ShapesDisplayCount;
            destination.SheetBottomMargin = source.SheetBottomMargin;
            destination.SheetHeight = source.SheetHeight;
            destination.SheetLeftMargin = source.SheetLeftMargin;
            destination.SheetPosition = source.SheetPosition;
            destination.SheetRightMargin = source.SheetRightMargin;
            destination.SheetTopMargin = source.SheetTopMargin;
            destination.SheetWidth = source.SheetWidth;
            destination.ShowBevelBottomObjects = source.ShowBevelBottomObjects;
            destination.ShowBevelSideObjects = source.ShowBevelSideObjects;
            destination.ShowBevelTopObjects = source.ShowBevelTopObjects;
            destination.SimulationKerf = source.SimulationKerf;
            destination.SimulationKerfIsReal = source.SimulationKerfIsReal;
            destination.SnapPointColor = source.SnapPointColor;
            destination.SnapPointSettings = source.SnapPointSettings;
            destination.StepLine = source.StepLine;
            destination.SuppressHardwareFailWarning = source.SuppressHardwareFailWarning;
            destination.ThirdRotation = source.ThirdRotation;
            destination.ToleranceValue = source.ToleranceValue;
            destination.ToolPathColor = source.ToolPathColor;
            destination.TopBevelColor = source.TopBevelColor;
            destination.TrackLineColor = source.TrackLineColor;
            destination.UITheme = source.UITheme;
            destination.UseLeadSettingsFromDatabase = source.UseLeadSettingsFromDatabase;
            destination.UseManualLeadInLeadOutSettings = source.UseManualLeadInLeadOutSettings;
            destination.UseOffsetFromDatabase = source.UseOffsetFromDatabase;
            destination.VerticalScanDistance = source.VerticalScanDistance;
            destination.XAxisDirection = source.XAxisDirection;
            destination.YAxisDirection = source.YAxisDirection;
            destination.ZeroPiercingHoleColor = source.ZeroPiercingHoleColor;
            destination.ZoomFactor = source.ZoomFactor;
        }

        private static void CopyCommonConfigValues(Configuration source, Configuration destination)
        {
            destination.ConnectPartOffset = source.ConnectPartOffset;
            destination.AcquiredSnapPointColor = source.AcquiredSnapPointColor;
            destination.AllowLeadOutsideSheet = source.AllowLeadOutsideSheet;
            destination.AlternativeLeadSettings = source.AlternativeLeadSettings;
            destination.BackgroundColor = source.BackgroundColor;
            destination.BevelPiercingHoleColor = source.BevelPiercingHoleColor;
            destination.BevelSetting = source.BevelSetting;
            destination.BottomBevelColor = source.BottomBevelColor;
            destination.CADMouseRightClickTipShow = source.CADMouseRightClickTipShow;
            destination.CAMMouseRightClickTipShow = source.CAMMouseRightClickTipShow;
            destination.Chamfer = source.Chamfer;
            destination.CommonCutStrategy = source.CommonCutStrategy;
            destination.ConvertToArcsTolerance = source.ConvertToArcsTolerance;
            destination.CrossHairLinesColor = source.CrossHairLinesColor;
            destination.CurrentLanguage = source.CurrentLanguage;
            destination.CutEdgeColor = source.CutEdgeColor;
            destination.CuttingStrategy = source.CuttingStrategy;
            destination.DefaultLeadSettings = source.DefaultLeadSettings.Clone();
            destination.DimensionColor = source.DimensionColor;
            destination.DistanceBetweenShapes = source.DistanceBetweenShapes;
            destination.DoNotShowUseManualLeadInLeadOutSettingsWarning = source.DoNotShowUseManualLeadInLeadOutSettingsWarning;
            destination.DoNotUseLeadCuttingOffsetFromDatabase = source.DoNotUseLeadCuttingOffsetFromDatabase;
            destination.DoNotUseMicroJointThicknessFromDatabase = source.DoNotUseMicroJointThicknessFromDatabase;
            destination.DrawingColor = source.DrawingColor;
            destination.EssiDistanceTolerance = source.EssiDistanceTolerance;
            destination.ExportDirectoryPath = source.ExportDirectoryPath;
            destination.ExportFileNumber = source.ExportFileNumber;
            destination.FirstRotation = source.FirstRotation;
            destination.FourthRotation = source.FourthRotation;
            destination.GenerateLeadOppositeToCuttingStrategy = source.GenerateLeadOppositeToCuttingStrategy;
            destination.GuideLineColor = source.GuideLineColor;
            destination.HorizontalScanDistance = source.HorizontalScanDistance;
            destination.InnerCuttingStrategy = source.InnerCuttingStrategy;
            destination.InnerXAxisDirection = source.InnerXAxisDirection;
            destination.InnerYAxisDirection = source.InnerYAxisDirection;
            destination.InvalidRemnantColor = source.InvalidRemnantColor;
            destination.IsAdminUseOnly = source.IsAdminUseOnly;
            destination.IsCrossHairLinesVisible = source.IsCrossHairLinesVisible;
            destination.IsFillPartsWithColor = source.IsFillPartsWithColor;
            destination.IsHardwareFailed = source.IsHardwareFailed;
            destination.IsMute = source.IsMute;
            destination.IsReverseZoom = source.IsReverseZoom;
            destination.IsRulerVisible = source.IsRulerVisible;
            destination.LeadInColor = source.LeadInColor;
            destination.LeadInOutThickness = source.LeadInOutThickness;
            destination.LeadOutColor = source.LeadOutColor;
            destination.LoopSetting = source.LoopSetting;
            destination.MarkigOptionValueSetting = source.MarkigOptionValueSetting;
            destination.MarkingColor = source.MarkingColor;
            destination.mMeasurementUnit = source.MeasurementUnit;
            destination.MicroJointLength = source.MicroJointLength;
            destination.NoOfRotations = source.NoOfRotations;
            destination.NotCutEdgeColor = source.NotCutEdgeColor;
            destination.OffsetInputCadParam = source.OffsetInputCadParam;
            destination.OpenFileDialogFolderPath = source.OpenFileDialogFolderPath;
            destination.OpenShapeColor = source.OpenShapeColor;
            destination.OutputFilePrefix = source.OutputFilePrefix;
            destination.PdfExportSettings = source.PdfExportSettings;
            destination.ExcelExportSettings = source.ExcelExportSettings;
            destination.PiercingHoleColor = source.PiercingHoleColor;
            destination.PointRadius = source.PointRadius;
            destination.ReduceNodesTolerance = source.ReduceNodesTolerance;
            destination.RemnantColor = source.RemnantColor;
            destination.RotationAngle = source.RotationAngle;
            destination.RoundCorner = source.RoundCorner;
            destination.RoundESSI = source.RoundESSI;
            destination.RulerStyle = source.RulerStyle;
            destination.ScaleInput = source.ScaleInput;
            destination.SecondRotation = source.SecondRotation;
            destination.SelectedObjectColor = source.SelectedObjectColor;
            destination.ShapesDisplayCount = source.ShapesDisplayCount;
            destination.ShowBevelBottomObjects = source.ShowBevelBottomObjects;
            destination.ShowBevelSideObjects = source.ShowBevelSideObjects;
            destination.ShowBevelTopObjects = source.ShowBevelTopObjects;
            destination.SimulationKerfIsReal = source.SimulationKerfIsReal;
            destination.SnapPointColor = source.SnapPointColor;
            destination.SnapPointSettings = source.SnapPointSettings;
            destination.StepLine = source.StepLine;
            destination.SuppressHardwareFailWarning = source.SuppressHardwareFailWarning;
            destination.ThirdRotation = source.ThirdRotation;
            destination.ToleranceValue = source.ToleranceValue;
            destination.ToolPathColor = source.ToolPathColor;
            destination.TopBevelColor = source.TopBevelColor;
            destination.TrackLineColor = source.TrackLineColor;
            destination.UITheme = source.UITheme;
            destination.UseLeadSettingsFromDatabase = source.UseLeadSettingsFromDatabase;
            destination.UseManualLeadInLeadOutSettings = source.UseManualLeadInLeadOutSettings;
            destination.UseOffsetFromDatabase = source.UseOffsetFromDatabase;
            destination.VerticalScanDistance = source.VerticalScanDistance;
            destination.ZeroPiercingHoleColor = source.ZeroPiercingHoleColor;
            destination.ZoomFactor = source.ZoomFactor;
            destination.PipeCAxis = source.PipeCAxis;
            destination.IsNewTorch = source.IsNewTorch;
            destination.SheetStockHoldingDirectoryPath = source.SheetStockHoldingDirectoryPath;
            destination.EssiCodeXYTolerance = source.EssiCodeXYTolerance;
        }

        private static void CopyCommonJobConfigs(Configuration sourcePipeConfig, Configuration destinationConfig)
        {
            destinationConfig.MachineId = sourcePipeConfig.MachineId;
            destinationConfig.MaterialId = sourcePipeConfig.MaterialId;
            destinationConfig.MaterialTypeId = sourcePipeConfig.MaterialTypeId;
            destinationConfig.MaterialThicknessId = sourcePipeConfig.MaterialThicknessId;
            destinationConfig.PipeDiameter = sourcePipeConfig.PipeDiameter;
            destinationConfig.SheetHeight = sourcePipeConfig.SheetHeight;
            destinationConfig.SheetWidth = sourcePipeConfig.SheetWidth;
        }

        public static void CopyPipeConfig(Configuration sourcePipeConfig, Configuration destinationConfig)
        {
            CopyCommonJobConfigs(sourcePipeConfig, destinationConfig);
            destinationConfig.DistanceBetweenShapes = sourcePipeConfig.DistanceBetweenShapes;
            destinationConfig.SheetRightMargin = sourcePipeConfig.SheetRightMargin;
            destinationConfig.SheetLeftMargin = sourcePipeConfig.SheetLeftMargin;
            destinationConfig.SheetTopMargin = 0.0;
            destinationConfig.SheetBottomMargin = 0.0;
            destinationConfig.XAxisDirection = sourcePipeConfig.XAxisDirection;
            destinationConfig.YAxisDirection = sourcePipeConfig.YAxisDirection;
            destinationConfig.IsLaserMachine = sourcePipeConfig.IsLaserMachine;
            if (!sourcePipeConfig.LastNestingShapes.IsNullOrEmpty() && destinationConfig.LastNestingShapes.IsNullOrEmpty())
            {
                destinationConfig.LastNestingShapes = new List<NestingShape>(sourcePipeConfig.LastNestingShapes);
            }
            destinationConfig.LastNestingShapes = sourcePipeConfig.LastNestingShapes;
            destinationConfig.CuttingOffset = 0.0;
            destinationConfig.SimulationKerfIsReal = sourcePipeConfig.SimulationKerfIsReal;
            destinationConfig.SimulationKerf = sourcePipeConfig.SimulationKerfIsReal ? 0.0 : sourcePipeConfig.SimulationKerf;
            destinationConfig.PipeZeroLeadInOut = sourcePipeConfig.PipeZeroLeadInOut;
            if (destinationConfig.PipeZeroLeadInOut)
            {
                destinationConfig.UseManualLeadInLeadOutSettings = true;
            }
            destinationConfig.DAngleIncreaseByValue = sourcePipeConfig.DAngleIncreaseByValue;
            destinationConfig.MergeLinesHavingSameDAngle = sourcePipeConfig.MergeLinesHavingSameDAngle;
        }

        public static void CopyCAMConfig(Configuration sourceCAMConfig, Configuration destinationConfig)
        {
            CopyCommonJobConfigs(sourceCAMConfig, destinationConfig);
            destinationConfig.DistanceBetweenShapes = sourceCAMConfig.DistanceBetweenShapes;
            destinationConfig.SheetRightMargin = sourceCAMConfig.SheetRightMargin;
            destinationConfig.SheetLeftMargin = sourceCAMConfig.SheetLeftMargin;
            destinationConfig.SheetTopMargin = sourceCAMConfig.SheetTopMargin;
            destinationConfig.SheetBottomMargin = sourceCAMConfig.SheetBottomMargin;
            destinationConfig.XAxisDirection = sourceCAMConfig.XAxisDirection;
            destinationConfig.YAxisDirection = sourceCAMConfig.YAxisDirection;
            destinationConfig.CuttingStrategy = sourceCAMConfig.CuttingStrategy;
            destinationConfig.InnerCuttingStrategy = sourceCAMConfig.InnerCuttingStrategy;
            destinationConfig.InnerXAxisDirection = sourceCAMConfig.InnerXAxisDirection;
            destinationConfig.InnerYAxisDirection = sourceCAMConfig.InnerYAxisDirection;
            destinationConfig.CommonCutStrategy = sourceCAMConfig.CommonCutStrategy;
            destinationConfig.IsLaserMachine = sourceCAMConfig.IsLaserMachine;
            if (!sourceCAMConfig.LastNestingShapes.IsNullOrEmpty() && destinationConfig.LastNestingShapes.IsNullOrEmpty())
            {
                destinationConfig.LastNestingShapes = new List<NestingShape>(sourceCAMConfig.LastNestingShapes);
            }
            destinationConfig.LastNestingShapes = sourceCAMConfig.LastNestingShapes;
            destinationConfig.PipeZeroLeadInOut = false;
            destinationConfig.UseManualLeadInLeadOutSettings = sourceCAMConfig.UseManualLeadInLeadOutSettings;
            destinationConfig.UseOffsetFromDatabase = sourceCAMConfig.UseOffsetFromDatabase;
            destinationConfig.CuttingOffset = sourceCAMConfig.CuttingOffset;
            destinationConfig.SimulationKerfIsReal = sourceCAMConfig.SimulationKerfIsReal;
            destinationConfig.SimulationKerf = sourceCAMConfig.SimulationKerfIsReal ? sourceCAMConfig.CuttingOffset : sourceCAMConfig.SimulationKerf;
        }

        public static void ReadAndUpdateConfigFromLastJob(ConfigurationType configType)
        {
            switch (configType)
            {
                case ConfigurationType.CAM:
                    ReadCAMConfigAndUpdateCommonConfig();
                    break;
                case ConfigurationType.PIPE:
                    ReadPipeCAMConfigAndUpdateCommonConfig();
                    break;
                case ConfigurationType.CAD:
                    break;
            }
        }

        public static void ReadCAMConfigAndUpdateCommonConfig()
        {
            Configuration cAMConfiguration = GetCAMConfiguration();
            if (cAMConfiguration != null)
            {
                Configuration configuration = GetConfiguration();
                ConfigurationOverrides.ApplySessionValues(ConfigurationFileName, configuration, CreateApplicationDefaults(),
                    () =>
                    {
                        configuration.ActivateMeasurementContext();
                        CopyCAMConfig(cAMConfiguration.JobValuesInUnit(configuration.MeasurementUnit), configuration);
                        configuration.RefreshCamJobFromCatalog();
                    });
            }
        }

        public static void ReadPipeCAMConfigAndUpdateCommonConfig()
        {
            Configuration pipeConfiguration = GetPipeConfiguration();
            if (pipeConfiguration != null)
            {
                Configuration configuration = GetConfiguration();
                ConfigurationOverrides.ApplySessionValues(ConfigurationFileName, configuration, CreateApplicationDefaults(),
                    () =>
                    {
                        configuration.ActivateMeasurementContext();
                        CopyPipeConfig(pipeConfiguration.JobValuesInUnit(configuration.MeasurementUnit), configuration);
                    });
            }
        }

        public static void ReadAndUpdateLastJobConfig()
        {
            switch (ApplicationInfo.ApplicationMode)
            {
                case CommonEnums.eApplicationMode.CAM:
                    {
                        Configuration configuration = GetConfiguration();
                        Configuration pipeConfiguration = GetCAMConfiguration();
                        if (pipeConfiguration != null)
                        {
                            SaveCommonConfig(configuration, pipeConfiguration);
                            CopyCAMConfig(configuration, pipeConfiguration);
                            SaveCamconfig(pipeConfiguration);
                        }
                        break;
                    }
                case CommonEnums.eApplicationMode.PipeCam:
                    {
                        Configuration configuration = GetConfiguration();
                        Configuration pipeConfiguration = GetPipeConfiguration();
                        if (pipeConfiguration != null)
                        {
                            SaveCommonConfig(configuration, pipeConfiguration);
                            CopyPipeConfig(configuration, pipeConfiguration);
                            SavePipeconfig(pipeConfiguration);
                        }
                        break;
                    }
                case CommonEnums.eApplicationMode.CAD:
                case CommonEnums.eApplicationMode.PipeCad:
                    break;
            }
        }

        private static void SaveCommonConfig(Configuration config, Configuration destinationConfig)
        {
            CopyCommonConfigValues(config, destinationConfig);
        }

        public static Configuration GetConfigurationCloned() => Clone();

        public static Configuration Clone()
        {
            Configuration current = GetConfiguration();
            return Serializer.DeepClone(current);
        }

        private static Configuration CreateCadDefaults() =>
            ReadPreferences(ConfigurationFileName, CreateApplicationDefaults);

        private static Configuration CreatePipeDefaults()
        {
            Configuration configuration = CreateCadDefaults();
            double units = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            int digits = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? 2 : 0;
            configuration.SheetHeight = configuration.PipeDiameter * Math.PI;
            configuration.SheetWidth = 800.0 * units;
            configuration.SheetLeftMargin = Math.Round(50.0 * units, digits);
            configuration.SheetRightMargin = Math.Round(5.0 * units, digits);
            configuration.DistanceBetweenShapes = Math.Round(50.0 * units, digits);
            configuration.LastNestingShapes = null;
            configuration.XAxisDirection = CommonEnums.AxisDirection.Negetive;
            configuration.YAxisDirection = CommonEnums.AxisDirection.Positive;
            return configuration;
        }

        private static Configuration CreateCamDefaults()
        {
            Configuration configuration = CreateCadDefaults();
            double units = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            int digits = configuration.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH ? 2 : 0;
            double margin = Math.Round(5.0 * units, digits);
            configuration.SheetHeight = CommonConstants.DefaultSheetHeight * units;
            configuration.SheetWidth = CommonConstants.DefaultSheetLength * units;
            configuration.SheetLeftMargin = margin;
            configuration.SheetRightMargin = margin;
            configuration.SheetTopMargin = margin;
            configuration.SheetBottomMargin = margin;
            configuration.DistanceBetweenShapes = margin;
            configuration.LastNestingShapes = null;
            return configuration;
        }

        private static Configuration LoadConfiguration() => LoadSettings(ConfigurationFileName, CreateApplicationDefaults);
        private static Configuration LoadPipeConfiguration() => LoadSettings(PipeConfigurationFileName, CreatePipeDefaults);
        private static Configuration LoadCAMConfiguration() => LoadSettings(CAMConfigurationFileName, CreateCamDefaults);

        private static Configuration ReadPreferences(string path, Func<Configuration> defaults)
        {
            try
            {
                return ConfigurationOverrides.Load(path, defaults);
            }
            catch (Exception error) when (IsSettingsStorageException(error))
            {
                ExceptionHelper.LogError(error);
                return defaults();
            }
        }

        private static Configuration LoadSettings(string path, Func<Configuration> defaults) =>
            InitializeLoadedSettings(ReadPreferences(path, defaults));

        private static Configuration InitializeLoadedSettings(Configuration configuration)
        {
            configuration.PdfExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.ExcelExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
            configuration.Validate();
            return configuration;
        }

        private void Validate()
        {
            if (mDefaultLeadSettings == null)
            {
                mDefaultLeadSettings = new LeadSettings();
            }
            if (mAlternativeLeadSettings == null)
            {
                mAlternativeLeadSettings = new LeadSettings();
            }
            if (mEssiDistanceTolerance == 0.0)
            {
                mEssiDistanceTolerance = 0.1;
            }
        }

        public void SetMeasurementValues()
        {
            CommonConstants.SetMMScan(MeasurementUnit);
            ConvertMeasurementValues();
        }

        internal void SetDraftMeasurementUnit(CommonEnums.eMeasurementUnit unit)
        {
            if (mMeasurementUnit != unit)
            {
                mMeasurementUnit = unit;
                mMUnitConverter.CurrentMeasurementUnit = unit;
                ConvertMeasurementValues();
            }
        }

        private void ConvertMeasurementValues()
        {
            mToleranceValue = mMUnitConverter.GetConvertedValue(mToleranceValue, 1, 3);
            mReduceNodesTolerance = mMUnitConverter.GetConvertedValue(mReduceNodesTolerance, 1, 3);
            mConvertToArcsTolerance = mMUnitConverter.GetConvertedValue(mConvertToArcsTolerance, 1, 3);
            mConnectPartOffset = mMUnitConverter.GetConvertedValue(mConnectPartOffset);
            double double_ = mCuttingOffset;
            mCuttingOffset = mMUnitConverter.GetConvertedValue(mCuttingOffset);
            if (MeasurementUnit == CommonEnums.eMeasurementUnit.INCH && mCuttingOffset.EqualsInPrecision4(0.0))
            {
                mCuttingOffset = ConfigMeasurementUnitConverter.MmToInch(double_, 3);
            }
            mDistanceBetweenShapes = mMUnitConverter.GetConvertedValue(mDistanceBetweenShapes);
            mdblHorizontalScanningDistance = mMUnitConverter.GetConvertedValue(mdblHorizontalScanningDistance);
            mdblVerticalScanningDistance = (mMUnitConverter.CurrentMeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394;
            DefaultLeadSettings.method_0(mMUnitConverter);
            AlternativeLeadSettings.method_0(mMUnitConverter);
            mSheetHeight = mMUnitConverter.GetConvertedValue(mSheetHeight);
            mSheetWidth = mMUnitConverter.GetConvertedValue(mSheetWidth);
            mSheetLeftMargin = mMUnitConverter.GetConvertedValue(mSheetLeftMargin);
            mSheetRightMargin = mMUnitConverter.GetConvertedValue(mSheetRightMargin);
            mSheetTopMargin = mMUnitConverter.GetConvertedValue(mSheetTopMargin);
            mSheetBottomMargin = mMUnitConverter.GetConvertedValue(mSheetBottomMargin);
            mPipeDiameter = mMUnitConverter.GetConvertedValue(mPipeDiameter);
            mLoopSetting.Radius = mMUnitConverter.GetConvertedValue(mLoopSetting.Radius);
            BevelSetting.WorkDistance = mMUnitConverter.GetConvertedValue(BevelSetting.WorkDistance);
            if (SnapPointSettings != null)
            {
                SnapPointSettings.PolarDistance = mMUnitConverter.GetConvertedValue(SnapPointSettings.PolarDistance, 1, 3);
            }
            MarkigOptionValueSetting.method_0(mMUnitConverter);
            mPointRadius = mMUnitConverter.GetConvertedValue(mPointRadius, 1, 3);
            mPipeSegmentLength = mMUnitConverter.GetConvertedValue(mPipeSegmentLength, 1, 3);
            mOffsetInputCadParam.OffsetBy = mMUnitConverter.GetConvertedValue(mOffsetInputCadParam.OffsetBy);
        }

        public static void Save(Configuration conf, bool isSimulationApp = false, bool isCreateConfiguration = false)
        {
            try
            {
                if (!isCreateConfiguration && !isSimulationApp)
                {
                    conf.IsMute = GetConfiguration().IsMute;
                }
                ConfigurationOverrides.Save(ConfigurationFileName, conf, CreateApplicationDefaults());
                objConfiguration = conf;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void SavePipeconfig(Configuration conf)
        {
            try
            {
                ConfigurationOverrides.Save(PipeConfigurationFileName, conf, CreatePipeDefaults());
                objPipeConfiguration = conf;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void SaveCamconfig(Configuration conf)
        {
            try
            {
                ConfigurationOverrides.Save(CAMConfigurationFileName, conf, CreateCamDefaults());
                objCAMConfiguration = conf;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static Configuration Load()
        {
            return GetConfiguration();
        }

        private void ActivateMeasurementContext()
        {
            CommonConstants.SetMMScan(MeasurementUnit);
            ActivateMaterialCatalog();
        }

        private void InitializeSettingsFromDB()
        {
            if (UseLeadSettingsFromDatabase)
            {
                DefaultLeadSettings.InitializeSettingsFromDB(MaterialThicknessId, bool_0: false, IsLaserMachine);
                AlternativeLeadSettings.InitializeSettingsFromDB(MaterialThicknessId, bool_0: true, IsLaserMachine);
            }
            if (!UseOffsetFromDatabase)
            {
                SetLeadCuttingOffset(CuttingOffset);
                return;
            }
            CuttingOffset = ReadCatalogCuttingOffset();
        }

        private void RefreshCamJobFromCatalog()
        {
            InitializeSettingsFromDB();
            if (SimulationKerfIsReal)
            {
                SimulationKerf = CuttingOffset;
            }
            if (!DoNotUseMicroJointThicknessFromDatabase)
            {
                MicroJointLength = new MaterialThickness().GetMicroJointThicknessValueByThicknessIdAndTypeId(
                    MaterialTypeId, MaterialThicknessId);
            }
        }

        [ProtoBeforeDeserialization]
        private void OnBeforeProtoDeserilization()
        {
            mReduceNodesTolerance = 0.1;
            mConvertToArcsTolerance = 0.5 * CommonConstants.MMScan;
            mZoomFactor = 20;
            mUseOffsetFromDatabase = false;
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            mReduceNodesTolerance = 0.1;
            mConvertToArcsTolerance = 0.5 * CommonConstants.MMScan;
            mZoomFactor = 20;
        }

        [ProtoAfterDeserialization]
        private void OnProtoAfterDeserialization()
        {
            mPipeSegmentLength = (mPipeSegmentLength == 0.0) ? (2.0 * CommonConstants.MMScan) : mPipeSegmentLength;
            if (LastNestingShapes != null)
            {
                foreach (NestingShape lastNestingShape in LastNestingShapes)
                {
                    if (lastNestingShape.Notes == null)
                    {
                        lastNestingShape.Notes = new ExtraInfo
                        {
                            Note = string.Empty,
                            Note1 = string.Empty
                        };
                    }
                }
            }
            if (defaultSaveFileTypeExtension == CommonEnums.FileExtension.DXF)
            {
                defaultSaveFileTypeExtension = CommonEnums.FileExtension.ESSI_PDF;
            }
        }

        private void SetLeadCuttingOffset(double cuttingOffset)
        {
            if (cuttingOffset.EqualsInPrecision4(0.0))
            {
                mLeadCuttingOffset = new MaterialThickness().GetOffSetValueforSelectedThicknessId(MaterialThicknessId).ConvertToDouble();
            }
            else
            {
                mLeadCuttingOffset = cuttingOffset;
            }
        }

        private double GetValidHeight(double height)
        {
            return GetValidValue(height, 1500.0);
        }

        private double GetValidWidth(double width)
        {
            return GetValidValue(width, 3000.0);
        }

        private double GetValidValue(double input, double defaultValueInMM)
        {
            if (double.IsInfinity(input))
            {
                return defaultValueInMM * CommonConstants.MMScan;
            }
            if (ApplicationInfo.IsPipeCAM())
            {
                return RoundUp(input, 2);
            }
            return input.Round(2);
        }

        private double RoundUp(double input, int places)
        {
            double num = Math.Pow(10.0, Convert.ToDouble(places));
            return Math.Ceiling(input * num) / num;
        }

        public int GetRulerSize()
        {
            return RulerStyle switch
            {
                CommonEnums.RulerStyle.Thin => 30,
                CommonEnums.RulerStyle.Thick => 50,
                _ => 50,
            };
        }

        internal static void UnitConversionForAllByCurrentUnit(CommonEnums.eMeasurementUnit currentUnit)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
            {
                ExplictUnitconversionForCAMConfig(currentUnit);
            }
            else if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.CAM)
            {
                ExplictUnitconversionForPIPECAMConfig(currentUnit);
            }
            else if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.CAD)
            {
                ExplictUnitconversionForPIPECAMConfig(currentUnit);
                ExplictUnitconversionForCAMConfig(currentUnit);
            }
        }

        private static void ExplictUnitconversionForCAMConfig(CommonEnums.eMeasurementUnit currentUnit)
        {
            Configuration cAMConfiguration = GetCAMConfiguration();
            Configuration configuration = GetConfiguration();
            if (configuration != null)
            {
                if (currentUnit != cAMConfiguration.MeasurementUnit)
                {
                    ConvertJobConfigValues(cAMConfiguration, currentUnit);
                }
                CopyCommonConfigValues(configuration, cAMConfiguration);
                SaveCamconfig(cAMConfiguration);
            }
        }

        private static void ConvertJobConfigValues(Configuration configuration, CommonEnums.eMeasurementUnit currentUnit)
        {
            configuration.SetMeasurementValuesForAllModes(currentUnit);
        }

        private Configuration JobValuesInUnit(CommonEnums.eMeasurementUnit unit)
        {
            if (MeasurementUnit == unit)
            {
                return this;
            }
            Configuration copy = Serializer.DeepClone(this);
            ConvertJobConfigValues(copy, unit);
            copy.mMeasurementUnit = unit;
            return copy;
        }

        private void SetMeasurementValuesForAllModes(CommonEnums.eMeasurementUnit currentUnit)
        {
            mMUnitConverter.CurrentMeasurementUnit = currentUnit;
            mDistanceBetweenShapes = mMUnitConverter.GetConvertedValue(mDistanceBetweenShapes);
            mSheetHeight = mMUnitConverter.GetConvertedValue(mSheetHeight);
            mSheetWidth = mMUnitConverter.GetConvertedValue(mSheetWidth);
            mSheetLeftMargin = mMUnitConverter.GetConvertedValue(mSheetLeftMargin);
            mSheetRightMargin = mMUnitConverter.GetConvertedValue(mSheetRightMargin);
            mSheetTopMargin = mMUnitConverter.GetConvertedValue(mSheetTopMargin);
            mSheetBottomMargin = mMUnitConverter.GetConvertedValue(mSheetBottomMargin);
            mPipeDiameter = mMUnitConverter.GetConvertedValue(mPipeDiameter);
            mCuttingOffset = mMUnitConverter.GetConvertedValue(mCuttingOffset);
        }

        private static void ExplictUnitconversionForPIPECAMConfig(CommonEnums.eMeasurementUnit currentUnit)
        {
            Configuration pipeConfiguration = GetPipeConfiguration();
            Configuration configuration = GetConfiguration();
            if (configuration != null)
            {
                if (currentUnit != pipeConfiguration.MeasurementUnit)
                {
                    ConvertJobConfigValues(pipeConfiguration, currentUnit);
                }
                CopyCommonConfigValues(configuration, pipeConfiguration);
                SavePipeconfig(pipeConfiguration);
            }
        }
    }
}
