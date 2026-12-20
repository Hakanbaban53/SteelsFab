using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CommonResources.Properties
{
    [CompilerGenerated]
    [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
    [DebuggerNonUserCode]
    public class Resources
    {
        private static ResourceManager resourceManager_0;

        private static CultureInfo cultureInfo_0;

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public static ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceManager_0, null))
                {
                    ResourceManager resourceManager = SteelsCAM.Localization.LocalizedText.ForSection("LegacyMessages");
                    resourceManager_0 = resourceManager;
                }
                return resourceManager_0;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public static CultureInfo Culture
        {
            get
            {
                return cultureInfo_0;
            }
            set
            {
                cultureInfo_0 = value;
            }
        }

        public static string ADD_FILE => ResourceManager.GetString("ADD_FILE", cultureInfo_0);

        public static string ADD_MATERIAL_TYPE_FAIL => ResourceManager.GetString("ADD_MATERIAL_TYPE_FAIL", cultureInfo_0);

        public static string ALPHABETICMATERIALNAME => ResourceManager.GetString("ALPHABETICMATERIALNAME", cultureInfo_0);

        public static string ANGLE_VALUE_MESSAGE => ResourceManager.GetString("ANGLE_VALUE_MESSAGE", cultureInfo_0);

        public static string CAD_CAM_FILE_FILTER => ResourceManager.GetString("CAD_CAM_FILE_FILTER", cultureInfo_0);

        public static string CAM_FILE_FILTER => ResourceManager.GetString("CAM_FILE_FILTER", cultureInfo_0);

        public static string CAM_FLIP => ResourceManager.GetString("CAM_FLIP", cultureInfo_0);

        public static string CAM_ROTATION => ResourceManager.GetString("CAM_ROTATION", cultureInfo_0);

        public static string CAM_SHAPE_ADD_MESSAGE => ResourceManager.GetString("CAM_SHAPE_ADD_MESSAGE", cultureInfo_0);

        public static string CAM_SHAPE_CHECK_EEROR => ResourceManager.GetString("CAM_SHAPE_CHECK_EEROR", cultureInfo_0);

        public static string CAM_SHAPE_INVALID => ResourceManager.GetString("CAM_SHAPE_INVALID", cultureInfo_0);

        public static string CCA_FILE_EXPORT => ResourceManager.GetString("CCA_FILE_EXPORT", cultureInfo_0);

        public static string CCA_FILE_EXT => ResourceManager.GetString("CCA_FILE_EXT", cultureInfo_0);

        public static string CCA_FILE_IMPORT => ResourceManager.GetString("CCA_FILE_IMPORT", cultureInfo_0);

        public static string CCM_FILE_EXPORT => ResourceManager.GetString("CCM_FILE_EXPORT", cultureInfo_0);

        public static string CCM_FILE_EXT => ResourceManager.GetString("CCM_FILE_EXT", cultureInfo_0);

        public static string CCM_FILE_IMPORT => ResourceManager.GetString("CCM_FILE_IMPORT", cultureInfo_0);

        public static string CHECK_CLOSED_SHAPE => ResourceManager.GetString("CHECK_CLOSED_SHAPE", cultureInfo_0);

        public static string CLOSED_SHAPE => ResourceManager.GetString("CLOSED_SHAPE", cultureInfo_0);

        public static string CONTINUE => ResourceManager.GetString("CONTINUE", cultureInfo_0);

        public static string CorrectContoursSelectObjects => ResourceManager.GetString("CorrectContoursSelectObjects", cultureInfo_0);

        public static string COULD_TAKE_TIME_MESSAGE => ResourceManager.GetString("COULD_TAKE_TIME_MESSAGE", cultureInfo_0);

        public static string CUTTING_PATH => ResourceManager.GetString("CUTTING_PATH", cultureInfo_0);

        public static string CUTTING_PATH_WILL_BE_DELETED => ResourceManager.GetString("CUTTING_PATH_WILL_BE_DELETED", cultureInfo_0);

        public static string DarwRemnant => ResourceManager.GetString("DarwRemnant", cultureInfo_0);

        public static string DATA_ADD_FAILED => ResourceManager.GetString("DATA_ADD_FAILED", cultureInfo_0);

        public static string DATA_UPDATE_FAILED => ResourceManager.GetString("DATA_UPDATE_FAILED", cultureInfo_0);

        public static string DATADELETEFAILED => ResourceManager.GetString("DATADELETEFAILED", cultureInfo_0);

        public static string DEFAULT_FILE_NAME => ResourceManager.GetString("DEFAULT_FILE_NAME", cultureInfo_0);

        public static string DeleteLeadInAndAutoGenerate => ResourceManager.GetString("DeleteLeadInAndAutoGenerate", cultureInfo_0);

        public static string DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION => ResourceManager.GetString("DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION", cultureInfo_0);

        public static string DO_YOU_WANT_TO_SAVE_FILE => ResourceManager.GetString("DO_YOU_WANT_TO_SAVE_FILE", cultureInfo_0);

        public static string DXF_FILE_EXPORT => ResourceManager.GetString("DXF_FILE_EXPORT", cultureInfo_0);

        public static string DXF_FILE_EXT => ResourceManager.GetString("DXF_FILE_EXT", cultureInfo_0);

        public static string DXF_FILE_FILTER => ResourceManager.GetString("DXF_FILE_FILTER", cultureInfo_0);

        public static string DXF_FILE_IMPORT => ResourceManager.GetString("DXF_FILE_IMPORT", cultureInfo_0);

        public static string ENTER_FILE_NAME => ResourceManager.GetString("ENTER_FILE_NAME", cultureInfo_0);

        public static string ERROR => ResourceManager.GetString("ERROR", cultureInfo_0);

        public static string ESSI_FILE_EXT => ResourceManager.GetString("ESSI_FILE_EXT", cultureInfo_0);

        public static string ESSI_FILE_FILTER => ResourceManager.GetString("ESSI_FILE_FILTER", cultureInfo_0);

        public static string FEATURE_DEVELOPMENT_ERROR => ResourceManager.GetString("FEATURE_DEVELOPMENT_ERROR", cultureInfo_0);

        public static string FEATURE_UNDER_DEVELOPMENT => ResourceManager.GetString("FEATURE_UNDER_DEVELOPMENT", cultureInfo_0);

        public static string FILE_FORMAT => ResourceManager.GetString("FILE_FORMAT", cultureInfo_0);

        public static string FILE_NOT_FOUND => ResourceManager.GetString("FILE_NOT_FOUND", cultureInfo_0);

        public static string GCODE_FILE_FILTER => ResourceManager.GetString("GCODE_FILE_FILTER", cultureInfo_0);

        public static string IdleMode => ResourceManager.GetString("IdleMode", cultureInfo_0);

        public static string INVALID_IS_DEFAULT_OFFSET_BY_VALUE => ResourceManager.GetString("INVALID_IS_DEFAULT_OFFSET_BY_VALUE", cultureInfo_0);

        public static string INVALID_OFFSET => ResourceManager.GetString("INVALID_OFFSET", cultureInfo_0);

        public static string INVALID_OFFSET_BY_VALUE => ResourceManager.GetString("INVALID_OFFSET_BY_VALUE", cultureInfo_0);

        public static string INVALID_SHAPE => ResourceManager.GetString("INVALID_SHAPE", cultureInfo_0);

        public static string INVALID_SHAPE_FOR_OFFSET => ResourceManager.GetString("INVALID_SHAPE_FOR_OFFSET", cultureInfo_0);

        public static string LEADIN_LEADOUT_CAPTION => ResourceManager.GetString("LEADIN_LEADOUT_CAPTION", cultureInfo_0);

        public static string LineToArcSelectObjects => ResourceManager.GetString("LineToArcSelectObjects", cultureInfo_0);

        public static string ManualCuttingOrder => ResourceManager.GetString("ManualCuttingOrder", cultureInfo_0);

        public static string MATERIALMANAGEMENTCAPTION => ResourceManager.GetString("MATERIALMANAGEMENTCAPTION", cultureInfo_0);

        public static string MeetLinesSelectFirstLine => ResourceManager.GetString("MeetLinesSelectFirstLine", cultureInfo_0);

        public static string MeetLinesSelectSecondLine => ResourceManager.GetString("MeetLinesSelectSecondLine", cultureInfo_0);

        public static string MoveLeadInLeadOut => ResourceManager.GetString("MoveLeadInLeadOut", cultureInfo_0);

        public static string MULTIPLE_LINES_SELECTED => ResourceManager.GetString("MULTIPLE_LINES_SELECTED", cultureInfo_0);

        public static string NC_FILE_EXT => ResourceManager.GetString("NC_FILE_EXT", cultureInfo_0);

        public static string NESTING_IN_PROGRESS => ResourceManager.GetString("NESTING_IN_PROGRESS", cultureInfo_0);

        public static string NO_CLOSED_SHAPE_FOUND => ResourceManager.GetString("NO_CLOSED_SHAPE_FOUND", cultureInfo_0);

        public static string Offset_Failed_Should_Continue_Processing => ResourceManager.GetString("Offset_Failed_Should_Continue_Processing", cultureInfo_0);

        public static string Offset_Failure_Warning => ResourceManager.GetString("Offset_Failure_Warning", cultureInfo_0);

        public static string OffsetSelectObjects => ResourceManager.GetString("OffsetSelectObjects", cultureInfo_0);

        public static string OffsetSelectOffsetSide => ResourceManager.GetString("OffsetSelectOffsetSide", cultureInfo_0);

        public static string OffsetSelectOffsetValue => ResourceManager.GetString("OffsetSelectOffsetValue", cultureInfo_0);

        public static string OffsetShapeSelectObjects => ResourceManager.GetString("OffsetShapeSelectObjects", cultureInfo_0);

        public static string OffsetShapeSelectOffsetSide => ResourceManager.GetString("OffsetShapeSelectOffsetSide", cultureInfo_0);

        public static string OffsetShapeSelectOffsetValue => ResourceManager.GetString("OffsetShapeSelectOffsetValue", cultureInfo_0);

        public static string OUT_OF_SHEET => ResourceManager.GetString("OUT_OF_SHEET", cultureInfo_0);

        public static string PIPE_FILE_EXT => ResourceManager.GetString("PIPE_FILE_EXT", cultureInfo_0);

        public static string PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY => ResourceManager.GetString("PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY", cultureInfo_0);

        public static string PROBLEM_IN_CREATING_CAM_SHAPE => ResourceManager.GetString("PROBLEM_IN_CREATING_CAM_SHAPE", cultureInfo_0);

        public static string RotateWithMouse => ResourceManager.GetString("RotateWithMouse", cultureInfo_0);

        public static string ROTATION_VALUE_MESSAGE => ResourceManager.GetString("ROTATION_VALUE_MESSAGE", cultureInfo_0);

        public static string SAVE_FILE => ResourceManager.GetString("SAVE_FILE", cultureInfo_0);

        public static string SCALING_ERROR_SAMESCALE => ResourceManager.GetString("SCALING_ERROR_SAMESCALE", cultureInfo_0);

        public static string SCALLING_NOTE => ResourceManager.GetString("SCALLING_NOTE", cultureInfo_0);

        public static string SCALLING_VALUE_MESSAGE => ResourceManager.GetString("SCALLING_VALUE_MESSAGE", cultureInfo_0);

        public static string SELECT_FILE => ResourceManager.GetString("SELECT_FILE", cultureInfo_0);

        public static string SELECT_SHAPE => ResourceManager.GetString("SELECT_SHAPE", cultureInfo_0);

        public static string SELECTION_ERROR_SELECTSHAPE => ResourceManager.GetString("SELECTION_ERROR_SELECTSHAPE", cultureInfo_0);

        public static string SHAPE_IS_CLOSED => ResourceManager.GetString("SHAPE_IS_CLOSED", cultureInfo_0);

        public static string SHAPE_OUT_OF_SHEET => ResourceManager.GetString("SHAPE_OUT_OF_SHEET", cultureInfo_0);

        public static string SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH => ResourceManager.GetString("SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH", cultureInfo_0);

        public static string SHAPES_OUT_OF_SHEET => ResourceManager.GetString("SHAPES_OUT_OF_SHEET", cultureInfo_0);

        public static string SIDES_VALUE_MESSAGE => ResourceManager.GetString("SIDES_VALUE_MESSAGE", cultureInfo_0);

        public static string TrimExtendSelectObjects => ResourceManager.GetString("TrimExtendSelectObjects", cultureInfo_0);

        public static string TrimExtendSelectTrimToLine => ResourceManager.GetString("TrimExtendSelectTrimToLine", cultureInfo_0);

        public static string UNIQUE_MATERIAL_NAME => ResourceManager.GetString("UNIQUE_MATERIAL_NAME", cultureInfo_0);

        public static string UNIQUE_MATERIAL_THICKNESS => ResourceManager.GetString("UNIQUE_MATERIAL_THICKNESS", cultureInfo_0);

        public static string UNIQUE_MATERIALTYPE_NAME => ResourceManager.GetString("UNIQUE_MATERIALTYPE_NAME", cultureInfo_0);

        public static string VALID_MATERIAL_NAME => ResourceManager.GetString("VALID_MATERIAL_NAME", cultureInfo_0);

        public static string VALID_MATERIALTYPE_NAME => ResourceManager.GetString("VALID_MATERIALTYPE_NAME", cultureInfo_0);

        public static string VALIDATE_CUTTING_TOOL => ResourceManager.GetString("VALIDATE_CUTTING_TOOL", cultureInfo_0);

        public static string VALMATERIALDELETE => ResourceManager.GetString("VALMATERIALDELETE", cultureInfo_0);

        public static string VALMSG_MATERIAL_THICKNESS => ResourceManager.GetString("VALMSG_MATERIAL_THICKNESS", cultureInfo_0);

        public static string VALMSG_MATERIALTYPE_NAME => ResourceManager.GetString("VALMSG_MATERIALTYPE_NAME", cultureInfo_0);

        public static string Warning => ResourceManager.GetString("Warning", cultureInfo_0);

        public static string ZoomStarted => ResourceManager.GetString("ZoomStarted", cultureInfo_0);

        internal Resources()
        {
        }
    }
}
