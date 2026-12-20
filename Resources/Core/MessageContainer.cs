using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CommonResources
{
    [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
    [DebuggerNonUserCode]
    [CompilerGenerated]
    public class MessageContainer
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
                    ResourceManager resourceManager = SteelsCAM.Localization.LocalizedText.ForSection("Messages", new ResourceManager(typeof(MessageContainer)));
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

        public static string ACCESS_DENIED => ResourceManager.GetString("ACCESS_DENIED", cultureInfo_0);

        public static string ADD_FILE => ResourceManager.GetString("ADD_FILE", cultureInfo_0);

        public static string ADD_MATERIAL_TYPE_FAIL => ResourceManager.GetString("ADD_MATERIAL_TYPE_FAIL", cultureInfo_0);



        public static string ALPHABETIC_MATERIAL_NAME => ResourceManager.GetString("ALPHABETIC_MATERIAL_NAME", cultureInfo_0);

        public static string ALTERNATE_LEAD_SETTINGS => ResourceManager.GetString("ALTERNATE_LEAD_SETTINGS", cultureInfo_0);

        public static string ALTERNATE_LEAD_SETTINGS_NOT_FOUND => ResourceManager.GetString("ALTERNATE_LEAD_SETTINGS_NOT_FOUND", cultureInfo_0);

        public static string ANGLE => ResourceManager.GetString("ANGLE", cultureInfo_0);

        public static string ANGLE_VALUE_MESSAGE => ResourceManager.GetString("ANGLE_VALUE_MESSAGE", cultureInfo_0);

        public static string ANGULAR_DIMENSION => ResourceManager.GetString("ANGULAR_DIMENSION", cultureInfo_0);

        public static string ARC => ResourceManager.GetString("ARC", cultureInfo_0);

        public static string AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION => ResourceManager.GetString("AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION", cultureInfo_0);

        public static string AUTO_COMMON_CUT_LEAD_GENERATION_FAILED => ResourceManager.GetString("AUTO_COMMON_CUT_LEAD_GENERATION_FAILED", cultureInfo_0);

        public static string AUTO_REMNANT_IS_ALREADY_EXIST_DO_YOU_WANT_TO_UPDATE => ResourceManager.GetString("AUTO_REMNANT_IS_ALREADY_EXIST_DO_YOU_WANT_TO_UPDATE", cultureInfo_0);

        public static string Autotoolpath_Generated => ResourceManager.GetString("Autotoolpath_Generated", cultureInfo_0);

        public static string BEVEL => ResourceManager.GetString("BEVEL", cultureInfo_0);

        public static string BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS => ResourceManager.GetString("BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS", cultureInfo_0);

        public static string BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL => ResourceManager.GetString("BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL", cultureInfo_0);

        public static string BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE => ResourceManager.GetString("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE", cultureInfo_0);

        public static string BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES => ResourceManager.GetString("BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES", cultureInfo_0);

        public static string BOTTOM => ResourceManager.GetString("BOTTOM", cultureInfo_0);

        public static string BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS => ResourceManager.GetString("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS", cultureInfo_0);

        public static string C_AXIS_FAILED => ResourceManager.GetString("C_AXIS_FAILED", cultureInfo_0);

        public static string CAD_CAM_FILE_FILTER => ResourceManager.GetString("CAD_CAM_FILE_FILTER", cultureInfo_0);

        public static string CALCULATOR_NOT_FOUND => ResourceManager.GetString("CALCULATOR_NOT_FOUND", cultureInfo_0);

        public static string CAM_FILE_FILTER => ResourceManager.GetString("CAM_FILE_FILTER", cultureInfo_0);

        public static string CAM_FLIP => ResourceManager.GetString("CAM_FLIP", cultureInfo_0);

        public static string CAM_ROTATION => ResourceManager.GetString("CAM_ROTATION", cultureInfo_0);

        public static string CAM_SHAPE_ADD_MESSAGE => ResourceManager.GetString("CAM_SHAPE_ADD_MESSAGE", cultureInfo_0);

        public static string CAM_SHAPE_CHECK_EEROR => ResourceManager.GetString("CAM_SHAPE_CHECK_EEROR", cultureInfo_0);

        public static string CAM_SHAPE_INVALID => ResourceManager.GetString("CAM_SHAPE_INVALID", cultureInfo_0);

        public static string CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE => ResourceManager.GetString("CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE", cultureInfo_0);

        public static string CAM_SHAPE_ROTATION_FAILED => ResourceManager.GetString("CAM_SHAPE_ROTATION_FAILED", cultureInfo_0);

        public static string Cancel => ResourceManager.GetString("Cancel", cultureInfo_0);

        public static string CANCELLING_NESTING => ResourceManager.GetString("CANCELLING_NESTING", cultureInfo_0);

        public static string CancellingOperation => ResourceManager.GetString("CancellingOperation", cultureInfo_0);

        public static string CCA_FILE_EXPORT => ResourceManager.GetString("CCA_FILE_EXPORT", cultureInfo_0);

        public static string CCA_FILE_EXT => ResourceManager.GetString("CCA_FILE_EXT", cultureInfo_0);

        public static string CCA_FILE_IMPORT => ResourceManager.GetString("CCA_FILE_IMPORT", cultureInfo_0);

        public static string CCM_FILE_EXPORT => ResourceManager.GetString("CCM_FILE_EXPORT", cultureInfo_0);

        public static string CCM_FILE_EXT => ResourceManager.GetString("CCM_FILE_EXT", cultureInfo_0);

        public static string CCM_FILE_IMPORT => ResourceManager.GetString("CCM_FILE_IMPORT", cultureInfo_0);

        public static string CCN_FILE_EXT => ResourceManager.GetString("CCN_FILE_EXT", cultureInfo_0);

        public static string CENTER_POINT => ResourceManager.GetString("CENTER_POINT", cultureInfo_0);

        public static string CenterSnapPoint => ResourceManager.GetString("CenterSnapPoint", cultureInfo_0);

        public static string ChamferLines => ResourceManager.GetString("ChamferLines", cultureInfo_0);

        public static string CHANGE_CUTTINGSEQUENCE => ResourceManager.GetString("CHANGE_CUTTINGSEQUENCE", cultureInfo_0);

        public static string CHECK_CLOSED_SHAPE => ResourceManager.GetString("CHECK_CLOSED_SHAPE", cultureInfo_0);

        public static string CIRCLE => ResourceManager.GetString("CIRCLE", cultureInfo_0);

        public static string CLEAR_ALL => ResourceManager.GetString("CLEAR_ALL", cultureInfo_0);

        public static string CLOSE_SHAPE_CHECK_EEROR => ResourceManager.GetString("CLOSE_SHAPE_CHECK_EEROR", cultureInfo_0);

        public static string CLOSED_SHAPE => ResourceManager.GetString("CLOSED_SHAPE", cultureInfo_0);

        public static string COMING_SOON => ResourceManager.GetString("COMING_SOON", cultureInfo_0);

        public static string COMMONCUT_EXPLODE => ResourceManager.GetString("COMMONCUT_EXPLODE", cultureInfo_0);

        public static string COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE => ResourceManager.GetString("COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE", cultureInfo_0);

        public static string COMMONCUT_FAIL => ResourceManager.GetString("COMMONCUT_FAIL", cultureInfo_0);

        public static string COMMONCUT_FAIL_HAS_BEVEL => ResourceManager.GetString("COMMONCUT_FAIL_HAS_BEVEL", cultureInfo_0);

        public static string COMMONCUT_FAIL_HAS_MICROJOINT => ResourceManager.GetString("COMMONCUT_FAIL_HAS_MICROJOINT", cultureInfo_0);

        public static string COMMONCUT_FAIL_HAS_PATTERN => ResourceManager.GetString("COMMONCUT_FAIL_HAS_PATTERN", cultureInfo_0);

        public static string COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS => ResourceManager.GetString("COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS", cultureInfo_0);

        public static string COMMONCUT_FAIL_LEAD_ALREADY_EXISTS => ResourceManager.GetString("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS", cultureInfo_0);

        public static string COMMONCUT_FAIL_ON_SELECTED_EDGES => ResourceManager.GetString("COMMONCUT_FAIL_ON_SELECTED_EDGES", cultureInfo_0);

        public static string COMMONCUT_STARTED => ResourceManager.GetString("COMMONCUT_STARTED", cultureInfo_0);

        public static string CONTINUE => ResourceManager.GetString("CONTINUE", cultureInfo_0);

        public static string ContourAndNodeCount => ResourceManager.GetString("ContourAndNodeCount", cultureInfo_0);

        public static string ControlPoints => ResourceManager.GetString("ControlPoints", cultureInfo_0);

        public static string CONVERSION_IN_PROGRESS => ResourceManager.GetString("CONVERSION_IN_PROGRESS", cultureInfo_0);

        public static string CONVERT_TO_ARCS => ResourceManager.GetString("CONVERT_TO_ARCS", cultureInfo_0);

        public static string CONVERTED_TEXT_TO_VECTOR => ResourceManager.GetString("CONVERTED_TEXT_TO_VECTOR", cultureInfo_0);

        public static string COORDI => ResourceManager.GetString("COORDI", cultureInfo_0);

        public static string CORRECT_CONTOUR_FAIL => ResourceManager.GetString("CORRECT_CONTOUR_FAIL", cultureInfo_0);

        public static string CORRECT_CONTOUR_SUCCESS => ResourceManager.GetString("CORRECT_CONTOUR_SUCCESS", cultureInfo_0);

        public static string CorrectContoursSelectObjects => ResourceManager.GetString("CorrectContoursSelectObjects", cultureInfo_0);

        public static string COULD_TAKE_TIME_MESSAGE => ResourceManager.GetString("COULD_TAKE_TIME_MESSAGE", cultureInfo_0);

        public static string COUNTING_NODES_AND_CONTOURS => ResourceManager.GetString("COUNTING_NODES_AND_CONTOURS", cultureInfo_0);

        public static string Creating_PAIRS => ResourceManager.GetString("Creating_PAIRS", cultureInfo_0);

        public static byte[] CursorPaste
        {
            get
            {
                object obj = ResourceManager.GetObject("CursorPaste", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string CUT_EDGE => ResourceManager.GetString("CUT_EDGE", cultureInfo_0);

        public static string CUTTING_PATH => ResourceManager.GetString("CUTTING_PATH", cultureInfo_0);

        public static string CUTTING_PATH_WILL_BE_DELETED => ResourceManager.GetString("CUTTING_PATH_WILL_BE_DELETED", cultureInfo_0);

        public static string DarwRemnant => ResourceManager.GetString("DarwRemnant", cultureInfo_0);

        public static string DATA_ADD_FAILED => ResourceManager.GetString("DATA_ADD_FAILED", cultureInfo_0);

        public static string DATA_DELETE_FAILED => ResourceManager.GetString("DATA_DELETE_FAILED", cultureInfo_0);

        public static string DATA_UPDATE_FAILED => ResourceManager.GetString("DATA_UPDATE_FAILED", cultureInfo_0);

        public static string DATABASE => ResourceManager.GetString("DATABASE", cultureInfo_0);

        public static string DEFAULT_FILE_NAME => ResourceManager.GetString("DEFAULT_FILE_NAME", cultureInfo_0);

        public static string DELETE_FOLDER => ResourceManager.GetString("DELETE_FOLDER", cultureInfo_0);

        public static string DELETE_LEAD_TO_PERFORM_THIS_OPERATION => ResourceManager.GetString("DELETE_LEAD_TO_PERFORM_THIS_OPERATION", cultureInfo_0);

        public static string DELETE_SHEET => ResourceManager.GetString("DELETE_SHEET", cultureInfo_0);

        public static string DELETE_SHEET_ARE_YOU_SURE => ResourceManager.GetString("DELETE_SHEET_ARE_YOU_SURE", cultureInfo_0);

        public static string DELETE_SHEETS => ResourceManager.GetString("DELETE_SHEETS", cultureInfo_0);

        public static string DELETE_SHEETS_ARE_YOU_SURE => ResourceManager.GetString("DELETE_SHEETS_ARE_YOU_SURE", cultureInfo_0);

        public static byte[] DeleteLeadIn
        {
            get
            {
                object obj = ResourceManager.GetObject("DeleteLeadIn", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string DeleteLeadInAndAutoGenerate => ResourceManager.GetString("DeleteLeadInAndAutoGenerate", cultureInfo_0);

        public static string DETECT_ERROR => ResourceManager.GetString("DETECT_ERROR", cultureInfo_0);

        public static string DETECTING_INTERSECTION => ResourceManager.GetString("DETECTING_INTERSECTION", cultureInfo_0);

        public static string DETECTING_NOT_CONNECTED_POINTS => ResourceManager.GetString("DETECTING_NOT_CONNECTED_POINTS", cultureInfo_0);

        public static string DETECTING_OVERLAPPING => ResourceManager.GetString("DETECTING_OVERLAPPING", cultureInfo_0);

        public static string DetectingOverlappingIntersectionConnection => ResourceManager.GetString("DetectingOverlappingIntersectionConnection", cultureInfo_0);

        public static string DIAMETER_DIMENSION => ResourceManager.GetString("DIAMETER_DIMENSION", cultureInfo_0);

        public static string Dimension1 => ResourceManager.GetString("Dimension1", cultureInfo_0);

        public static string Dimension2 => ResourceManager.GetString("Dimension2", cultureInfo_0);

        public static string DIRECTORY_PATH_ERROR => ResourceManager.GetString("DIRECTORY_PATH_ERROR", cultureInfo_0);

        public static string DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION => ResourceManager.GetString("DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION", cultureInfo_0);

        public static string DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES => ResourceManager.GetString("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES", cultureInfo_0);

        public static string DivisionSnapPoint => ResourceManager.GetString("DivisionSnapPoint", cultureInfo_0);

        public static string DO_NOT_SHOW_THIS_MESSAGE_AGAIN => ResourceManager.GetString("DO_NOT_SHOW_THIS_MESSAGE_AGAIN", cultureInfo_0);

        public static string DO_YOU_WANT_TO_CONTINUE => ResourceManager.GetString("DO_YOU_WANT_TO_CONTINUE", cultureInfo_0);

        public static string DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER => ResourceManager.GetString("DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER", cultureInfo_0);

        public static string DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES => ResourceManager.GetString("DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES", cultureInfo_0);

        public static string DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH => ResourceManager.GetString("DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH", cultureInfo_0);

        public static string DO_YOU_WANT_TO_SAVE_FILE => ResourceManager.GetString("DO_YOU_WANT_TO_SAVE_FILE", cultureInfo_0);

        public static string DO_YOU_WANT_TO_SAVE_IT => ResourceManager.GetString("DO_YOU_WANT_TO_SAVE_IT", cultureInfo_0);

        public static string DO_YOU_WANT_TO_SAVE_SHEET_CHANGES => ResourceManager.GetString("DO_YOU_WANT_TO_SAVE_SHEET_CHANGES", cultureInfo_0);

        public static string DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE => ResourceManager.GetString("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE", cultureInfo_0);

        public static string DXF_FILE_EXPORT => ResourceManager.GetString("DXF_FILE_EXPORT", cultureInfo_0);

        public static string DXF_FILE_EXT => ResourceManager.GetString("DXF_FILE_EXT", cultureInfo_0);

        public static string DXF_FILE_FILTER => ResourceManager.GetString("DXF_FILE_FILTER", cultureInfo_0);

        public static string DXF_FILE_IMPORT => ResourceManager.GetString("DXF_FILE_IMPORT", cultureInfo_0);

        public static string EDIT_LEAD_IN_LEAD_OUT_MANUALLY => ResourceManager.GetString("EDIT_LEAD_IN_LEAD_OUT_MANUALLY", cultureInfo_0);

        public static string EditManualQuantity => ResourceManager.GetString("EditManualQuantity", cultureInfo_0);

        public static string ElapsedTime => ResourceManager.GetString("ElapsedTime", cultureInfo_0);

        public static string ELLIPSE => ResourceManager.GetString("ELLIPSE", cultureInfo_0);

        public static string EMPTY_MATERIAL => ResourceManager.GetString("EMPTY_MATERIAL", cultureInfo_0);

        public static string EMPTY_MATERIAL_TYPE => ResourceManager.GetString("EMPTY_MATERIAL_TYPE", cultureInfo_0);

        public static string END_POINT => ResourceManager.GetString("END_POINT", cultureInfo_0);

        public static string ENTER_FILE_NAME => ResourceManager.GetString("ENTER_FILE_NAME", cultureInfo_0);

        public static string ERROR => ResourceManager.GetString("ERROR", cultureInfo_0);

        public static string ERROR_HAS_BEEN_DETECTED_IN_SHAPE => ResourceManager.GetString("ERROR_HAS_BEEN_DETECTED_IN_SHAPE", cultureInfo_0);

        public static string ERROR_IN_SHAPE => ResourceManager.GetString("ERROR_IN_SHAPE", cultureInfo_0);

        public static string ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE => ResourceManager.GetString("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE", cultureInfo_0);

        public static string ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS => ResourceManager.GetString("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS", cultureInfo_0);

        public static string ESSI_FILE_EXT => ResourceManager.GetString("ESSI_FILE_EXT", cultureInfo_0);

        public static string ESSI_FILE_FILTER => ResourceManager.GetString("ESSI_FILE_FILTER", cultureInfo_0);

        public static string EXCEPTION_LOGGING_FAILED => ResourceManager.GetString("EXCEPTION_LOGGING_FAILED", cultureInfo_0);

        public static string Explode => ResourceManager.GetString("Explode", cultureInfo_0);

        public static string EXPORT_ERROR => ResourceManager.GetString("EXPORT_ERROR", cultureInfo_0);

        public static string ExtendSpecifyCuttingEdges => ResourceManager.GetString("ExtendSpecifyCuttingEdges", cultureInfo_0);

        public static string ExtendSpecifySegmentToExtend => ResourceManager.GetString("ExtendSpecifySegmentToExtend", cultureInfo_0);

        public static string ExtensionSnapPoint => ResourceManager.GetString("ExtensionSnapPoint", cultureInfo_0);

        public static string FAILED_TO_SAVE_SHEET => ResourceManager.GetString("FAILED_TO_SAVE_SHEET", cultureInfo_0);

        public static string FEATURE_DEVELOPMENT_ERROR => ResourceManager.GetString("FEATURE_DEVELOPMENT_ERROR", cultureInfo_0);

        public static string FEATURE_UNDER_DEVELOPMENT => ResourceManager.GetString("FEATURE_UNDER_DEVELOPMENT", cultureInfo_0);

        public static string File_Already_Added => ResourceManager.GetString("File_Already_Added", cultureInfo_0);

        public static string FILE_FORMAT => ResourceManager.GetString("FILE_FORMAT", cultureInfo_0);

        public static string FILE_NOT_FOUND => ResourceManager.GetString("FILE_NOT_FOUND", cultureInfo_0);

        public static string FILES_SAVED => ResourceManager.GetString("FILES_SAVED", cultureInfo_0);

        public static string FinalizingErrorDetectionProcess => ResourceManager.GetString("FinalizingErrorDetectionProcess", cultureInfo_0);

        public static string First => ResourceManager.GetString("First", cultureInfo_0);

        public static string FIRST_POINT => ResourceManager.GetString("FIRST_POINT", cultureInfo_0);

        public static string FIX_ERROR => ResourceManager.GetString("FIX_ERROR", cultureInfo_0);

        public static string FOLDER_ACCESS_DENIED => ResourceManager.GetString("FOLDER_ACCESS_DENIED", cultureInfo_0);

        public static string FOLDER_CONTAINS_INVALID_CHARACTERS => ResourceManager.GetString("FOLDER_CONTAINS_INVALID_CHARACTERS", cultureInfo_0);

        public static string FOLDER_NAME => ResourceManager.GetString("FOLDER_NAME", cultureInfo_0);

        public static string FOR_COMMONCUT_PARTS_LEAD_CAN_ONLY_BE_GENERATED_ON_COMMON_OBJECTS_OF_PART => ResourceManager.GetString("FOR_COMMONCUT_PARTS_LEAD_CAN_ONLY_BE_GENERATED_ON_COMMON_OBJECTS_OF_PART", cultureInfo_0);

        public static string GCODE_FILE_FILTER => ResourceManager.GetString("GCODE_FILE_FILTER", cultureInfo_0);

        public static string GENERATE_TOOLPATH => ResourceManager.GetString("GENERATE_TOOLPATH", cultureInfo_0);

        public static string GENERATE_TOOLPATH_BEFORE_EXPORT_FILE => ResourceManager.GetString("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE", cultureInfo_0);

        public static string GENERATE_TOOLPATH_BEFORE_SIMULATION => ResourceManager.GetString("GENERATE_TOOLPATH_BEFORE_SIMULATION", cultureInfo_0);

        public static string HEIGHT => ResourceManager.GetString("HEIGHT", cultureInfo_0);

        public static string IdleMode => ResourceManager.GetString("IdleMode", cultureInfo_0);

        public static string IMAGE => ResourceManager.GetString("IMAGE", cultureInfo_0);

        public static string Input_String_Was_Not_In_Correct_Format => ResourceManager.GetString("Input_String_Was_Not_In_Correct_Format", cultureInfo_0);

        public static string INSUFFICIENT_COPYASARRAY_PARTS => ResourceManager.GetString("INSUFFICIENT_COPYASARRAY_PARTS", cultureInfo_0);

        public static string INSUFFICIENT_GROUPING_PARTS => ResourceManager.GetString("INSUFFICIENT_GROUPING_PARTS", cultureInfo_0);

        public static string IntersectSnapPoint => ResourceManager.GetString("IntersectSnapPoint", cultureInfo_0);

        public static string INVALID => ResourceManager.GetString("INVALID", cultureInfo_0);

        public static string INVALID_COPYASARRAY_SHAPE => ResourceManager.GetString("INVALID_COPYASARRAY_SHAPE", cultureInfo_0);

        public static string INVALID_DIRECTORY_PATH => ResourceManager.GetString("INVALID_DIRECTORY_PATH", cultureInfo_0);

        public static string INVALID_GROUP_SHAPE => ResourceManager.GetString("INVALID_GROUP_SHAPE", cultureInfo_0);

        public static string INVALID_IS_DEFAULT_OFFSET_BY_VALUE => ResourceManager.GetString("INVALID_IS_DEFAULT_OFFSET_BY_VALUE", cultureInfo_0);

        public static string INVALID_LEAD_GENERATION => ResourceManager.GetString("INVALID_LEAD_GENERATION", cultureInfo_0);

        public static string INVALID_MARKING_ONLEAD => ResourceManager.GetString("INVALID_MARKING_ONLEAD", cultureInfo_0);

        public static string INVALID_MARKING_ONLEAD_INFO => ResourceManager.GetString("INVALID_MARKING_ONLEAD_INFO", cultureInfo_0);

        public static string INVALID_MATERIAL_TYPE => ResourceManager.GetString("INVALID_MATERIAL_TYPE", cultureInfo_0);

        public static string INVALID_OFFSET => ResourceManager.GetString("INVALID_OFFSET", cultureInfo_0);

        public static string INVALID_OFFSET_BY_VALUE => ResourceManager.GetString("INVALID_OFFSET_BY_VALUE", cultureInfo_0);

        public static string INVALID_OPERATION => ResourceManager.GetString("INVALID_OPERATION", cultureInfo_0);

        public static string INVALID_ORIGIN_POINT => ResourceManager.GetString("INVALID_ORIGIN_POINT", cultureInfo_0);

        public static string INVALID_PART_CONNECTION => ResourceManager.GetString("INVALID_PART_CONNECTION", cultureInfo_0);

        public static string INVALID_PART_CONNECTION_MESSAGE => ResourceManager.GetString("INVALID_PART_CONNECTION_MESSAGE", cultureInfo_0);

        public static string INVALID_PROPERTY_VALUE_MESSAGE => ResourceManager.GetString("INVALID_PROPERTY_VALUE_MESSAGE", cultureInfo_0);

        public static string INVALID_REMNANT_EXIST_ON_SHEET => ResourceManager.GetString("INVALID_REMNANT_EXIST_ON_SHEET", cultureInfo_0);

        public static string INVALID_SHAPE => ResourceManager.GetString("INVALID_SHAPE", cultureInfo_0);

        public static string INVALID_SHAPE_FOR_OFFSET => ResourceManager.GetString("INVALID_SHAPE_FOR_OFFSET", cultureInfo_0);

        public static string INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT => ResourceManager.GetString("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT", cultureInfo_0);

        public static string INVALID_URL => ResourceManager.GetString("INVALID_URL", cultureInfo_0);

        public static string Last => ResourceManager.GetString("Last", cultureInfo_0);

        public static string LAST_CUT_EDGE => ResourceManager.GetString("LAST_CUT_EDGE", cultureInfo_0);

        public static string LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE => ResourceManager.GetString("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE", cultureInfo_0);

        public static string LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE => ResourceManager.GetString("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE", cultureInfo_0);

        public static string LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION => ResourceManager.GetString("LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION", cultureInfo_0);

        public static string LEAD_GENERATION_FAILED => ResourceManager.GetString("LEAD_GENERATION_FAILED", cultureInfo_0);

        public static string LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES => ResourceManager.GetString("LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES", cultureInfo_0);

        public static string LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS => ResourceManager.GetString("LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS", cultureInfo_0);

        public static string LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE => ResourceManager.GetString("LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE", cultureInfo_0);

        public static string LEAD_IS_NOT_GENERATED_ON_OUTER_BEFORE_INNER => ResourceManager.GetString("LEAD_IS_NOT_GENERATED_ON_OUTER_BEFORE_INNER", cultureInfo_0);

        public static string LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION => ResourceManager.GetString("LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION", cultureInfo_0);

        public static string LEAD_SETTINGS => ResourceManager.GetString("LEAD_SETTINGS", cultureInfo_0);

        public static string LEAD_SETTINGS_SAVED => ResourceManager.GetString("LEAD_SETTINGS_SAVED", cultureInfo_0);

        public static string LEAD_SETTINGS_SAVING_FAILED => ResourceManager.GetString("LEAD_SETTINGS_SAVING_FAILED", cultureInfo_0);

        public static string LEADIN_LEADOUT_CAPTION => ResourceManager.GetString("LEADIN_LEADOUT_CAPTION", cultureInfo_0);

        public static string LENGTH => ResourceManager.GetString("LENGTH", cultureInfo_0);

        public static string LINE => ResourceManager.GetString("LINE", cultureInfo_0);

        public static string LINES_ARE_PARALLEL => ResourceManager.GetString("LINES_ARE_PARALLEL", cultureInfo_0);

        public static byte[] LineToArc
        {
            get
            {
                object obj = ResourceManager.GetObject("LineToArc", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string LineToArcSelectObjects => ResourceManager.GetString("LineToArcSelectObjects", cultureInfo_0);

        public static string Loading => ResourceManager.GetString("Loading", cultureInfo_0);

        public static string LoadPrevioiusNestedJob => ResourceManager.GetString("LoadPrevioiusNestedJob", cultureInfo_0);

        public static string LoadPrevioiusNestingShapes => ResourceManager.GetString("LoadPrevioiusNestingShapes", cultureInfo_0);

        public static string ManualCuttingOrder => ResourceManager.GetString("ManualCuttingOrder", cultureInfo_0);

        public static byte[] ManualCuttingOrder1
        {
            get
            {
                object obj = ResourceManager.GetObject("ManualCuttingOrder1", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string ManuallyAutotoolpathForPart => ResourceManager.GetString("ManuallyAutotoolpathForPart", cultureInfo_0);

        public static string MARKING_INTERSECT_HOLE => ResourceManager.GetString("MARKING_INTERSECT_HOLE", cultureInfo_0);

        public static string MARKING_NOTFIT => ResourceManager.GetString("MARKING_NOTFIT", cultureInfo_0);

        public static string MARKING_OPERATION_FAIL => ResourceManager.GetString("MARKING_OPERATION_FAIL", cultureInfo_0);

        public static string MARKING_OUT_OF_REMNANT => ResourceManager.GetString("MARKING_OUT_OF_REMNANT", cultureInfo_0);

        public static string MARKING_OUT_OF_SHAPE => ResourceManager.GetString("MARKING_OUT_OF_SHAPE", cultureInfo_0);

        public static string MATERIALMANAGEMENTCAPTION => ResourceManager.GetString("MATERIALMANAGEMENTCAPTION", cultureInfo_0);

        public static string MEASURE_DIMENSION => ResourceManager.GetString("MEASURE_DIMENSION", cultureInfo_0);

        public static byte[] MeetLines
        {
            get
            {
                object obj = ResourceManager.GetObject("MeetLines", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string MeetLinesSelectFirstLine => ResourceManager.GetString("MeetLinesSelectFirstLine", cultureInfo_0);

        public static string MeetLinesSelectSecondLine => ResourceManager.GetString("MeetLinesSelectSecondLine", cultureInfo_0);

        public static string MICRO_JOINT_NOT_VALID_AT_THIS_POINT => ResourceManager.GetString("MICRO_JOINT_NOT_VALID_AT_THIS_POINT", cultureInfo_0);

        public static string MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL => ResourceManager.GetString("MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL", cultureInfo_0);

        public static string MICROJOINT_CAN_NOT_PERFORM_ON_COMMON_CUT => ResourceManager.GetString("MICROJOINT_CAN_NOT_PERFORM_ON_COMMON_CUT", cultureInfo_0);

        public static string MidPointSnapPoint => ResourceManager.GetString("MidPointSnapPoint", cultureInfo_0);

        public static string MIRROR => ResourceManager.GetString("MIRROR", cultureInfo_0);

        public static string MOUSE_COORDI => ResourceManager.GetString("MOUSE_COORDI", cultureInfo_0);

        public static string MoveLeadInLeadOut => ResourceManager.GetString("MoveLeadInLeadOut", cultureInfo_0);

        public static string MULTIPLE_LINES_SELECTED => ResourceManager.GetString("MULTIPLE_LINES_SELECTED", cultureInfo_0);

        public static string NAME => ResourceManager.GetString("NAME", cultureInfo_0);

        public static string NearestSnapPoint => ResourceManager.GetString("NearestSnapPoint", cultureInfo_0);

        public static string NESTING_CANCELED => ResourceManager.GetString("NESTING_CANCELED", cultureInfo_0);

        public static string NESTING_COMPLETED => ResourceManager.GetString("NESTING_COMPLETED", cultureInfo_0);

        public static string NESTING_IN_PROGRESS => ResourceManager.GetString("NESTING_IN_PROGRESS", cultureInfo_0);

        public static string NESTING_PROGRESS_PLEASE_WAIT => ResourceManager.GetString("NESTING_PROGRESS_PLEASE_WAIT", cultureInfo_0);

        public static string NESTING_SAVED => ResourceManager.GetString("NESTING_SAVED", cultureInfo_0);

        public static string NO_CLOSED_SHAPE_FOUND => ResourceManager.GetString("NO_CLOSED_SHAPE_FOUND", cultureInfo_0);

        public static string NO_PARTS_AVAILABLE_ON_SHEET => ResourceManager.GetString("NO_PARTS_AVAILABLE_ON_SHEET", cultureInfo_0);

        public static string NO_SHAPE_FOUND => ResourceManager.GetString("NO_SHAPE_FOUND", cultureInfo_0);

        public static string NO_SHAPE_FOUND_FLYCUT => ResourceManager.GetString("NO_SHAPE_FOUND_FLYCUT", cultureInfo_0);

        public static string NODES_REDUCED_FROM_TO => ResourceManager.GetString("NODES_REDUCED_FROM_TO", cultureInfo_0);

        public static string NodeSnapPoint => ResourceManager.GetString("NodeSnapPoint", cultureInfo_0);

        public static string NOMATCH_SHAPES_FOUND_FOR_MARKING => ResourceManager.GetString("NOMATCH_SHAPES_FOUND_FOR_MARKING", cultureInfo_0);

        public static string NOT_CUT_EDGE => ResourceManager.GetString("NOT_CUT_EDGE", cultureInfo_0);

        public static string NOT_FOUND => ResourceManager.GetString("NOT_FOUND", cultureInfo_0);

        public static string NUMBER_OF_ARCS => ResourceManager.GetString("NUMBER_OF_ARCS", cultureInfo_0);

        public static string NUMBER_OF_LINES => ResourceManager.GetString("NUMBER_OF_LINES", cultureInfo_0);

        public static string Object_Rotated => ResourceManager.GetString("Object_Rotated", cultureInfo_0);

        public static byte[] Offset
        {
            get
            {
                object obj = ResourceManager.GetObject("Offset", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string Offset_Failed_Should_Continue_Processing => ResourceManager.GetString("Offset_Failed_Should_Continue_Processing", cultureInfo_0);

        public static string Offset_Failure_Warning => ResourceManager.GetString("Offset_Failure_Warning", cultureInfo_0);

        public static string OffsetSelectObjects => ResourceManager.GetString("OffsetSelectObjects", cultureInfo_0);

        public static string OffsetSelectOffsetSide => ResourceManager.GetString("OffsetSelectOffsetSide", cultureInfo_0);

        public static string OffsetSelectOffsetValue => ResourceManager.GetString("OffsetSelectOffsetValue", cultureInfo_0);

        public static string OffsetShapeSelectObjects => ResourceManager.GetString("OffsetShapeSelectObjects", cultureInfo_0);

        public static string OffsetShapeSelectOffsetSide => ResourceManager.GetString("OffsetShapeSelectOffsetSide", cultureInfo_0);

        public static string OffsetShapeSelectOffsetValue => ResourceManager.GetString("OffsetShapeSelectOffsetValue", cultureInfo_0);

        public static string ONLY_EDGE_BEVEL => ResourceManager.GetString("ONLY_EDGE_BEVEL", cultureInfo_0);

        public static string OPEN_NESTING_CAPTION => ResourceManager.GetString("OPEN_NESTING_CAPTION", cultureInfo_0);

        public static string OPERATION_FAIL_HAS_PATTERN => ResourceManager.GetString("OPERATION_FAIL_HAS_PATTERN", cultureInfo_0);

        public static string OPERATION_FAILED => ResourceManager.GetString("OPERATION_FAILED", cultureInfo_0);

        public static string OperationCancelled => ResourceManager.GetString("OperationCancelled", cultureInfo_0);

        public static string OperationCompleteSuccuess => ResourceManager.GetString("OperationCompleteSuccuess", cultureInfo_0);

        public static string OperationIsCancelled => ResourceManager.GetString("OperationIsCancelled", cultureInfo_0);

        public static string ORIGIN_POINT => ResourceManager.GetString("ORIGIN_POINT", cultureInfo_0);

        public static string OriginSnapPoint => ResourceManager.GetString("OriginSnapPoint", cultureInfo_0);

        public static string OUT_OF_SHEET => ResourceManager.GetString("OUT_OF_SHEET", cultureInfo_0);

        public static string PART_CONNECTION_IN_PROGRESS => ResourceManager.GetString("PART_CONNECTION_IN_PROGRESS", cultureInfo_0);

        public static string PART_IS_EXCLUDED => ResourceManager.GetString("PART_IS_EXCLUDED", cultureInfo_0);

        public static string PART_SPACING => ResourceManager.GetString("PART_SPACING", cultureInfo_0);

        public static string PerpendicularSnapPoint => ResourceManager.GetString("PerpendicularSnapPoint", cultureInfo_0);

        public static string PIERCING_WILL_OVERLAP_THE_PART => ResourceManager.GetString("PIERCING_WILL_OVERLAP_THE_PART", cultureInfo_0);

        public static string PLEASE_ENTER_VALID_UPDATE_URL => ResourceManager.GetString("PLEASE_ENTER_VALID_UPDATE_URL", cultureInfo_0);

        public static string PLEASE_INCREASE_TOLERANCE_VALUE => ResourceManager.GetString("PLEASE_INCREASE_TOLERANCE_VALUE", cultureInfo_0);

        public static string PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY => ResourceManager.GetString("PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY", cultureInfo_0);

        public static string PLEASE_TRY_AGAIN_BY_INCREASING_VALUE_OF_TOLERANCE => ResourceManager.GetString("PLEASE_TRY_AGAIN_BY_INCREASING_VALUE_OF_TOLERANCE", cultureInfo_0);

        public static string PLEASE_WAIT => ResourceManager.GetString("PLEASE_WAIT", cultureInfo_0);

        public static string PLEASE_WAIT_PERFORMING_NESTING => ResourceManager.GetString("PLEASE_WAIT_PERFORMING_NESTING", cultureInfo_0);

        public static string POINT => ResourceManager.GetString("POINT", cultureInfo_0);

        public static string POLY_LINE => ResourceManager.GetString("POLY_LINE", cultureInfo_0);

        public static string POLYGON => ResourceManager.GetString("POLYGON", cultureInfo_0);

        public static string PROBLEM_IN_CREATING_CAM_SHAPE => ResourceManager.GetString("PROBLEM_IN_CREATING_CAM_SHAPE", cultureInfo_0);

        public static string PROPERTY_NOT_SUPPORTED => ResourceManager.GetString("PROPERTY_NOT_SUPPORTED", cultureInfo_0);

        public static string QuadrantSnapPoint => ResourceManager.GetString("QuadrantSnapPoint", cultureInfo_0);

        public static string RADIUS => ResourceManager.GetString("RADIUS", cultureInfo_0);

        public static string RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES => ResourceManager.GetString("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES", cultureInfo_0);

        public static string RECTANGLE => ResourceManager.GetString("RECTANGLE", cultureInfo_0);

        public static string REDUCE_NODES => ResourceManager.GetString("REDUCE_NODES", cultureInfo_0);

        public static string ReducingPointsOfObject => ResourceManager.GetString("ReducingPointsOfObject", cultureInfo_0);

        public static string REFERENCE_POINT => ResourceManager.GetString("REFERENCE_POINT", cultureInfo_0);

        public static string REMAINING_SHEET_SAVED_TO_STOCK => ResourceManager.GetString("REMAINING_SHEET_SAVED_TO_STOCK", cultureInfo_0);

        public static string REMNANT => ResourceManager.GetString("REMNANT", cultureInfo_0);

        public static string REMNANT_HAS_NO_TOOLPATH => ResourceManager.GetString("REMNANT_HAS_NO_TOOLPATH", cultureInfo_0);

        public static string REMNANT_IS_REQUIRED => ResourceManager.GetString("REMNANT_IS_REQUIRED", cultureInfo_0);

        public static string REMNANT_MARKING_NOT_ALLOW => ResourceManager.GetString("REMNANT_MARKING_NOT_ALLOW", cultureInfo_0);

        public static string RemovingOverlappingObjects => ResourceManager.GetString("RemovingOverlappingObjects", cultureInfo_0);

        public static string RENESTING_REQUIRED => ResourceManager.GetString("RENESTING_REQUIRED", cultureInfo_0);

        public static string RESOLVEING_NOTCONNECTED_POINTS => ResourceManager.GetString("RESOLVEING_NOTCONNECTED_POINTS", cultureInfo_0);

        public static string RESOLVEING_OVERLAPPING => ResourceManager.GetString("RESOLVEING_OVERLAPPING", cultureInfo_0);

        public static string RESOLVING_INTERSECTION => ResourceManager.GetString("RESOLVING_INTERSECTION", cultureInfo_0);

        public static string ResolvingConnection => ResourceManager.GetString("ResolvingConnection", cultureInfo_0);

        public static string ResolvingIntersections => ResourceManager.GetString("ResolvingIntersections", cultureInfo_0);

        public static byte[] Rotate
        {
            get
            {
                object obj = ResourceManager.GetObject("Rotate", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string RotateWithMouse => ResourceManager.GetString("RotateWithMouse", cultureInfo_0);

        public static string ROTATION_ANGLE => ResourceManager.GetString("ROTATION_ANGLE", cultureInfo_0);

        public static string ROTATION_VALUE_MESSAGE => ResourceManager.GetString("ROTATION_VALUE_MESSAGE", cultureInfo_0);

        public static string RoundLines => ResourceManager.GetString("RoundLines", cultureInfo_0);

        public static string SAVE => ResourceManager.GetString("SAVE", cultureInfo_0);

        public static string SAVE_FILE => ResourceManager.GetString("SAVE_FILE", cultureInfo_0);

        public static string SAVED_PLATE => ResourceManager.GetString("SAVED_PLATE", cultureInfo_0);

        public static string SCALING_ERROR_SAMESCALE => ResourceManager.GetString("SCALING_ERROR_SAMESCALE", cultureInfo_0);

        public static string SCALLING_NOTE => ResourceManager.GetString("SCALLING_NOTE", cultureInfo_0);

        public static string SCALLING_VALUE_MESSAGE => ResourceManager.GetString("SCALLING_VALUE_MESSAGE", cultureInfo_0);

        public static string SECOND_POINT => ResourceManager.GetString("SECOND_POINT", cultureInfo_0);

        public static string SELECT_ANY_EDGE_OF_PART_TO_START_COMMONCUT => ResourceManager.GetString("SELECT_ANY_EDGE_OF_PART_TO_START_COMMONCUT", cultureInfo_0);

        public static string SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART => ResourceManager.GetString("SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART", cultureInfo_0);

        public static string SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE => ResourceManager.GetString("SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE", cultureInfo_0);

        public static string Select_Center_Point => ResourceManager.GetString("Select_Center_Point", cultureInfo_0);

        public static string SELECT_DIFFERENT_BEVEL_OBJECTS => ResourceManager.GetString("SELECT_DIFFERENT_BEVEL_OBJECTS", cultureInfo_0);

        public static string SELECT_EDGE_TO_START => ResourceManager.GetString("SELECT_EDGE_TO_START", cultureInfo_0);

        public static string SELECT_FILE => ResourceManager.GetString("SELECT_FILE", cultureInfo_0);

        public static string SELECT_FIRST_OBJECT => ResourceManager.GetString("SELECT_FIRST_OBJECT", cultureInfo_0);

        public static string SELECT_FIRST_POINT => ResourceManager.GetString("SELECT_FIRST_POINT", cultureInfo_0);

        public static string SELECT_FIRST_SHAPE => ResourceManager.GetString("SELECT_FIRST_SHAPE", cultureInfo_0);

        public static string Select_Location_To_Import_DXF => ResourceManager.GetString("Select_Location_To_Import_DXF", cultureInfo_0);

        public static string SELECT_OBJECT => ResourceManager.GetString("SELECT_OBJECT", cultureInfo_0);

        public static string Select_Referance_Point_To_Rotate => ResourceManager.GetString("Select_Referance_Point_To_Rotate", cultureInfo_0);

        public static string SELECT_REFERENCE_POINT => ResourceManager.GetString("SELECT_REFERENCE_POINT", cultureInfo_0);

        public static string SELECT_SECOND_OBJECT => ResourceManager.GetString("SELECT_SECOND_OBJECT", cultureInfo_0);

        public static string SELECT_SECOND_POINT => ResourceManager.GetString("SELECT_SECOND_POINT", cultureInfo_0);

        public static string SELECT_SECOND_SHAPE => ResourceManager.GetString("SELECT_SECOND_SHAPE", cultureInfo_0);

        public static string SELECT_SHAPE => ResourceManager.GetString("SELECT_SHAPE", cultureInfo_0);

        public static string SELECT_SHAPE_TO_EDIT_PROPERTY => ResourceManager.GetString("SELECT_SHAPE_TO_EDIT_PROPERTY", cultureInfo_0);

        public static string Select_Start_Point => ResourceManager.GetString("Select_Start_Point", cultureInfo_0);

        public static string SELECT_TEXT_SHAPE => ResourceManager.GetString("SELECT_TEXT_SHAPE", cultureInfo_0);

        public static string SelectFirstLine => ResourceManager.GetString("SelectFirstLine", cultureInfo_0);

        public static string SELECTION_ERROR_SELECTSHAPE => ResourceManager.GetString("SELECTION_ERROR_SELECTSHAPE", cultureInfo_0);

        public static string SelectSecondLine => ResourceManager.GetString("SelectSecondLine", cultureInfo_0);

        public static string SEQUENCECHANGE_WARNING => ResourceManager.GetString("SEQUENCECHANGE_WARNING", cultureInfo_0);

        public static string SetOptionsForPdfExport => ResourceManager.GetString("SetOptionsForPdfExport", cultureInfo_0);

        public static string Shape_Deleted => ResourceManager.GetString("Shape_Deleted", cultureInfo_0);

        public static string SHAPE_HAS_NO_LEAD => ResourceManager.GetString("SHAPE_HAS_NO_LEAD", cultureInfo_0);

        public static string SHAPE_IS_CLOSED => ResourceManager.GetString("SHAPE_IS_CLOSED", cultureInfo_0);

        public static string SHAPE_OUT_OF_SHEET => ResourceManager.GetString("SHAPE_OUT_OF_SHEET", cultureInfo_0);

        public static string SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH => ResourceManager.GetString("SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH", cultureInfo_0);

        public static string SHAPES_ARE_ALREADY_EXPLODED => ResourceManager.GetString("SHAPES_ARE_ALREADY_EXPLODED", cultureInfo_0);

        public static string SHAPES_OUT_OF_SHEET => ResourceManager.GetString("SHAPES_OUT_OF_SHEET", cultureInfo_0);

        public static string SHEET_INFO_SAVED => ResourceManager.GetString("SHEET_INFO_SAVED", cultureInfo_0);

        public static string SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO => ResourceManager.GetString("SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO", cultureInfo_0);

        public static string SHEET_MARGIN_ERROR => ResourceManager.GetString("SHEET_MARGIN_ERROR", cultureInfo_0);

        public static string SHEET_NAME_TO_SAVE => ResourceManager.GetString("SHEET_NAME_TO_SAVE", cultureInfo_0);

        public static string SHEET_NESTING_SAVED => ResourceManager.GetString("SHEET_NESTING_SAVED", cultureInfo_0);

        public static string SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT => ResourceManager.GetString("SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT", cultureInfo_0);

        public static string SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT => ResourceManager.GetString("SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT", cultureInfo_0);

        public static string SIDE => ResourceManager.GetString("SIDE", cultureInfo_0);

        public static string SIDES => ResourceManager.GetString("SIDES", cultureInfo_0);

        public static string SIDES_VALUE_MESSAGE => ResourceManager.GetString("SIDES_VALUE_MESSAGE", cultureInfo_0);

        public static string SLANT_MUST_BE_BETWEEN_90_TO_90 => ResourceManager.GetString("SLANT_MUST_BE_BETWEEN_90_TO_90", cultureInfo_0);

        public static string SOME_CONTOURS_HAVE_NOT_BEEN_CUT => ResourceManager.GetString("SOME_CONTOURS_HAVE_NOT_BEEN_CUT", cultureInfo_0);

        public static string SPECIFY_CURVED_OBJECT => ResourceManager.GetString("SPECIFY_CURVED_OBJECT", cultureInfo_0);

        public static string Spline => ResourceManager.GetString("Spline", cultureInfo_0);

        public static string STANDARD_PART_SETTINGS => ResourceManager.GetString("STANDARD_PART_SETTINGS", cultureInfo_0);

        public static string STANDARD_PART_SETTINGS_SAVED => ResourceManager.GetString("STANDARD_PART_SETTINGS_SAVED", cultureInfo_0);

        public static string STANDARD_PART_SETTINGS_SAVING_FAILED => ResourceManager.GetString("STANDARD_PART_SETTINGS_SAVING_FAILED", cultureInfo_0);

        public static string START_POINT => ResourceManager.GetString("START_POINT", cultureInfo_0);

        public static string StepLines => ResourceManager.GetString("StepLines", cultureInfo_0);

        public static string STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT => ResourceManager.GetString("STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT", cultureInfo_0);

        public static string TangentSnapPoint => ResourceManager.GetString("TangentSnapPoint", cultureInfo_0);

        public static string TEXT => ResourceManager.GetString("TEXT", cultureInfo_0);

        public static string TEXT_TO_VECTOR => ResourceManager.GetString("TEXT_TO_VECTOR", cultureInfo_0);

        public static string THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION => ResourceManager.GetString("THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION", cultureInfo_0);

        public static string THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY => ResourceManager.GetString("THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY", cultureInfo_0);

        public static string Toolpath_Cleared => ResourceManager.GetString("Toolpath_Cleared", cultureInfo_0);

        public static string TOP => ResourceManager.GetString("TOP", cultureInfo_0);

        public static string TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS => ResourceManager.GetString("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS", cultureInfo_0);

        public static string TRAINING_VIDEOS => ResourceManager.GetString("TRAINING_VIDEOS", cultureInfo_0);

        public static string TRANSPARENCY => ResourceManager.GetString("TRANSPARENCY", cultureInfo_0);

        public static byte[] Trim
        {
            get
            {
                object obj = ResourceManager.GetObject("Trim", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string TrimExtendSelectObjects => ResourceManager.GetString("TrimExtendSelectObjects", cultureInfo_0);

        public static string TrimExtendSelectTrimToLine => ResourceManager.GetString("TrimExtendSelectTrimToLine", cultureInfo_0);

        public static string TrimSpecifyCuttingEdges => ResourceManager.GetString("TrimSpecifyCuttingEdges", cultureInfo_0);

        public static string TrimSpecifySegmentToTrim => ResourceManager.GetString("TrimSpecifySegmentToTrim", cultureInfo_0);

        public static string TRYLEADDELETE_INFO => ResourceManager.GetString("TRYLEADDELETE_INFO", cultureInfo_0);

        public static string UNIQUE_MATERIAL_NAME => ResourceManager.GetString("UNIQUE_MATERIAL_NAME", cultureInfo_0);

        public static string UNIQUE_MATERIAL_THICKNESS => ResourceManager.GetString("UNIQUE_MATERIAL_THICKNESS", cultureInfo_0);

        public static string UNIQUE_MATERIALTYPE_NAME => ResourceManager.GetString("UNIQUE_MATERIALTYPE_NAME", cultureInfo_0);

        public static string UPDATE_SHEET_STOCK => ResourceManager.GetString("UPDATE_SHEET_STOCK", cultureInfo_0);

        public static string VAL_MATERIAL_DELETE => ResourceManager.GetString("VAL_MATERIAL_DELETE", cultureInfo_0);

        public static string VAL_MATERIAL_TYPE_DELETE => ResourceManager.GetString("VAL_MATERIAL_TYPE_DELETE", cultureInfo_0);

        public static string VALID_MATERIAL_DENSITY => ResourceManager.GetString("VALID_MATERIAL_DENSITY", cultureInfo_0);

        public static string VALID_MATERIAL_NAME => ResourceManager.GetString("VALID_MATERIAL_NAME", cultureInfo_0);

        public static string VALID_MATERIALTYPE_NAME => ResourceManager.GetString("VALID_MATERIALTYPE_NAME", cultureInfo_0);

        public static string VALID_TEXT_SHAPE => ResourceManager.GetString("VALID_TEXT_SHAPE", cultureInfo_0);

        public static string VALIDATE_CUTTING_TOOL => ResourceManager.GetString("VALIDATE_CUTTING_TOOL", cultureInfo_0);

        public static string VALMSG_MATERIAL_THICKNESS => ResourceManager.GetString("VALMSG_MATERIAL_THICKNESS", cultureInfo_0);

        public static string VALMSG_MATERIAL_THICKNESS_OFFSET_CUTTING => ResourceManager.GetString("VALMSG_MATERIAL_THICKNESS_OFFSET_CUTTING", cultureInfo_0);

        public static string VALMSG_MATERIALTYPE_NAME => ResourceManager.GetString("VALMSG_MATERIALTYPE_NAME", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE1 => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE1", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE2 => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE2", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE3 => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE3", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE4 => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE4", cultureInfo_0);

        public static string VALUE_NOT_FOUND_DATABASE5 => ResourceManager.GetString("VALUE_NOT_FOUND_DATABASE5", cultureInfo_0);

        public static string VertexSnapPoint => ResourceManager.GetString("VertexSnapPoint", cultureInfo_0);

        public static string WANT_TO_REMOVE_ALL_OBJECTS => ResourceManager.GetString("WANT_TO_REMOVE_ALL_OBJECTS", cultureInfo_0);

        public static string Warning => ResourceManager.GetString("Warning", cultureInfo_0);

        public static string WATCH_AND_DOWNLOAD_ALL_TRAINING_VIDEOS_FROM_WEBSITE => ResourceManager.GetString("WATCH_AND_DOWNLOAD_ALL_TRAINING_VIDEOS_FROM_WEBSITE", cultureInfo_0);

        public static string WIDTH => ResourceManager.GetString("WIDTH", cultureInfo_0);

        public static byte[] Zoom
        {
            get
            {
                object obj = ResourceManager.GetObject("Zoom", cultureInfo_0);
                return (byte[])obj;
            }
        }

        public static string ZoomStarted => ResourceManager.GetString("ZoomStarted", cultureInfo_0);

        internal MessageContainer()
        {
        }
    }
}
