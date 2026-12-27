using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.Storage;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed partial class Configuration
    {
        public enum ConfigurationType
        {
            CAD,
            CAM,
            PIPE
        }

        private static Configuration? objConfiguration;
        private static Configuration? objPipeConfiguration;

        private static Configuration? objCAMConfiguration;

        private static string strConfigurationFileName = string.Empty;

        private static string strCadConfigurationFileName = string.Empty;

        private static string strPipeConfigurationFileName = string.Empty;

        private static string strCamConfigurationFileName = string.Empty;
        [ProtoMember(60, AsReference = true)]
        private readonly ConfigMeasurementUnitConverter mMUnitConverter = new();
        [ProtoMember(62, AsReference = true)]
        private PdfExportSettings? mPdfExportSettings;
        [ProtoMember(66)]
        private double mPointRadius = 0.3;

        [ProtoMember(67)]
        private double mMicroJointLength = 5.0;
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
        private RoundCornerLinesInputValues? mRoundCorner;

        [ProtoMember(80, AsReference = true)]
        private ChamferInputValues? mChamfer;

        [ProtoMember(81, AsReference = true)]
        private StepLinesInputValues? mStepLine;

        [ProtoMember(82, AsReference = true)]
        private ScaleInputParam? mScaleInput;

        [ProtoMember(83)]
        private bool? mCADMouseRightClickTipShow;

        [ProtoMember(84)]
        private bool? mCAMMouseRightClickTipShow;

        [ProtoMember(85)]
        private string mOpenFileDialogFolderPath = string.Empty;

        [ProtoMember(86)]
        private int mZoomFactor = 20;
        [ProtoMember(90)]
        private string mExportDirectoryPath = string.Empty;

        [ProtoMember(91)]
        private bool? mIsFillPartsWithColor = null;
        [ProtoMember(93)]
        private bool? mIsCrossHairLinesVisible = null;

        [ProtoMember(94)]
        private bool? mGenerateLeadOppositeToCuttingStrategy = null;

        [ProtoMember(114)]
        private MarkingOptionSettingValue? _markingOptionValueSetting;
        [ProtoMember(120, IsRequired = true)]
        private double mPipeSegmentLength = 2.0;
        [ProtoMember(123, AsReference = true)]
        private PdfExportSettings? mExcelExportSettings;
        [ProtoMember(128, IsRequired = true)]
        private string sheetStockHoldingDirectoryPath = ApplicationPaths.SheetStockDirectory;

        [ProtoMember(100, AsReference = true)]
        public List<NestingShape>? LastNestingShapes { get; set; }

        [ProtoMember(101)]
        public string? OutputFilePrefix { get; set; }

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

        public MarkingOptionSettingValue MarkingOptionValueSetting
        {
            get
            {
                if (_markingOptionValueSetting != null)
                {
                    return _markingOptionValueSetting;
                }
                _markingOptionValueSetting = new MarkingOptionSettingValue();
                _markingOptionValueSetting = MarkingOptionSettingValue.GetDefaultSettingValue(mMUnitConverter);
                return _markingOptionValueSetting;
            }

            set => _markingOptionValueSetting = value;
        }

        [field: ProtoMember(115)]
        [LegacyName("mPipeDiameter")]
        public double PipeDiameter { get; set; } = 100.0;

        [field: ProtoMember(116)]
        [LegacyName("mPipeCAxis")]
        public double PipeCAxis { get; set; } = 90.0;

        [field: ProtoMember(117)]
        [LegacyName("mPipeMinDAxis")]
        public double PipeMinDAxis { get; set; } = -45.0;

        [field: ProtoMember(118)]
        [LegacyName("mPipeMaxDAxis")]
        public double PipeMaxDAxis { get; set; } = 45.0;

        [field: ProtoMember(119, IsRequired = true)]
        [LegacyName("mZeroLeadInOut")]
        public bool PipeZeroLeadInOut { get; set; } = true;

        public double PipeSegmentLength
        {
            get => mPipeSegmentLength; set => mPipeSegmentLength = (value == 0.0) ? (3.0 * CommonConstants.MMScan) : value;
        }

        [field: ProtoMember(121)]
        [LegacyName("mDaibValue")]
        public double DAngleIncreaseByValue { get; set; } = 0.2;

        [field: ProtoMember(122)]
        [LegacyName("mergeLinesHavingSameDAngle")]
        public bool MergeLinesHavingSameDAngle { get; set; }

        public int SelectedEssiFileMethodType { get; set; }

        [field: ProtoMember(124, IsRequired = true)]
        [LegacyName("minCAxisInterpolation")]
        public double MinCAxisInterpolationAngle { get; set; } = 1.2;

        [field: ProtoMember(125, IsRequired = true)]
        [LegacyName("maxCAxisInterpolation")]
        public double MaxCAxisInterpolationAngle { get; set; } = 20.0;

        [field: ProtoMember(127, IsRequired = true)]
        [LegacyName("isNewTorch")]
        public bool IsNewTorch { get; set; } = true;

        [field: ProtoMember(129, IsRequired = true)]
        [LegacyName("essiCodeXYTolerance")]
        public double EssiCodeXYTolerance { get; set; } = 0.0001;

        [field: ProtoMember(130, IsRequired = true)]
        [LegacyName("defaultSaveFileTypeExtension")]
        public CommonEnums.FileExtension DefaultSaveFileTypeExtension { get; set; } = CommonEnums.FileExtension.ESSIPDF;

        /// <summary>The format of the CAM export button; <see langword="null"/> until the user picks one.</summary>
        [ProtoMember(131)]
        public CommonEnums.FileExtension? LastExportFormat { get; set; }

        // Nullable, so that switching it off is saved although it is on until then.
        [ProtoMember(132)]
        private bool? mShowRapidMoves;

        /// <summary>Whether the canvas draws the rapid moves between cuts.</summary>
        public bool ShowRapidMoves
        {
            get => mShowRapidMoves ?? true; set => mShowRapidMoves = value;
        }

        public bool? CADMouseRightClickTipShow
        {
            get => !mCADMouseRightClickTipShow.HasValue || mCADMouseRightClickTipShow.Value; set => mCADMouseRightClickTipShow = value;
        }

        public bool? CAMMouseRightClickTipShow
        {
            get => !mCAMMouseRightClickTipShow.HasValue || mCAMMouseRightClickTipShow.Value; set => mCAMMouseRightClickTipShow = value;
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

            set => mOpenFileDialogFolderPath = value;
        }

        public double PointRadius
        {
            get => mPointRadius != 0.0 ? mPointRadius : 0.3; set => mPointRadius = value;
        }

        public int ZoomFactor
        {
            get => mZoomFactor != 0 ? mZoomFactor : 20; set => mZoomFactor = value;
        }

        public double MicroJointLength
        {
            get => mMicroJointLength != 0.0 ? mMicroJointLength : 5.0; set => mMicroJointLength = value;
        }

        [field: ProtoMember(71)]
        [LegacyName("mIsAdminUseOnly")]
        public bool IsAdminUseOnly { get; set; }

        [field: ProtoMember(87, AsReference = true)]
        [LegacyName("mDefaultLeadSettings")]
        public LeadSettings DefaultLeadSettings { get; set; } = new();

        [field: ProtoMember(88, AsReference = true)]
        [LegacyName("mAlternativeLeadSettings")]
        public LeadSettings AlternativeLeadSettings { get; set; } = new();

        [field: ProtoMember(30, IsRequired = true)]
        [LegacyName("mDistanceBetweenShapes")]
        public double DistanceBetweenShapes { get; set; } = SheetInfo.DefaultPartSpacing;

        [field: ProtoMember(24, IsRequired = true)]
        [LegacyName("mSheetTopMargin")]
        public double SheetTopMargin { get; set; } = SheetInfo.DefaultMargin;

        [field: ProtoMember(25, IsRequired = true)]
        [LegacyName("mSheetLeftMargin")]
        public double SheetLeftMargin { get; set; } = SheetInfo.DefaultMargin;

        [field: ProtoMember(26, IsRequired = true)]
        [LegacyName("mSheetBottomMargin")]
        public double SheetBottomMargin { get; set; } = SheetInfo.DefaultMargin;

        [field: ProtoMember(27, IsRequired = true)]
        [LegacyName("mSheetRightMargin")]
        public double SheetRightMargin { get; set; } = SheetInfo.DefaultMargin;

        public double SheetWidth
        {
            get => GetValidWidth(mSheetWidth); set => mSheetWidth = GetValidWidth(value);
        }

        public double SheetHeight
        {
            get => GetValidHeight(mSheetHeight); set => mSheetHeight = GetValidHeight(value);
        }

        [field: ProtoMember(32)]
        [LegacyName("mLeadInOutThickness")]
        public double LeadInOutThickness { get; set; } = 1.0;

        public double CuttingOffset
        {
            get => SimulationCuttingOffset;
            set
            {
                SimulationCuttingOffset = value;
                SetLeadCuttingOffset(value);
            }
        }

        [field: ProtoMember(33)]
        [LegacyName("mLeadCuttingOffset")]
        public double LeadCuttingOffset { get; private set; }

        [field: ProtoMember(38)]
        [LegacyName("mDoNotUseLeadCuttingOffsetFromDatabase")]
        public bool DoNotUseLeadCuttingOffsetFromDatabase { get; set; }

        [field: ProtoMember(39)]
        [LegacyName("mDoNotUseMicroJointThicknessFromDatabase")]
        public bool DoNotUseMicroJointThicknessFromDatabase { get; set; }

        [field: ProtoMember(36)]
        [LegacyName("mUseManualLeadInLeadOutSettings")]
        public bool UseManualLeadInLeadOutSettings { get; set; }

        [field: ProtoMember(37)]
        [LegacyName("mDoNotShowUseManualLeadInLeadOutSettingsWarning")]
        public bool DoNotShowUseManualLeadInLeadOutSettingsWarning { get; set; }

        [field: ProtoMember(41)]
        [LegacyName("mAllowLeadOutsideSheet")]
        public bool AllowLeadOutsideSheet { get; set; }

        [field: ProtoMember(34)]
        [LegacyName("mConnectPartOffset")]
        public double ConnectPartOffset { get; set; } = 2.0;

        [field: ProtoMember(46)]
        [LegacyName("mCurrentLanguage")]
        public CommonEnums.ELanguare CurrentLanguage { get; set; }

        [field: ProtoMember(47)]
        [LegacyName("mintNoOfRotations")]
        public int NoOfRotations { get; set; } = 4;

        [field: ProtoMember(48)]
        [LegacyName("mfltFirstRotation")]
        public float FirstRotation { get; set; }

        [field: ProtoMember(49)]
        [LegacyName("mfltSecondRotation")]
        public float SecondRotation { get; set; } = 90f;

        [field: ProtoMember(50)]
        [LegacyName("mfltThirdRotation")]
        public float ThirdRotation { get; set; } = 180f;

        [field: ProtoMember(51)]
        [LegacyName("mfltFourthRotation")]
        public float FourthRotation { get; set; } = 270f;

        [field: ProtoMember(52)]
        [LegacyName("mdblHorizontalScanningDistance")]
        public double HorizontalScanDistance { get; set; } = 1.0;

        [field: ProtoMember(53)]
        [LegacyName("mdblVerticalScanningDistance")]
        public double VerticalScanDistance { get; set; } = 0.03;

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

            set => mExportDirectoryPath = value;
        }

        [field: ProtoMember(92)]
        [LegacyName("mEssiDistanceTolerance")]
        public double EssiDistanceTolerance { get; set; } = 0.1;

        [field: ProtoMember(54)]
        [LegacyName("mRotationAngle")]
        public double RotationAngle { get; set; } = 90.0;

        [field: ProtoMember(55)]
        [LegacyName("mToleranceValue")]
        public double ToleranceValue { get; set; } = 0.1;

        [field: ProtoMember(56)]
        [field: OptionalField]
        [LegacyName("mReduceNodesTolerance")]
        public double ReduceNodesTolerance { get; set; } = 0.1;

        [field: ProtoMember(57)]
        [field: OptionalField]
        [LegacyName("mConvertToArcsTolerance")]
        public double ConvertToArcsTolerance { get; set; } = 0.5;

        public bool GenerateLeadOppositeToCuttingStrategy
        {
            get => mGenerateLeadOppositeToCuttingStrategy.HasValue && mGenerateLeadOppositeToCuttingStrategy.Value; set => mGenerateLeadOppositeToCuttingStrategy = value;
        }

        public CommonEnums.EMeasurementUnit MeasurementUnit
        {
            get => SimulationMeasurementUnit;
            set
            {
                if (SimulationMeasurementUnit != value)
                {
                    SimulationMeasurementUnit = value;
                    mMUnitConverter.CurrentMeasurementUnit = SimulationMeasurementUnit;
                    SetMeasurementValues();
                }
            }
        }

        [field: ProtoMember(59)]
        [LegacyName("mUITheme")]
        public CommonEnums.EUITheme UITheme { get; set; }

        [field: ProtoMember(61)]
        [LegacyName("mExportFileNumber")]
        public long ExportFileNumber { get; set; } = 1L;

        public PdfExportSettings PdfExportSettings
        {
            get => mPdfExportSettings ?? throw new UnreachableException("PdfExportSettings has no value."); set => mPdfExportSettings = value;
        }

        public PdfExportSettings ExcelExportSettings
        {
            get => mExcelExportSettings ?? throw new UnreachableException("ExcelExportSettings has no value."); set => mExcelExportSettings = value;
        }

        [field: ProtoMember(63, AsReference = true)]
        [LegacyName("mSnapPointSettings")]
        public SnapPointSettings SnapPointSettings { get; set; } = new(vertexEnabled: true);

        [field: ProtoMember(89)]
        [LegacyName("mRulerStyle")]
        public CommonEnums.RulerStyle RulerStyle { get; set; }

        [field: ProtoMember(64)]
        [DefaultValue(true)]
        [LegacyName("mIsRulerVisible")]
        public bool IsRulerVisible { get; set; }

        [field: ProtoMember(65)]
        [field: DefaultValue(false)]
        [LegacyName("mIsReverseZoom")]
        public bool IsReverseZoom { get; set; }

        public bool IsFillPartsWithColor
        {
            get => !mIsFillPartsWithColor.HasValue || mIsFillPartsWithColor.Value; set => mIsFillPartsWithColor = value;
        }

        public bool IsCrossHairLinesVisible
        {
            get => !mIsCrossHairLinesVisible.HasValue || mIsCrossHairLinesVisible.Value; set => mIsCrossHairLinesVisible = value;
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

            set => sheetStockHoldingDirectoryPath = value;
        }

        public LoopSetting LoopSetting
        {
            get
            {
                mLoopSetting ??= LoopSetting.DefaultSetting();
                return mLoopSetting;
            }

            set => mLoopSetting = value;
        }

        public bool ShowBevelTopObjects
        {
            get => !mShowBevelTopObjects.HasValue || mShowBevelTopObjects.Value; set => mShowBevelTopObjects = value;
        }

        public bool ShowBevelSideObjects
        {
            get => !mShowBevelSideObjects.HasValue || mShowBevelSideObjects.Value; set => mShowBevelSideObjects = value;
        }

        public bool ShowBevelBottomObjects
        {
            get => !mShowBevelBottomObjects.HasValue || mShowBevelBottomObjects.Value; set => mShowBevelBottomObjects = value;
        }

        public OffsetShapeCadParam OffsetInputCadParam
        {
            get
            {
                mOffsetInputCadParam ??= new OffsetShapeCadParam();
                return mOffsetInputCadParam;
            }

            set => mOffsetInputCadParam = value;
        }

        public RoundCornerLinesInputValues RoundCorner
        {
            get
            {
                mRoundCorner ??= RoundCornerLinesInputValues.DefaultSetting();
                return mRoundCorner;
            }

            set => mRoundCorner = value;
        }

        public ChamferInputValues Chamfer
        {
            get
            {
                mChamfer ??= ChamferInputValues.DefaultSetting();
                return mChamfer;
            }

            set => mChamfer = value;
        }

        public StepLinesInputValues StepLine
        {
            get
            {
                mStepLine ??= StepLinesInputValues.DefaultSetting();
                return mStepLine;
            }

            set => mStepLine = value;
        }

        public ScaleInputParam ScaleInput
        {
            get
            {
                mScaleInput ??= new ScaleInputParam();
                return mScaleInput;
            }

            set => mScaleInput = value;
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
                if (configuration.LastNestingShapes != null && configuration.LastNestingShapes.Count != 0)
                {
                    List<NestingShape> list = [];
                    foreach (NestingShape lastNestingShape in configuration.LastNestingShapes)
                    {
                        string? shapeFilePath = lastNestingShape.ShapeFilePath;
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Error occured while validating configuration", exception);
            }
        }

        public static void SetAllSheetStockDetails()
        {
            string text = ApplicationExtensions.SheetStockHoldingDirectory();
            List<string> list = [.. Directory.GetFiles(text, string.Format(System.Globalization.CultureInfo.CurrentCulture, "*{0}", ".SSH".ToLower(System.Globalization.CultureInfo.CurrentCulture)))];
            foreach (string item in list)
            {
                SheetStockDetails? sheetStockDetails = SerializationHelper.ProtoDeserialize<SheetStockDetails>(item);
                if (sheetStockDetails == null)
                {
                    continue;
                }
                Console.Write(sheetStockDetails.SheetFilePath);
                string? directoryName = Path.GetDirectoryName(sheetStockDetails.SheetFilePath);
                if (!string.IsNullOrEmpty(directoryName) && !string.Equals(text, directoryName, StringComparison.OrdinalIgnoreCase))
                {
                    string? fileName = Path.GetFileName(sheetStockDetails.SheetFilePath);
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        sheetStockDetails.SheetFilePath = Path.Combine(text, fileName);
                        _ = SerializationHelper.ProtoSerialize(sheetStockDetails, item);
                    }
                }
            }
        }

        public static Configuration GetConfigurationByApplicationMode(CommonEnums.EApplicationMode currentApplicationMode)
        {
            switch (currentApplicationMode)
            {
                case CommonEnums.EApplicationMode.PipeCam:
                    ReadAndUpdateConfigFromLastJob(ConfigurationType.PIPE);
                    break;
                case CommonEnums.EApplicationMode.CAM:
                    ReadAndUpdateConfigFromLastJob(ConfigurationType.CAM);
                    break;
                case CommonEnums.EApplicationMode.CAD:
                    GetConfiguration().ActivateMeasurementContext();
                    break;
                case CommonEnums.EApplicationMode.PipeCad:
                default:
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
            ArgumentNullException.ThrowIfNull(destination);
            ArgumentNullException.ThrowIfNull(source);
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
                destination.LastNestingShapes = [.. source.LastNestingShapes];
            }
            destination.LastNestingShapes = source.LastNestingShapes;
            destination.LeadInColor = source.LeadInColor;
            destination.LeadInOutThickness = source.LeadInOutThickness;
            destination.LeadOutColor = source.LeadOutColor;
            destination.LoopSetting = source.LoopSetting;
            destination.MachineId = source.MachineId;
            destination.MarkingOptionValueSetting = source.MarkingOptionValueSetting;
            destination.MarkingColor = source.MarkingColor;
            destination.MaterialId = source.MaterialId;
            destination.MaterialThicknessId = source.MaterialThicknessId;
            destination.MaterialTypeId = source.MaterialTypeId;
            destination.SimulationMeasurementUnit = source.MeasurementUnit;
            destination.MicroJointLength = source.MicroJointLength;
            destination.NoOfRotations = source.NoOfRotations;
            destination.NotCutEdgeColor = source.NotCutEdgeColor;
            destination.OffsetInputCadParam = source.OffsetInputCadParam;
            destination.OpenFileDialogFolderPath = source.OpenFileDialogFolderPath;
            destination.OpenShapeColor = source.OpenShapeColor;
            destination.OutputFilePrefix = source.OutputFilePrefix;
            destination.mPdfExportSettings = source.mPdfExportSettings;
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
            destination.MarkingOptionValueSetting = source.MarkingOptionValueSetting;
            destination.MarkingColor = source.MarkingColor;
            destination.SimulationMeasurementUnit = source.MeasurementUnit;
            destination.MicroJointLength = source.MicroJointLength;
            destination.NoOfRotations = source.NoOfRotations;
            destination.NotCutEdgeColor = source.NotCutEdgeColor;
            destination.OffsetInputCadParam = source.OffsetInputCadParam;
            destination.OpenFileDialogFolderPath = source.OpenFileDialogFolderPath;
            destination.OpenShapeColor = source.OpenShapeColor;
            destination.OutputFilePrefix = source.OutputFilePrefix;
            destination.mPdfExportSettings = source.mPdfExportSettings;
            destination.mExcelExportSettings = source.mExcelExportSettings;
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
            ArgumentNullException.ThrowIfNull(sourcePipeConfig);
            ArgumentNullException.ThrowIfNull(destinationConfig);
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
                destinationConfig.LastNestingShapes = [.. sourcePipeConfig.LastNestingShapes];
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
            ArgumentNullException.ThrowIfNull(sourceCAMConfig);
            ArgumentNullException.ThrowIfNull(destinationConfig);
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
                destinationConfig.LastNestingShapes = [.. sourceCAMConfig.LastNestingShapes];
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
                default:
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
                case CommonEnums.EApplicationMode.CAM:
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
                case CommonEnums.EApplicationMode.PipeCam:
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
                case CommonEnums.EApplicationMode.CAD:
                case CommonEnums.EApplicationMode.PipeCad:
                    break;
                default:
                    break;
            }
        }

        private static void SaveCommonConfig(Configuration config, Configuration destinationConfig)
        {
            CopyCommonConfigValues(config, destinationConfig);
        }

        public static Configuration GetConfigurationCloned()
        {
            return Clone();
        }

        public static Configuration Clone()
        {
            Configuration current = GetConfiguration();
            return Serializer.DeepClone(current);
        }

        private static Configuration CreateCadDefaults()
        {
            return ReadPreferences(ConfigurationFileName, CreateApplicationDefaults);
        }

        private static Configuration CreatePipeDefaults()
        {
            Configuration configuration = CreateCadDefaults();
            double units = configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            int digits = configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 2 : 0;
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
            double units = configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 1.0 / 25.4 : 1.0;
            int digits = configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? 2 : 0;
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

        private static Configuration LoadConfiguration()
        {
            return LoadSettings(ConfigurationFileName, CreateApplicationDefaults);
        }

        private static Configuration LoadPipeConfiguration()
        {
            return LoadSettings(PipeConfigurationFileName, CreatePipeDefaults);
        }

        private static Configuration LoadCAMConfiguration()
        {
            return LoadSettings(CAMConfigurationFileName, CreateCamDefaults);
        }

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

        private static Configuration LoadSettings(string path, Func<Configuration> defaults)
        {
            return InitializeLoadedSettings(ReadPreferences(path, defaults));
        }

        private static Configuration InitializeLoadedSettings(Configuration configuration)
        {
            configuration.AddMissingExportSettings();
            configuration.Validate();
            return configuration;
        }

        internal void AddMissingExportSettings()
        {
            mPdfExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
            mExcelExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
        }

        private void Validate()
        {
            DefaultLeadSettings ??= new LeadSettings();
            AlternativeLeadSettings ??= new LeadSettings();
            if (EssiDistanceTolerance == 0.0)
            {
                EssiDistanceTolerance = 0.1;
            }
        }

        public void SetMeasurementValues()
        {
            CommonConstants.SetMMScan(MeasurementUnit);
            ConvertMeasurementValues();
        }

        internal void SetDraftMeasurementUnit(CommonEnums.EMeasurementUnit unit)
        {
            if (SimulationMeasurementUnit != unit)
            {
                SimulationMeasurementUnit = unit;
                mMUnitConverter.CurrentMeasurementUnit = unit;
                ConvertMeasurementValues();
            }
        }

        private void ConvertMeasurementValues()
        {
            ToleranceValue = mMUnitConverter.GetConvertedValue(ToleranceValue, 1, 3);
            ReduceNodesTolerance = mMUnitConverter.GetConvertedValue(ReduceNodesTolerance, 1, 3);
            ConvertToArcsTolerance = mMUnitConverter.GetConvertedValue(ConvertToArcsTolerance, 1, 3);
            ConnectPartOffset = mMUnitConverter.GetConvertedValue(ConnectPartOffset);
            double simulationCuttingOffset = SimulationCuttingOffset;
            SimulationCuttingOffset = mMUnitConverter.GetConvertedValue(SimulationCuttingOffset);
            if (MeasurementUnit == CommonEnums.EMeasurementUnit.INCH && SimulationCuttingOffset.EqualsInPrecision4(0.0))
            {
                SimulationCuttingOffset = ConfigMeasurementUnitConverter.MmToInch(simulationCuttingOffset, 3);
            }
            DistanceBetweenShapes = mMUnitConverter.GetConvertedValue(DistanceBetweenShapes);
            HorizontalScanDistance = mMUnitConverter.GetConvertedValue(HorizontalScanDistance);
            VerticalScanDistance = (mMUnitConverter.CurrentMeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;
            DefaultLeadSettings.ConvertUnits(mMUnitConverter);
            AlternativeLeadSettings.ConvertUnits(mMUnitConverter);
            mSheetHeight = mMUnitConverter.GetConvertedValue(mSheetHeight);
            mSheetWidth = mMUnitConverter.GetConvertedValue(mSheetWidth);
            SheetLeftMargin = mMUnitConverter.GetConvertedValue(SheetLeftMargin);
            SheetRightMargin = mMUnitConverter.GetConvertedValue(SheetRightMargin);
            SheetTopMargin = mMUnitConverter.GetConvertedValue(SheetTopMargin);
            SheetBottomMargin = mMUnitConverter.GetConvertedValue(SheetBottomMargin);
            PipeDiameter = mMUnitConverter.GetConvertedValue(PipeDiameter);
            mLoopSetting.Radius = mMUnitConverter.GetConvertedValue(mLoopSetting.Radius);
            BevelSetting.WorkDistance = mMUnitConverter.GetConvertedValue(BevelSetting.WorkDistance);
            if (SnapPointSettings != null)
            {
                SnapPointSettings.PolarDistance = mMUnitConverter.GetConvertedValue(SnapPointSettings.PolarDistance, 1, 3);
            }
            MarkingOptionValueSetting.ConvertUnits(mMUnitConverter);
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
                    ArgumentNullException.ThrowIfNull(conf);
                    conf.IsMute = GetConfiguration().IsMute;
                }
                ConfigurationOverrides.Save(ConfigurationFileName, conf, CreateApplicationDefaults());
                objConfiguration = conf;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static void SavePipeconfig(Configuration conf)
        {
            try
            {
                ConfigurationOverrides.Save(PipeConfigurationFileName, conf, CreatePipeDefaults());
                objPipeConfiguration = conf;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static void SaveCamconfig(Configuration conf)
        {
            try
            {
                ConfigurationOverrides.Save(CAMConfigurationFileName, conf, CreateCamDefaults());
                objCAMConfiguration = conf;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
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
                DefaultLeadSettings.InitializeSettingsFromDB(MaterialThicknessId, useFormulas: false, IsLaserMachine);
                AlternativeLeadSettings.InitializeSettingsFromDB(MaterialThicknessId, useFormulas: true, IsLaserMachine);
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
                MicroJointLength = MaterialThickness.GetMicroJointThicknessValueByThicknessIdAndTypeId(
                    MaterialTypeId, MaterialThicknessId);
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            ReduceNodesTolerance = 0.1;
            ConvertToArcsTolerance = 0.5 * CommonConstants.MMScan;
            mZoomFactor = 20;
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            mPipeSegmentLength = (mPipeSegmentLength == 0.0) ? (2.0 * CommonConstants.MMScan) : mPipeSegmentLength;
            foreach (NestingShape shape in LastNestingShapes ?? [])
            {
                shape.Notes ??= new CAM.Parts.ExtraInfo { Note = string.Empty, Note1 = string.Empty };
            }
            if (DefaultSaveFileTypeExtension == CommonEnums.FileExtension.DXF)
            {
                DefaultSaveFileTypeExtension = CommonEnums.FileExtension.ESSIPDF;
            }
        }

        private void SetLeadCuttingOffset(double cuttingOffset)
        {
            LeadCuttingOffset = cuttingOffset.EqualsInPrecision4(0.0)
                ? MaterialThickness.GetOffSetValueforSelectedThicknessId(MaterialThicknessId).ConvertToDouble()
                : cuttingOffset;
        }

        private static double GetValidHeight(double height)
        {
            return GetValidValue(height, 1500.0);
        }

        private static double GetValidWidth(double width)
        {
            return GetValidValue(width, 3000.0);
        }

        private static double GetValidValue(double input, double defaultValueInMM)
        {
            return double.IsInfinity(input)
                ? defaultValueInMM * CommonConstants.MMScan
                : ApplicationInfo.IsPipeCAM() ? RoundUp(input, 2) : input.Round(2);
        }

        private static double RoundUp(double input, int places)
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

        internal static void UnitConversionForAllByCurrentUnit(CommonEnums.EMeasurementUnit currentUnit)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                ExplictUnitconversionForCAMConfig(currentUnit);
            }
            else if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAM)
            {
                ExplictUnitconversionForPIPECAMConfig(currentUnit);
            }
            else if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.CAD)
            {
                ExplictUnitconversionForPIPECAMConfig(currentUnit);
                ExplictUnitconversionForCAMConfig(currentUnit);
            }
        }

        private static void ExplictUnitconversionForCAMConfig(CommonEnums.EMeasurementUnit currentUnit)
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

        private static void ConvertJobConfigValues(Configuration configuration, CommonEnums.EMeasurementUnit currentUnit)
        {
            configuration.SetMeasurementValuesForAllModes(currentUnit);
        }

        private Configuration JobValuesInUnit(CommonEnums.EMeasurementUnit unit)
        {
            if (MeasurementUnit == unit)
            {
                return this;
            }
            Configuration copy = Serializer.DeepClone(this);
            ConvertJobConfigValues(copy, unit);
            copy.SimulationMeasurementUnit = unit;
            return copy;
        }

        private void SetMeasurementValuesForAllModes(CommonEnums.EMeasurementUnit currentUnit)
        {
            mMUnitConverter.CurrentMeasurementUnit = currentUnit;
            DistanceBetweenShapes = mMUnitConverter.GetConvertedValue(DistanceBetweenShapes);
            mSheetHeight = mMUnitConverter.GetConvertedValue(mSheetHeight);
            mSheetWidth = mMUnitConverter.GetConvertedValue(mSheetWidth);
            SheetLeftMargin = mMUnitConverter.GetConvertedValue(SheetLeftMargin);
            SheetRightMargin = mMUnitConverter.GetConvertedValue(SheetRightMargin);
            SheetTopMargin = mMUnitConverter.GetConvertedValue(SheetTopMargin);
            SheetBottomMargin = mMUnitConverter.GetConvertedValue(SheetBottomMargin);
            PipeDiameter = mMUnitConverter.GetConvertedValue(PipeDiameter);
            SimulationCuttingOffset = mMUnitConverter.GetConvertedValue(SimulationCuttingOffset);
        }

        private static void ExplictUnitconversionForPIPECAMConfig(CommonEnums.EMeasurementUnit currentUnit)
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
