using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using SteelsCAM.Appearance;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using WindowInteropHelper = System.Windows.Interop.WindowInteropHelper;

using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

public static class Common
{
	public static class StatusBarMessages
	{
		public const string ENTER_THE_LENGTH_AND_ANGLE_VALUES = "ENTER_THE_LENGTH_AND_ANGLE_VALUES";

		public const string ENTER_THE_LENGHT_AND_WIDTH_VALUES = "ENTER_THE_LENGHT_AND_WIDTH_VALUES";

		public const string ENTER_THE_DIAMETER_OR_RADIUS_VALUES = "ENTER_THE_DIAMETER_OR_RADIUS_VALUES";

		public const string ENTER_THE_SIDES_QUANTITY = "ENTER_THE_SIDES_QUANTITY";

		public const string ENTER_THE_CENTER_POINT_OR_SELECT_WITH_MOUSE = "ENTER_THE_CENTER_POINT_OR_SELECT_WITH_MOUSE";

		public const string ENTER_THE_RADIUS_VALUE = "ENTER_THE_RADIUS_VALUE";

		public const string ENTER_THE_START_ANGLE_OR_SELECT_WITH_MOUSE = "ENTER_THE_START_ANGLE_OR_SELECT_WITH_MOUSE";

		public const string ENTER_THE_END_ANGLE_OR_SELECT_WITH_MOUSE = "ENTER_THE_END_ANGLE_OR_SELECT_WITH_MOUSE";

		public const string ENTER_THE_START_POINT_OR_SELECT_WITH_MOUSE = "ENTER_THE_START_POINT_OR_SELECT_WITH_MOUSE";

		public const string SELECT_THE_END_POINT = "SELECT_THE_END_POINT";

		public const string ENTER_THE_MINOR_RADIUS = "ENTER_THE_MINOR_RADIUS";

		public const string ENTER_THE_MAJOR_RADIUS = "ENTER_THE_MAJOR_RADIUS";

		public const string IDLE_MODE = "IDLE_MODE";

		public const string SELECT_START_POINT = "SELECT_START_POINT";

		public const string RIGHT_CLICK_THE_MOUSE = "RIGHT_CLICK_THE_MOUSE";

		public const string SELECT_CENTER_POINT = "SELECT_CENTER_POINT";

		public const string INPUT_LENGTH_WIDTH = "INPUT_LENGTH_WIDTH";

		public const string SELECT_REFERENCE_POINT = "SELECT_REFERENCE_POINT";

		public const string INPUT_RADIUS = "INPUT_RADIUS";

		public const string INPUT_THE_DIMENSION = "INPUT_THE_DIMENSION";

		public const string INPUT_TOLERANCE_VALUE = "INPUT_TOLERANCE_VALUE";

		public const string OPERATION_FAILED = "OPERATION_FAILED";

		public const string SELECT_SECOND_POINT = "SELECT_SECOND_POINT";

		public const string REFERENCE_POINT = "REFERENCE_POINT";

		public const string ROTATION_ANGLE = "ROTATION_ANGLE";

		public const string SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR = "SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR";

		public const string SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD = "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";

		public const string INPUT_TOLERANCE_VALUE_CLICK_APPLY = "INPUT_TOLERANCE_VALUE_CLICK_APPLY";

		public const string ON = "ON";

		public const string OFF = "OFF";

		public const string SELECTION_MODE = "SELECTION_MODE";

		public const string SELECTION_MODE_PART = "SELECTION_MODE_PART";

		public const string SELECTION_MODE_CONTOUR = "SELECTION_MODE_CONTOUR";

		public const string SELECTION_MODE_EDGE = "SELECTION_MODE_EDGE";

		public const string SELECT_APPLICATION_ON_THE_WINDOW = "SELECT_APPLICATION_ON_THE_WINDOW";

		public const string LINE = "LINE";

		public const string INPUT_LENGTH_AND_ANGLE = "INPUT_LENGTH_AND_ANGLE";

		public const string LINE_SELECT_START_POINT = "LINE_SELECT_START_POINT";

		public const string SPLINE = "SPLINE";

		public const string SELECT_NEXT_POINT = "SELECT_NEXT_POINT";

		public const string PRESS_ENTER_TO_END = "PRESS_ENTER_TO_END";

		public const string RECTANGLE = "RECTANGLE";

		public const string INPUT_LENGTH_WIDTH_AND_ANGLE = "INPUT_LENGTH_WIDTH_AND_ANGLE";

		public const string CIRCLE = "CIRCLE";

		public const string POLYGON = "POLYGON";

		public const string INPUT_SIDES_RADIUS = "INPUT_SIDES_RADIUS";

		public const string ARC = "ARC";

		public const string POINT = "POINT";

		public const string ELLIPSE = "ELLIPSE";

		public const string SLOT = "SLOT";

		public const string TRIM = "TRIM";

		public const string SELECT_UNWANTED_OBJECTS = "SELECT_UNWANTED_OBJECTS";

		public const string EXTEND = "EXTEND";

		public const string SELECT_THE_OBJECT_TO_BE_EXTENDED_TO = "SELECT_THE_OBJECT_TO_BE_EXTENDED_TO";

		public const string CLICK_ON_THE_OBJECT_TO_EXTEND = "CLICK_ON_THE_OBJECT_TO_EXTEND";

		public const string OFFSET = "OFFSET";

		public const string INPUT_THE_OFFSET_VALUE = "INPUT_THE_OFFSET_VALUE";

		public const string SELECT_OFFSET_SIDE = "SELECT_OFFSET_SIDE";

		public const string SCALE = "SCALE";

		public const string INPUT_SCALE_VALUE = "INPUT_SCALE_VALUE";

		public const string CHAMFER = "CHAMFER";

		public const string SELECT_FIRST_EDGE = "SELECT_FIRST_EDGE";

		public const string SELECT_SECOND_EDGE = "SELECT_SECOND_EDGE";

		public const string STEPLINE = "STEPLINE";

		public const string ROUNDCORNER = "ROUNDCORNER";

		public const string SHAPELIBRARY = "SHAPELIBRARY";

		public const string SELECT_SHAPE = "SELECT_SHAPE";

		public const string TEXTTOOLS = "TEXTTOOLS";

		public const string INPUT_TEXT_VARIABLE = "INPUT_TEXT_VARIABLE";

		public const string DETECTERROR = "DETECTERROR";

		public const string CLICK_DETECT_ERROR = "CLICK_DETECT_ERROR";

		public const string DETECT_ERROR_FIX_ERROR = "DETECT_ERROR_FIX_ERROR";

		public const string REDUCENODE = "REDUCENODE";

		public const string SELECTSHAPE = "SELECTSHAPE";

		public const string SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION = "SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION";

		public const string SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_EDGE_SELECTION_MODE = "SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_EDGE_SELECTION_MODE";

		public const string SELECT_EDGE_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_OBJECT_SELECTION_MODE = "SELECT_EDGE_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_OBJECT_SELECTION_MODE";

		public const string MOVESHAPE = "MOVESHAPE";

		public const string INPUT_DISTANCE_AND_ANGLE = "INPUT_DISTANCE_AND_ANGLE";

		public const string COPYSHAPE = "COPYSHAPE";

		public const string INPUT_DISTANCE_BETWEEN_ANGLE = "INPUT_DISTANCE_BETWEEN_ANGLE";

		public const string COPYARRAY = "COPYARRAY";

		public const string INPUT_VARIABLES = "INPUT_VARIABLES";

		public const string MIRRORCAD = "MIRRORCAD";

		public const string SELECT_MIRROR_LINE_FIRST_POINT = "SELECT_MIRROR_LINE_FIRST_POINT";

		public const string SELECT_MIRROR_LINE_SECOND_POINT = "SELECT_MIRROR_LINE_SECOND_POINT";

		public const string ROTATECAD = "ROTATECAD";

		public const string INPUT_ROTATE_ANGLE = "INPUT_ROTATE_ANGLE";

		public const string HORIZONTAL_DIMENSION = "HORIZONTAL_DIMENSION";

		public const string VERTICAL_DIMENSION = "VERTICAL_DIMENSION";

		public const string POLAR_DIMENSION = "POLAR_DIMENSION";

		public const string ANGULAR_DIMENSION = "ANGULAR_DIMENSION";

		public const string SELECT_FIRST_OBJECT = "SELECT_FIRST_OBJECT";

		public const string SELECT_SECOND_OBJECT = "SELECT_SECOND_OBJECT";

		public const string DIAMETER_DIMENSION = "DIAMETER_DIMENSION";

		public const string SELECT_OBJECT = "SELECT_OBJECT";

		public const string COMMONCUTSELECTION = "COMMONCUTSELECTION";

		public const string CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT = "CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT";

		public const string PRESS_I_TO_SELECT_NEW_OBJECT = "PRESS_I_TO_SELECT_NEW_OBJECT";

		public const string PATTERN = "PATTERN";

		public const string SELECT_COMMON_CUT_OBJECT = "SELECT_COMMON_CUT_OBJECT";

		public const string SELECT_OBJECT_TO_INITIATE_PATTERN = "SELECT_OBJECT_TO_INITIATE_PATTERN";

		public const string CLICK_ON_ARROW_TO_SELECT_DIRECTION = "CLICK_ON_ARROW_TO_SELECT_DIRECTION";

		public const string PRESS_I_TO_START_NEW_PATTERN = "PRESS_I_TO_START_NEW_PATTERN";

		public const string DELETE_PATTERN = "DELETE_PATTERN";

		public const string CLICK_ON_PATTERN_TO_DELETE = "CLICK_ON_PATTERN_TO_DELETE";

		public const string NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS = "NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS";

		public const string CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE = "CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE";

		public const string CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD = "CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";

		public const string INPUT_THE_CONNECTION_WIDTH = "INPUT_THE_CONNECTION_WIDTH";

		public const string SELECT_CONNECTION_START_POINT = "SELECT_CONNECTION_START_POINT";

		public const string SELECT_CONNECTION_END_POINT = "SELECT_CONNECTION_END_POINT";

		public const string CLICK_ON_CONNECTION_TO_DELETE = "CLICK_ON_CONNECTION_TO_DELETE";

		public const string DRAW_REMNANT_PATH = "DRAW_REMNANT_PATH";

		public const string REMNANT_SHEET_AREA = "REMNANT_SHEET_AREA";

		public const string DELETE_REMNANT_PATH = "DELETE_REMNANT_PATH";

		public const string CLICK_THE_WANTED_CORNER = "CLICK_THE_WANTED_CORNER";

		public const string SELECT_THE_CORNER_TO_BE_DELETED = "SELECT_THE_CORNER_TO_BE_DELETED";

		public const string SELECT_ANY_POINT_ON_THE_CUTTING_PATH = "SELECT_ANY_POINT_ON_THE_CUTTING_PATH";

		public const string PRESS_F9_TO_PREVIEW_BEVEL = "PRESS_F9_TO_PREVIEW_BEVEL";

		public const string CLICK_ON_AN_OBJECT_TO_DELETE_BEVEL = "CLICK_ON_AN_OBJECT_TO_DELETE_BEVEL";

		public const string SELECT_FIRST_BEVEL_OBJECT = "SELECT_FIRST_BEVEL_OBJECT";

		public const string SELECT_SECOND_BEVEL_OBJECT = "SELECT_SECOND_BEVEL_OBJECT";

		public const string PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH = "PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH";

		public const string PRESS_CTRL_PLUS_TO_MEET_OBJECTS = "PRESS_CTRL_PLUS_TO_MEET_OBJECTS";

		public const string CLICK_ON_LEAD_IN_LEAD_OUT_TO_CONVERT = "CLICK_ON_LEAD_IN_LEAD_OUT_TO_CONVERT";

		public const string SELECT_AN_EDGE_FOR_LAST_CUT = "SELECT_AN_EDGE_FOR_LAST_CUT";

		public const string CLICK_ON_EDGE_TO_GENERATE_LEAD_POINT = "CLICK_ON_EDGE_TO_GENERATE_LEAD_POINT";

		public const string CLICK_ON_PIERCING_HOLE_THAT_YOU_WANT_TO_MAKE_BEVEL_PIERCING_HOLE = "CLICK_ON_PIERCING_HOLE_THAT_YOU_WANT_TO_MAKE_BEVEL_PIERCING_HOLE";

		public const string CLICK_ON_LOOP_THAT_YOU_WANT_TO_MODIFY = "CLICK_ON_LOOP_THAT_YOU_WANT_TO_MODIFY";

		public const string DRAG_MOUSE_TO_MODIFY_RADIUS_OR_LENGHT_OF_LOOP = "DRAG_MOUSE_TO_MODIFY_RADIUS_OR_LENGHT_OF_LOOP";

		public const string TEMPORARY_TRACKING_STATUS = "TEMPORARY_TRACKING_STATUS";

		public const string TEMPORARY_TRACKING_ACQUISITION_METHOD_STATUS = "TEMPORARY_TRACKING_ACQUISITION_METHOD_STATUS";

		public const string TEMPORARY_TRACKING_ACQUISITION_METHOD_SHORT_CUT = "TEMPORARY_TRACKING_ACQUISITION_METHOD_SHORT_CUT";

		public const string AUTOMATIC_ACQUISITION = "AUTOMATIC_ACQUISITION";

		public const string SHIFT_TO_ACQUIRE = "SHIFT_TO_ACQUIRE";

		public const string SELECT_AN_EDGE_TO_CUT = "SELECT_AN_EDGE_TO_CUT";

		public const string SELECT_AN_EDGE_NOT_TO_CUT = "SELECT_AN_EDGE_NOT_TO_CUT";

		public const string SELECT_EDGE_FOR_CUTTING_DIRECTION = "SELECT_EDGE_FOR_CUTTING_DIRECTION";
	}

	public const string DashSeperator = "---------------------------------------------------------------------------------";

	public const string DXF_DIMENSION_TEXT_STYLE = "SerifStyle";

	public const string DXF_DIMENSION_FONT_FAMILY = "Microsoft Sans Serif";

	public const string DXF_DIMENSION_FONT_FAMILY_TRUE_TYPE = "Microsoft Sans Serif.ttf";

	public const string DXF_CREATED_BY = "Created By Steel's CAM V";

	public const double DefaultWidth = 4.0;

	public const Keys DefaultPanKey = Keys.Alt;

	public const double DefaultZoomFactor = 0.4000000059604645;

	public const double DefaultZoom = 1.0;

	public const double MaxZoom = 15.0;

	public const double ZoomFactor = 0.20000000298023224;

	public const string DefaultPdfExportCustomerName = "";

	public const int DefaultNodePointRectWidthHeight = 5;

	public const int DefaultSnapPointRectWidthHeight = 7;

	public const int Precision = 6;

	public const int ESSIDisplayPrecision = 5;

	public const int SmallPrecision = 4;

	public const double SmallPrecisionValue = 0.0001;

	public const double Angle90 = Math.PI / 2.0;

	public const double Angle180 = Math.PI;

	public const double Angle270 = 4.71238898038469;

	public const int DimensionPrecision = 4;

	public const Keys DefaultDeleteKey = Keys.Delete;

	public const Keys DefaultZoomInKey = Keys.Add;

	public const Keys DefaultZoomOutKey = Keys.Subtract;

	public const Keys DefaultCancelKey = Keys.Escape;

	public const Keys DefaultAddKeyForSelection = Keys.Shift;

	public const Keys DefaultToggleKeyForSelection = Keys.Control;

	public const Keys DefaultSelectAllKey = Keys.A;

	public const Keys PerpendicularSnapKey = Keys.P;

	public const Keys TangentSnapKey = Keys.T;

	public const Keys ObjectsSelectionDoneKey = Keys.D;

	public const Keys ROTATEBY90ANGLEKey = Keys.Home;

	public const Keys REVERSEROTATEBY90ANGLEKey = Keys.End;

	public const Keys ControlKey = Keys.ControlKey;

	public const string ElapsedTime = "ElapsedTime";

	public const string Cancel = "Cancel";

	public const string CancellingOperation = "CancellingOperation";

	public const string SELECT_SHAPE_TO_EDIT_PROPERTY = "SELECT_SHAPE_TO_EDIT_PROPERTY";

	public const string SELECTION_ERROR_SELECTSHAPE = "SELECTION_ERROR_SELECTSHAPE";

	public const string INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT = "INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT";

	public const string SHAPES_ARE_ALREADY_EXPLODED = "SHAPES_ARE_ALREADY_EXPLODED";

	public const string MARKING_OPERATION_FAIL = "MARKING_OPERATION_FAIL";

	public const string MARKING_INTERSECT_HOLE = "MARKING_INTERSECT_HOLE";

	public const string MARKING_NOTFIT = "MARKING_NOTFIT";

	public const string MARKING_OUT_OF_SHAPE = "MARKING_OUT_OF_SHAPE";

	public const string MARKING_OUT_OF_REMNANT = "MARKING_OUT_OF_REMNANT";

	public const string REMNANT_MARKING_NOT_ALLOW = "REMNANT_MARKING_NOT_ALLOW";

	public const string BEVEL = "BEVEL";

	public const string TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS = "TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS";

	public const string BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS = "BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS";

	public const string SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART = "SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART";

	public const string SELECT_DIFFERENT_BEVEL_OBJECTS = "SELECT_DIFFERENT_BEVEL_OBJECTS";

	public const string SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE = "SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE";

	public const string BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES = "BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES";

	public const string DO_YOU_WANT_TO_CONTINUE = "DO_YOU_WANT_TO_CONTINUE";

	public const string C_AXIS_FAILED = "C_AXIS_FAILED";

	public const string REMNANT = "REMNANT";

	public const string AUTO_REMNANT_IS_ALREADY_EXIST_DO_YOU_WANT_TO_UPDATE = "AUTO_REMNANT_IS_ALREADY_EXIST_DO_YOU_WANT_TO_UPDATE";

	public const string INVALID_REMNANT_EXIST_ON_SHEET = "INVALID_REMNANT_EXIST_ON_SHEET";

	public const string NO_CLOSED_SHAPE_FOUND = "NO_CLOSED_SHAPE_FOUND";

	public const string CLOSED_SHAPE = "CLOSED_SHAPE";

	public const string FEATURE_UNDER_DEVELOPMENT = "FEATURE_UNDER_DEVELOPMENT";

	public const string FEATURE_DEVELOPMENT_ERROR = "FEATURE_DEVELOPMENT_ERROR";

	public const string ANGLE_VALUE_MESSAGE = "ANGLE_VALUE_MESSAGE";

	public const string ERROR = "ERROR";

	public const string COULD_TAKE_TIME_MESSAGE = "COULD_TAKE_TIME_MESSAGE";

	public const string CONTINUE = "CONTINUE";

	public const string SCALING_ERROR_SAMESCALE = "SCALING_ERROR_SAMESCALE";

	public const string SCALLING_NOTE = "SCALLING_NOTE";

	public const string CAM_SHAPE_ADD_MESSAGE = "CAM_SHAPE_ADD_MESSAGE";

	public const string CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE = "CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE";

	public const string AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION = "AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION";

	public const string AUTO_COMMON_CUT_LEAD_GENERATION_FAILED = "AUTO_COMMON_CUT_LEAD_GENERATION_FAILED";

	public const string NESTING_SAVED = "NESTING_SAVED";

	public const string DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH = "DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH";

	public const string OPEN_NESTING_CAPTION = "OPEN_NESTING_CAPTION";

	public const string DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES = "DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES";

	public const string MIRROR = "MIRROR";

	public const string LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS = "LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS";

	public const string DO_NOT_SHOW_THIS_MESSAGE_AGAIN = "DO_NOT_SHOW_THIS_MESSAGE_AGAIN";

	public const string LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION = "LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION";

	public const string PIERCING_WILL_OVERLAP_THE_PART = "PIERCING_WILL_OVERLAP_THE_PART";

	public const string LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES = "LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES";

	public const string EDIT_LEAD_IN_LEAD_OUT_MANUALLY = "EDIT_LEAD_IN_LEAD_OUT_MANUALLY";

	public const string CHANGE_CUTTINGSEQUENCE = "CHANGE_CUTTINGSEQUENCE";

	public const string NEWSEQUENCE_PLACEHOLDER = "#NEWSEQUENCE#";

	public const string EXISTINGSEQUENCE_PLACEHOLDER = "#EXISTINGSEQUENCE#";

	public const string SEQUENCECHANGE_WARNING = "SEQUENCECHANGE_WARNING";

	public const string CAM_SHAPE_INVALID = "CAM_SHAPE_INVALID";

	public const string CAM_SHAPE_CHECK_EEROR = "CAM_SHAPE_CHECK_EEROR";

	public const string CLOSE_SHAPE_CHECK_EEROR = "CLOSE_SHAPE_CHECK_EEROR";

	public const string SHAPE_IS_CLOSED = "SHAPE_IS_CLOSED";

	public const string CHECK_CLOSED_SHAPE = "CHECK_CLOSED_SHAPE";

	public const string SELECT_SHAPE = "SELECT_SHAPE";

	public const string CAD_CAM_FILE_FILTER = "CADCAM Files .CCA|*.CCA";

	public const string DXF_FILE_FILTER = "DXF Files .DXF|*.DXF";

	public const string CAM_FILE_FILTER = "CAM Files .CCM|*.CCM";

	public const string GCODE_FILE_FILTER = "CAM Files .CAM|*.CAM";

	public const string ESSI_FILE_FILTER = "ESSI Files .mpg|*.mpg";

	public const string Excel_FILE_FILTER = "Excel Files .xlsx|*.xlsx";

	public const string ESSI_PDF_FILE_FILTER = "ESSI & PDF Files .mpg|*.mpg";

	public const string DEFAULT_FILE_NAME = "DEFAULT_FILE_NAME";

	public const string DO_YOU_WANT_TO_SAVE_FILE = "DO_YOU_WANT_TO_SAVE_FILE";

	public const string SAVE_FILE = "SAVE_FILE";

	public const string PROBLEM_IN_CREATING_CAM_SHAPE = "PROBLEM_IN_CREATING_CAM_SHAPE";

	public const string FILE_NOT_FOUND = "FILE_NOT_FOUND";

	public const string CALCULATOR_NOT_FOUND = "CALCULATOR_NOT_FOUND";

	public const string DXF_FILE_IMPORT = "DXF_FILE_IMPORT";

	public const string DXF_FILE_EXPORT = "DXF_FILE_EXPORT";

	public const string CCA_FILE_IMPORT = "CCA_FILE_IMPORT";

	public const string CCM_FILE_IMPORT = "CCM_FILE_IMPORT";

	public const string CCA_FILE_EXPORT = "CCA_FILE_EXPORT";

	public const string CCM_FILE_EXPORT = "CCM_FILE_EXPORT";

	public const string PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY = "PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY";

	public const string SHAPE_OUT_OF_SHEET = "SHAPE_OUT_OF_SHEET";

	public const string OUT_OF_SHEET = "OUT_OF_SHEET";

	public const string SELECT_FILE = "SELECT_FILE";

	public const string ENTER_FILE_NAME = "ENTER_FILE_NAME";

	public const string FILE_FORMAT = "FILE_FORMAT";

	public const string ADD_FILE = "ADD_FILE";

	public const string DXF_FILE_EXT = "DXF_FILE_EXT";

	public const string ESSI_FILE_EXT = "ESSI_FILE_EXT";

	public const string CCA_FILE_EXT = "CCA_FILE_EXT";

	public const string CCM_FILE_EXT = "CCM_FILE_EXT";

	public const string CCN_FILE_EXT = "CCN_FILE_EXT";

	public const string SIDES_VALUE_MESSAGE = "SIDES_VALUE_MESSAGE";

	public const string INVALID_PROPERTY_VALUE_MESSAGE = "INVALID_PROPERTY_VALUE_MESSAGE";

	public const string ROTATION_VALUE_MESSAGE = "ROTATION_VALUE_MESSAGE";

	public const string SLANT_MUST_BE_BETWEEN = "SLANT_MUST_BE_BETWEEN_90_TO_90";

	public const string SCALLING_VALUE_MESSAGE = "SCALLING_VALUE_MESSAGE";

	public const string SHAPES_OUT_OF_SHEET = "SHAPES_OUT_OF_SHEET";

	public const string SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH = "SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH";

	public const string CAM_SHAPE_ROTATION_FAILED = "CAM_SHAPE_ROTATION_FAILED";

	public const string CAM_ROTATION = "CAM_ROTATION";

	public const string CAM_FLIP = "CAM_FLIP";

	public const string CUTTING_PATH_WILL_BE_DELETED = "CUTTING_PATH_WILL_BE_DELETED";

	public const string CUTTING_PATH = "CUTTING_PATH";

	public const string OPERATION_FAILED = "OPERATION_FAILED";

	public const string DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION = "DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION";

	public const string DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES = "DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES";

	public const string RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES = "RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES";

	public const string LEADIN_LEADOUT_CAPTION = "LEADIN_LEADOUT_CAPTION";

	public const string INVALID_OFFSET_BY_VALUE = "INVALID_OFFSET_BY_VALUE";

	public const string INVALID_IS_DEFAULT_OFFSET_BY_VALUE = "INVALID_IS_DEFAULT_OFFSET_BY_VALUE";

	public const string MULTIPLE_LINES_SELECTED = "MULTIPLE_LINES_SELECTED";

	public const string NESTING_IN_PROGRESS = "NESTING_IN_PROGRESS";

	public const string NESTING_COMPLETED = "NESTING_COMPLETED";

	public const string NESTING_CANCELED = "NESTING_CANCELED";

	public const string FILES_SAVED = "FILES_SAVED";

	public const string SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO = "SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO";

	public const string SHEET_MARGIN_ERROR = "SHEET_MARGIN_ERROR";

	public const string STANDARD_PART_SETTINGS_SAVED = "STANDARD_PART_SETTINGS_SAVED";

	public const string STANDARD_PART_SETTINGS_SAVING_FAILED = "STANDARD_PART_SETTINGS_SAVING_FAILED";

	public const string STANDARD_PART_SETTINGS = "STANDARD_PART_SETTINGS";

	public const string NO_SHAPE_FOUND = "NO_SHAPE_FOUND";

	public const string NOT_FOUND = "NOT_FOUND";

	public const string VALUE_NOT_FOUND_DATABASE = "VALUE_NOT_FOUND_DATABASE";

	public const string VALUE_NOT_FOUND_DATABASE1 = "VALUE_NOT_FOUND_DATABASE1";

	public const string VALUE_NOT_FOUND_DATABASE2 = "VALUE_NOT_FOUND_DATABASE2";

	public const string VALUE_NOT_FOUND_DATABASE3 = "VALUE_NOT_FOUND_DATABASE3";

	public const string VALUE_NOT_FOUND_DATABASE4 = "VALUE_NOT_FOUND_DATABASE4";

	public const string VALUE_NOT_FOUND_DATABASE5 = "VALUE_NOT_FOUND_DATABASE5";

	public const string DATABASE = "DATABASE";

	public const string SAVED_PLATE = "SAVED_PLATE";

	public const string MATERIALMANAGEMENTCAPTION = "MATERIALMANAGEMENTCAPTION";

	public const string ALPHABETIC_MATERIAL_NAME = "ALPHABETIC_MATERIAL_NAME";

	public const string VAL_MATERIAL_DELETE = "VAL_MATERIAL_DELETE";

	public const string VAL_MATERIAL_TYPE_DELETE = "VAL_MATERIAL_TYPE_DELETE";

	public const string ADD_MATERIAL_TYPE_FAIL = "ADD_MATERIAL_TYPE_FAIL";

	public const string VALMSG_MATERIALTYPE_NAME = "VALMSG_MATERIALTYPE_NAME";

	public const string VALMSG_MATERIAL_THICKNESS = "VALMSG_MATERIAL_THICKNESS";

	public const string UNIQUE_MATERIAL_THICKNESS = "UNIQUE_MATERIAL_THICKNESS";

	public const string DATA_ADD_FAILED = "DATA_ADD_FAILED";

	public const string DATA_UPDATE_FAILED = "DATA_UPDATE_FAILED";

	public const string DATA_DELETE_FAILED = "DATA_DELETE_FAILED";

	public const string VALID_MATERIAL_NAME = "VALID_MATERIAL_NAME";

	public const string VALID_MATERIAL_DENSITY = "VALID_MATERIAL_DENSITY";

	public const string UNIQUE_MATERIAL_NAME = "UNIQUE_MATERIAL_NAME";

	public const string UNIQUE_MATERIALTYPE_NAME = "UNIQUE_MATERIALTYPE_NAME";

	public const string VALID_MATERIALTYPE_NAME = "VALID_MATERIALTYPE_NAME";

	public const string EMPTY_MATERIAL = "EMPTY_MATERIAL";

	public const string EMPTY_MATERIAL_TYPE = "EMPTY_MATERIAL_TYPE";

	public const string INVALID_MATERIAL_TYPE = "INVALID_MATERIAL_TYPE";

	public const string VALIDATECUTTINGTOOL = "VALIDATECUTTINGTOOL";

	public const string INVALID_SHAPE_FOR_OFFSET = "INVALID_SHAPE_FOR_OFFSET";

	public const string Offset_Failure_Warning = "Offset_Failure_Warning";

	public const string INVALID_SHAPE = "INVALID_SHAPE";

	public const string INVALID_OFFSET = "INVALID_OFFSET";

	public const string SELECT_TEXT_SHAPE = "SELECT_TEXT_SHAPE";

	public const string VALID_TEXT_SHAPE = "VALID_TEXT_SHAPE";

	public const string COMING_SOON = "COMING_SOON";

	public const string SIMULATORCANVAS = "SIMULATORCANVAS";

	public const string PDF_FILE_FILTER = "PDF Files .pdf|*.PDF";

	public const string VALMSG_MATERIAL_THICKNESS_OFFSET_CUTTING = "VALMSG_MATERIAL_THICKNESS_OFFSET_CUTTING";

	public const string INVALID_GROUP_SHAPE = "INVALID_GROUP_SHAPE";

	public const string INSUFFICIENT_GROUPING_PARTS = "INSUFFICIENT_GROUPING_PARTS";

	public const string PART_IS_EXCLUDED = "PART_IS_EXCLUDED";

	public const string INVALID_COPYASARRAY_SHAPE = "INVALID_COPYASARRAY_SHAPE";

	public const string INSUFFICIENT_COPYASARRAY_PARTS = "INSUFFICIENT_COPYASARRAY_PARTS";

	public const string INVALID_DIRECTORY_PATH = "INVALID_DIRECTORY_PATH";

	public const string DIRECTORY_PATH_ERROR = "DIRECTORY_PATH_ERROR";

	public const string GENERATE_TOOLPATH_BEFORE_EXPORT_FILE = "GENERATE_TOOLPATH_BEFORE_EXPORT_FILE";

	public const string GENERATE_TOOLPATH_BEFORE_SIMULATION = "GENERATE_TOOLPATH_BEFORE_SIMULATION";

	public const string NO_PARTS_AVAILABLE_ON_SHEET = "NO_PARTS_AVAILABLE_ON_SHEET";

	public const string REMNANT_HAS_NO_TOOLPATH = "REMNANT_HAS_NO_TOOLPATH";

	public const string DO_YOU_WANT_TO_SAVE_IT = "DO_YOU_WANT_TO_SAVE_IT";

	public const string SAVE = "SAVE";

	public const string EXPORT_ERROR = "EXPORT_ERROR";

	public const string WANT_TO_REMOVE_ALL_OBJECTS = "WANT_TO_REMOVE_ALL_OBJECTS";

	public const string CLEAR_ALL = "CLEAR_ALL";

	public const string CONVERTED_TEXT_TO_VECTOR = "CONVERTED_TEXT_TO_VECTOR";

	public const string TEXT_TO_VECTOR = "TEXT_TO_VECTOR";

	public const string INPUT_STRING_WAS_NOT_IN_CORRECT_FORMAT = "Input_String_Was_Not_In_Correct_Format";

	public const string FAILED_TO_GENERATE_PRINT_PREVIEW = "FAILED_TO_GENERATE_PREVIEW";

	public const string CORRECT_CONTOUR_SUCCESS = "CORRECT_CONTOUR_SUCCESS";

	public const string REDUCE_NODES = "REDUCE_NODES";

	public const string NODES_REDUCED_FROM_TO = "NODES_REDUCED_FROM_TO";

	public const string CONVERT_TO_ARCS = "CONVERT_TO_ARCS";

	public const string NUMBER_OF_ARCS = "NUMBER_OF_ARCS";

	public const string NUMBER_OF_LINES = "NUMBER_OF_LINES";

	public const string COUNTING_NODES_AND_CONTOURS = "COUNTING_NODES_AND_CONTOURS";

	public const string CONVERSION_IN_PROGRESS = "CONVERSION_IN_PROGRESS";

	public const string THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION = "THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION";

	public const string CORRECT_CONTOUR_FAIL = "CORRECT_CONTOUR_FAIL";

	public const string SHEET_NAME_TO_SAVE = "SHEET_NAME_TO_SAVE";

	public const string INVALID_PART_CONNECTION = "INVALID_PART_CONNECTION";

	public const string INVALID_PART_CONNECTION_MESSAGE = "INVALID_PART_CONNECTION_MESSAGE";

	public const string PLEASE_WAIT = "PLEASE_WAIT";

	public const string NESTING_PROGRESS_PLEASE_WAIT = "NESTING_PROGRESS_PLEASE_WAIT";

	public const string PART_CONNECTION_IN_PROGRESS = "PART_CONNECTION_IN_PROGRESS";

	public const string REDUCING_POINTS_OF_OBJECT = "ReducingPointsOfObject";

	public const string REMOVING_OVERLAPPING_OBJECTS = "RemovingOverlappingObjects";

	public const string CONTOUR_AND_NODE_COUNT = "ContourAndNodeCount";

	public const string OPERATION_CANCELLED = "OperationCancelled";

	public const string PLEASE_TRY_AGAIN_BY_INCREASING_VALUE_OF_TOLERANCE = "PLEASE_TRY_AGAIN_BY_INCREASING_VALUE_OF_TOLERANCE";

	public const string ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE = "ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE";

	public const string PLEASE_INCREASE_TOLERANCE_VALUE = "PLEASE_INCREASE_TOLERANCE_VALUE";

	public const string ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS = "ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS";

	public const string DetectingOverlappingIntersectionConnection = "DetectingOverlappingIntersectionConnection";

	public const string FinalizingErrorDetectionProcess = "FinalizingErrorDetectionProcess";

	public const string ResolvingIntersections = "ResolvingIntersections";

	public const string ResolvingOverlapping = "ResolvingOverlapping";

	public const string ResolvingConnection = "ResolvingConnection";


	public const string INVALID_URL = "INVALID_URL";



	public const string STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT = "STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT";

	public const string ALTERNATE_LEAD_SETTINGS_NOT_FOUND = "ALTERNATE_LEAD_SETTINGS_NOT_FOUND";

	public const string ALTERNATE_LEAD_SETTINGS = "ALTERNATE_LEAD_SETTINGS";

	public const string LEAD_SETTINGS_SAVING_FAILED = "LEAD_SETTINGS_SAVING_FAILED";

	public const string LEAD_SETTINGS = "LEAD_SETTINGS";

	public const string LEAD_SETTINGS_SAVED = "LEAD_SETTINGS_SAVED";

	public const string DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE = "DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE";

	public const string UPDATE_SHEET_STOCK = "UPDATE_SHEET_STOCK";

	public const string SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT = "SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT";

	public const string SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT = "SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT";

	public const string ERROR_REPORT = "ERROR_REPORT";

	public const string ERROR_REPORT_GENERATED = "ERROR_REPORT_GENERATED";

	public const string ERROR_REPORT_GENERATION_FAILED = "ERROR_REPORT_GENERATION_FAILED";

	public const string ORIGIN_POINT = "ORIGIN_POINT";

	public const string INVALID_ORIGIN_POINT = "INVALID_ORIGIN_POINT";

	public const string Creating_PAIRS = "Creating_PAIRS";

	public const string INVALID_MARKING_ONLEAD = "INVALID_MARKING_ONLEAD";

	public const string INVALID_MARKING_ONLEAD_INFO = "INVALID_MARKING_ONLEAD_INFO";

	public const string NOMATCH_SHAPES_FOUND_FOR_MARKING = "NOMATCH_SHAPES_FOUND_FOR_MARKING";

	public const string TRYLEADDELETE_INFO = "TRYLEADDELETE_INFO";

	public const string LAST_CUT_EDGE = "LAST_CUT_EDGE";

	public const string LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION = "LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION";

	public const string LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE = "LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE";

	public const string LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE = "LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE";

	public const string BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE = "BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE";

	public const string BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL = "BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL";

	public const string ONLY_EDGE_BEVEL = "ONLY_EDGE_BEVEL";

	public const string LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE = "LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE";

	public const string PLEASE_WAIT_PERFORMING_NESTING = "PLEASE_WAIT_PERFORMING_NESTING";

	public const string CANCELLING_NESTING = "CANCELLING_NESTING";

	public const string SOME_CONTOURS_HAVE_NOT_BEEN_CUT = "SOME_CONTOURS_HAVE_NOT_BEEN_CUT";

	public const string Warning = "Warning";

	public const int TrackingID = 101;

	public const double DefaultLayerWidth = 0.0;

	public const double LeadInLeadOutDistance = 5.0;

	public const int SINGLE_SHEET = 1;

	public const double DEFAULT_ROTATION_ANGLE = 90.0;

	public const double DEFAULT_POINT_RADIUS = 0.3;

	public const double DEFAULT_MICRO_JOINT_LENGTH = 5.0;



	public const double DTOR = Math.PI / 180.0;

	public const double RTOD = 180.0 / Math.PI;

	public const double RapidTraverseSpeed = 15000.0;

	public const double TorchUpDownTime = 1.2;

	public const double MarkingSpeed = 6350.0;

	public const string IdleMode = " ";

	public const string TrimSpecifyCuttingEdges = "TrimSpecifyCuttingEdges";

	public const string TrimSpecifySegmentToTrim = "TrimSpecifySegmentToTrim";

	public const string ExtendSpecifyCuttingEdges = "ExtendSpecifyCuttingEdges";

	public const string ExtendSpecifySegmentToExtend = "ExtendSpecifySegmentToExtend";

	public const string TrimExtendSelectObjects = "TrimExtendSelectObjects";

	public const string TrimExtendSelectTrimToLine = "TrimExtendSelectTrimToLine";

	public const string OffsetSelectObjects = "OffsetSelectObjects";

	public const string OffsetSelectOffsetValue = "OffsetSelectOffsetValue";

	public const string OffsetSelectOffsetSide = "OffsetSelectOffsetSide";

	public const string MeetLinesSelectFirstLine = "MeetLinesSelectFirstLine";

	public const string MeetLinesSelectSecondLine = "MeetLinesSelectSecondLine";

	public const string LineToArcSelectObjects = "LineToArcSelectObjects";

	public const string ZoomStarted = "ZoomStarted";

	public const string OffsetShapeSelectObjects = "OffsetShapeSelectObjects";

	public const string OffsetShapeSelectOffsetValue = "OffsetShapeSelectOffsetValue";

	public const string OffsetShapeSelectOffsetSide = "OffsetShapeSelectOffsetSide";

	public const string CorrectContoursSelectObjects = "CorrectContoursSelectObjects";

	public const string DeleteLeadInAndAutoGenerate = "DeleteLeadInAndAutoGenerate";

	public const string RotateWithMouse = "RotateWithMouse";

	public const string ManualCuttingOrder = "ManualCuttingOrder";

	public const string ManuallyAutotoolpathForPart = "ManuallyAutotoolpathForPart";

	public const string DarwRemnant = "DarwRemnant";

	public const string MoveLeadInLeadOut = "MoveLeadInLeadOut";

	public const string ERROR_IN_SHAPE = "ERROR_IN_SHAPE";

	public const string LoadPrevioiusNestingShapes = "LoadPrevioiusNestingShapes";

	public const string LoadPrevioiusNestedJob = "LoadPrevioiusNestedJob";

	public const string Loading = "Loading";

	public const string DimensionPoint1 = "DimensionPoint1";

	public const string DimensionPoint2 = "DimensionPoint2";

	public const string MEASURE_DIMENSION = "MEASURE_DIMENSION";

	public const string SELECT_FIRST_POINT = "SELECT_FIRST_POINT";

	public const string FIRST_POINT = "FIRST_POINT";

	public const string SELECT_SECOND_POINT = "SELECT_SECOND_POINT";

	public const string SECOND_POINT = "SECOND_POINT";

	public const string SELECT_OBJECT = "SELECT_OBJECT";

	public const string SELECT_FIRST_OBJECT = "SELECT_FIRST_OBJECT";

	public const string SELECT_SECOND_OBJECT = "SELECT_SECOND_OBJECT";

	public const string LINES_ARE_PARALLEL = "LINES_ARE_PARALLEL";

	public const string ANGULAR_DIMENSION = "ANGULAR_DIMENSION";

	public const string SPECIFY_CURVED_OBJECT = "SPECIFY_CURVED_OBJECT";

	public const string DIAMETER_DIMENSION = "DIAMETER_DIMENSION";

	public const string DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER = "DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER";

	public const string DELETE_FOLDER = "DELETE_FOLDER";

	public const string ROTATION_ANGLE = "ROTATION_ANGLE";

	public const string REFERENCE_POINT = "REFERENCE_POINT";

	public const string SelectFirstLine = "SelectFirstLine";

	public const string SelectSecondLine = "SelectSecondLine";

	public const string OperationCompleteSuccuess = "OperationCompleteSuccuess";

	public const string ChamferLines = "ChamferLines";

	public const string StepLines = "StepLines";

	public const string RoundLines = "RoundLines";

	public const string Explode = "Explode";

	public const string LINE = "LINE";

	public const string RECTANGLE = "RECTANGLE";

	public const string CIRCLE = "CIRCLE";

	public const string POLY_LINE = "POLY_LINE";

	public const string ELLIPSE = "ELLIPSE";

	public const string ARC = "ARC";

	public const string POLYGON = "POLYGON";

	public const string START_POINT = "START_POINT";

	public const string END_POINT = "END_POINT";

	public const string LENGTH = "LENGTH";

	public const string ANGLE = "ANGLE";

	public const string CENTER_POINT = "CENTER_POINT";

	public const string HEIGHT = "HEIGHT";

	public const string SIDES = "SIDES";

	public const string POINT = "POINT";

	public const string WIDTH = "WIDTH";

	public const string NAME = "NAME";

	public const string TRANSPARENCY = "TRANSPARENCY";

	public const string IMAGE = "IMAGE";

	public const string RADIUS = "RADIUS";

	public const string TEXT = "TEXT";

	public const string MOUSE_COORDI = "MOUSE_COORDI";

	public const string COORDI = "COORDI";

	public const string SelectLocationToImportDXF = "Select_Location_To_Import_DXF";

	public const string SelectReferancePointToRotate = "Select_Referance_Point_To_Rotate";

	public const string ShapeDeleted = "Shape_Deleted";

	public const string AutotoolpathGenerated = "Autotoolpath_Generated";

	public const string ToolpathCleared = "Toolpath_Cleared";

	public const string ObjectRotated = "Object_Rotated";

	public const string SelectCenterPoint = "Select_Center_Point";

	public const string SelectStartPoint = "Select_Start_Point";

	public const string Property_StartPoint = "StartPoint";

	public const string Property_Start_Point_of_Line = "Start_Point_of_Line";

	public const string Property_Angle = "Angle";

	public const string Property_Length = "Length";

	public const string Property_Size = "Size";

	public const string Property_Width = "Width";

	public const string Property_Height = "Height";

	public const string SetOptionsForPdfExport = "SetOptionsForPdfExport";

	public const string SelectFirstShape = "SELECT_FIRST_SHAPE";

	public const string SelectSecondShape = "SELECT_SECOND_SHAPE";

	public const string CommoncutPartsLeadCanOnlyBeGeneratedOnCommonObjects = "FOR_COMMONCUT_PARTS_LEAD_CAN_ONLY_BE_GENERATED_ON_COMMON_OBJECTS_OF_PART";

	public const string LeadGenerationFailed = "LEAD_GENERATION_FAILED";

	public const string ENTER_THE_SIZE_OF_THE_ELLIPSE = "ENTER_THE_SIZE_OF_THE_ELLIPSE";

	public const string LEAD_IS_NOT_GENERATED_ON_OUTER_BEFORE_INNER = "LEAD_IS_NOT_GENERATED_ON_OUTER_BEFORE_INNER";

	public const string INVALID_LEAD_GENERATION = "INVALID_LEAD_GENERATION";

	public const string MICRO_JOINT_NOT_VALID_AT_THIS_POINT = "MICRO_JOINT_NOT_VALID_AT_THIS_POINT";

	public const string FILE_ALREADY_ADDED = "File_Already_Added";

	public const string SELECT_ANY_EDGE_OF_PART_TO_START_COMMONCUT = "SELECT_ANY_EDGE_OF_PART_TO_START_COMMONCUT";

	public const string SELECT_EDGE_TO_START = "SELECT_EDGE_TO_START";

	public const string COMMONCUT_STARTED = "COMMONCUT_STARTED";

	public const string SELECT_REFERENCE_POINT = "SELECT_REFERENCE_POINT";

	public const string CONTROL_POINTS = "ControlPoints";

	public const string LAST = "Last";

	public const string FIRST = "First";

	public const string SPLINE = "Spline";

	public const string DELETE_LEAD_TO_PERFORM_THIS_OPERATION = "DELETE_LEAD_TO_PERFORM_THIS_OPERATION";

	public const string INVALID_OPERATION = "INVALID_OPERATION";

	public const string DELETE_SHEET = "DELETE_SHEET";

	public const string DELETE_SHEET_ARE_YOU_SURE = "DELETE_SHEET_ARE_YOU_SURE";

	public const string DELETE_SHEETS = "DELETE_SHEETS";

	public const string DELETE_SHEETS_ARE_YOU_SURE = "DELETE_SHEETS_ARE_YOU_SURE";

	public const string CUT_EDGE = "CUT_EDGE";

	public const string NOT_CUT_EDGE = "NOT_CUT_EDGE";

	public const string THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY = "THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY";

	public const string NO_SHAPE_FOUND_FLYCUT = "NO_SHAPE_FOUND_FLYCUT";

	public const string SHAPE_HAS_NO_LEAD = "SHAPE_HAS_NO_LEAD";

	public const string GENERATE_TOOLPATH = "GENERATE_TOOLPATH";

	public const string PROPERTY_NOT_SUPPORTED = "PROPERTY_NOT_SUPPORTED";

	public const double DefaultOffsetValue = 5.0;

	public const bool DefaultIsDefaultOffsetValue = false;

	public const bool DefaultKeepOriginalShape = true;

	public const bool DefaultDoPartialOffset = false;

	public const bool DefaultIsOffsetInside = false;

	public const double DefaultTolerance = 1.0;

	public const double DefaultCorrectContoursTolerance = 0.01;

	public const double ToleranceForCheckCloseShape = 0.5;

	public const double ToleranceForOffsetShape = 0.5;

	public const double ToleranceForCorrectContours = 0.5;

	public const string ShapeOutOfCanvas = "Shape can not be fitted into sheet! Please use a larger sheet!\nFor more more information about the sheet size required,\nCheck largest shape size out of list of shapes selected for nesting!";

	public const string ShapeOutOfCanvasTitle = "Out of Sheet";

	public const int DefaultShapesDisplayCount = 1;



	public const string DETECT_ERROR = "DETECT_ERROR";

	public const string FIX_ERROR = "FIX_ERROR";

	public const string DETECTING_OVERLAPPING = "DETECTING_OVERLAPPING";

	public const string DETECTING_INTERSECTION = "DETECTING_INTERSECTION";

	public const string DETECTING_NOT_CONNECTED_POINTS = "DETECTING_NOT_CONNECTED_POINTS";

	public const string RESOLVEING_OVERLAPPING = "RESOLVEING_OVERLAPPING";

	public const string RESOLVEING_NOTCONNECTED_POINTS = "RESOLVEING_NOTCONNECTED_POINTS";

	public const string RESOLVING_INTERSECTION = "RESOLVING_INTERSECTION";

	public const string ERROR_HAS_BEEN_DETECTED_IN_SHAPE = "ERROR_HAS_BEEN_DETECTED_IN_SHAPE";

	public const string COMMONCUT_FAIL = "COMMONCUT_FAIL";

	public const string COMMONCUT_FAIL_ON_SELECTED_EDGES = "COMMONCUT_FAIL_ON_SELECTED_EDGES";

	public const string COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS = "COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS";

	public const string COMMONCUT_EXPLODE = "COMMONCUT_EXPLODE";

	public const string COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE = "COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE";

	public const string COMMONCUT_FAIL_LEAD_ALREADY_EXISTS = "COMMONCUT_FAIL_LEAD_ALREADY_EXISTS";

	public const string COMMONCUT_FAIL_HAS_MICROJOINT = "COMMONCUT_FAIL_HAS_MICROJOINT";

	public const string COMMONCUT_FAIL_HAS_PATTERN = "COMMONCUT_FAIL_HAS_PATTERN";

	public const string COMMONCUT_FAIL_HAS_BEVEL = "COMMONCUT_FAIL_HAS_BEVEL";

	public const string OPERATION_FAIL_HAS_PATTERN = "OPERATION_FAIL_HAS_PATTERN";

	public const string MICROJOINT_CAN_NOT_PERFORM_ON_COMMON_CUT = "MICROJOINT_CAN_NOT_PERFORM_ON_COMMON_CUT";

	public const string MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL = "MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL";

	public const string BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS = "BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS";

	public const string PART_SPACING = "PART_SPACING";

	public const string RENESTING_REQUIRED = "RENESTING_REQUIRED";

	public const string FOLDER_NAME = "FOLDER_NAME";

	public const string ACCESS_DENIED = "ACCESS_DENIED";

	public const string FOLDER_ACCESS_DENIED = "FOLDER_ACCESS_DENIED";

	public const string INVALID = "INVALID";

	public const string FOLDER_CONTAINS_INVALID_CHARACTERS = "FOLDER_CONTAINS_INVALID_CHARACTERS";

	public const string Protobuf_Prefix = "PB";

	public static bool AllowParallelOffset = true;

	private static Dictionary<string, string> dictionary_0 = new Dictionary<string, string>();

	private static string string_0 = string.Empty;

	public static bool HasRegistryReadPermission = true;

	public static Version DXFExportFirstpointVersion = new Version("6.0.51.1675");

	public static double TWOPI = Math.PI * 2.0;

	public static string DefaultBackgroundColorStr = Color.FromRgb(239, 239, 239).ToString();

	public static string DefaultObjSelectColorStr = Color.FromRgb(0, 128, byte.MaxValue).ToString();

	public static string DefaultDrawingColorStr = Color.FromRgb(0, 0, 0).ToString();

	public static string DefaultMarkingColorStr = Color.FromRgb(0, 128, 64).ToString();

	public static string DefaultOpenShapeColorStr = Color.FromRgb(byte.MaxValue, 128, 0).ToString();

	public static string DefaultToolPathColorStr = Color.FromRgb(244, 176, 74).ToString();

	public static string DefaultRemnantColorStr = Color.FromRgb(128, 0, byte.MaxValue).ToString();

	public static string DefaultInvalidRemnantColorStr = Color.FromRgb(byte.MaxValue, byte.MaxValue, 128).ToString();

	public static string DefaultSnapPointColorStr = Colors.Blue.ToString();

	public static string DefaultTrackLineColorStr = Colors.Blue.ToString();

	public static string DefaultAcquiredSnapPointColorStr = Colors.Green.ToString();

	public static string DefaultDimensionColorStr = Color.FromRgb(0, 0, byte.MaxValue).ToString();

	public static string DefaultGuideLineColorStr = Color.FromRgb(byte.MaxValue, 128, 64).ToString();

	public static string DefaultPiercingHoleColorStr = Color.FromRgb(byte.MaxValue, 0, 0).ToString();

	public static string DefaultBevelPiercingHoleColorStr = Colors.Orange.ToString();

	public static string DefaultZeroPiercingHoleColorStr = Color.FromRgb(0, 0, 0).ToString();

	public static string DefaultCrossHairLinesColorStr = Color.FromRgb(128, 0, 128).ToString();

	public static string DefaultTopBevelColorStr = Color.FromRgb(byte.MaxValue, byte.MaxValue, 0).ToString();

	public static string DefaultBottomBevelColorStr = Color.FromRgb(0, 0, byte.MaxValue).ToString();

	public static string DefaultCutEdgeColorStr = Color.FromRgb(0, byte.MaxValue, 0).ToString();

	public static string DefaultNotCutEdgeColorStr = Color.FromRgb(byte.MaxValue, 0, 0).ToString();

	public static string DefaultLeadInColorStr = Color.FromRgb(0, 0, 0).ToString();

	public static string DefaultLeadOutColorStr = Color.FromRgb(0, 0, 0).ToString();

	public static string DefaultPdfNumbersFillColorStr = Colors.Black.ToString();

	public static Color DefaultShadowShapeColor = Colors.DarkOliveGreen;

	public static Color DefaultCommonCutColor = Colors.OrangeRed;

	public static Color DefaultNodePointBorderColor = Colors.Blue;

	public static Color DefaultDimensionColor = Colors.DarkMagenta;

	public static string MyGallery_Path = "";

	public static double[] DTORXArray = new double[360]
	{
		1.0, 0.999847695156391, 0.999390827019096, 0.998629534754574, 0.997564050259824, 0.996194698091746, 0.994521895368273, 0.992546151641322, 0.99026806874157, 0.987688340595138,
		0.984807753012208, 0.981627183447664, 0.978147600733806, 0.974370064785235, 0.970295726275996, 0.965925826289068, 0.961261695938319, 0.956304755963035, 0.951056516295154, 0.945518575599317,
		0.939692620785908, 0.933580426497202, 0.927183854566787, 0.92050485345244, 0.913545457642601, 0.90630778703665, 0.898794046299167, 0.891006524188368, 0.882947592858927, 0.874619707139396,
		0.866025403784439, 0.857167300702112, 0.848048096156426, 0.838670567945424, 0.829037572555042, 0.819152044288992, 0.809016994374947, 0.798635510047293, 0.788010753606722, 0.777145961456971,
		0.766044443118978, 0.754709580222772, 0.743144825477394, 0.73135370161917, 0.719339800338651, 0.707106781186548, 0.694658370458997, 0.681998360062498, 0.669130606358858, 0.656059028990507,
		0.642787609686539, 0.629320391049838, 0.615661475325658, 0.601815023152048, 0.587785252292473, 0.573576436351046, 0.559192903470747, 0.544639035015027, 0.529919264233205, 0.515038074910054,
		0.5, 0.484809620246337, 0.469471562785891, 0.453990499739547, 0.438371146789077, 0.422618261740699, 0.4067366430758, 0.390731128489274, 0.374606593415912, 0.3583679495453,
		0.342020143325669, 0.325568154457157, 0.309016994374947, 0.292371704722737, 0.275637355816999, 0.258819045102521, 0.241921895599668, 0.224951054343865, 0.207911690817759, 0.190808995376545,
		0.17364817766693, 0.156434465040231, 0.139173100960065, 0.121869343405147, 0.104528463267653, 0.0871557427476581, 0.0697564737441252, 0.052335956242944, 0.0348994967025011, 0.0174524064372836,
		6.12303176911189E-17, -0.0174524064372835, -0.034899496702501, -0.0523359562429438, -0.0697564737441253, -0.0871557427476582, -0.104528463267654, -0.121869343405147, -0.139173100960065, -0.156434465040231,
		-0.17364817766693, -0.190808995376545, -0.207911690817759, -0.224951054343865, -0.241921895599668, -0.258819045102521, -0.275637355816999, -0.292371704722737, -0.309016994374947, -0.325568154457157,
		-0.342020143325669, -0.3583679495453, -0.374606593415912, -0.390731128489274, -0.4067366430758, -0.422618261740699, -0.438371146789078, -0.453990499739547, -0.469471562785891, -0.484809620246337,
		-0.5, -0.515038074910054, -0.529919264233205, -0.544639035015027, -0.559192903470747, -0.573576436351046, -0.587785252292473, -0.601815023152048, -0.615661475325658, -0.629320391049837,
		-0.642787609686539, -0.656059028990507, -0.669130606358858, -0.681998360062498, -0.694658370458997, -0.707106781186547, -0.719339800338651, -0.73135370161917, -0.743144825477394, -0.754709580222772,
		-0.766044443118978, -0.777145961456971, -0.788010753606722, -0.798635510047293, -0.809016994374947, -0.819152044288992, -0.829037572555042, -0.838670567945424, -0.848048096156426, -0.857167300702112,
		-0.866025403784439, -0.874619707139396, -0.882947592858927, -0.891006524188368, -0.898794046299167, -0.90630778703665, -0.913545457642601, -0.92050485345244, -0.927183854566787, -0.933580426497202,
		-0.939692620785908, -0.945518575599317, -0.951056516295154, -0.956304755963036, -0.961261695938319, -0.965925826289068, -0.970295726275996, -0.974370064785235, -0.978147600733806, -0.981627183447664,
		-0.984807753012208, -0.987688340595138, -0.99026806874157, -0.992546151641322, -0.994521895368273, -0.996194698091746, -0.997564050259824, -0.998629534754574, -0.999390827019096, -0.999847695156391,
		-1.0, -0.999847695156391, -0.999390827019096, -0.998629534754574, -0.997564050259824, -0.996194698091746, -0.994521895368273, -0.992546151641322, -0.99026806874157, -0.987688340595138,
		-0.984807753012208, -0.981627183447664, -0.978147600733806, -0.974370064785235, -0.970295726275996, -0.965925826289068, -0.961261695938319, -0.956304755963035, -0.951056516295154, -0.945518575599317,
		-0.939692620785908, -0.933580426497202, -0.927183854566787, -0.92050485345244, -0.913545457642601, -0.90630778703665, -0.898794046299167, -0.891006524188368, -0.882947592858927, -0.874619707139396,
		-0.866025403784439, -0.857167300702112, -0.848048096156426, -0.838670567945424, -0.829037572555042, -0.819152044288992, -0.809016994374948, -0.798635510047293, -0.788010753606722, -0.777145961456971,
		-0.766044443118978, -0.754709580222772, -0.743144825477394, -0.731353701619171, -0.719339800338651, -0.707106781186548, -0.694658370458997, -0.681998360062499, -0.669130606358858, -0.656059028990507,
		-0.642787609686539, -0.629320391049838, -0.615661475325658, -0.601815023152048, -0.587785252292473, -0.573576436351046, -0.559192903470747, -0.544639035015027, -0.529919264233205, -0.515038074910054,
		-0.5, -0.484809620246337, -0.469471562785891, -0.453990499739547, -0.438371146789078, -0.422618261740699, -0.4067366430758, -0.390731128489274, -0.374606593415912, -0.358367949545301,
		-0.342020143325669, -0.325568154457157, -0.309016994374948, -0.292371704722737, -0.275637355816999, -0.258819045102521, -0.241921895599668, -0.224951054343865, -0.20791169081776, -0.190808995376545,
		-0.17364817766693, -0.156434465040231, -0.139173100960066, -0.121869343405147, -0.104528463267653, -0.0871557427476582, -0.0697564737441256, -0.0523359562429443, -0.0348994967025008, -0.0174524064372835,
		-1.83690953073357E-16, 0.0174524064372831, 0.0348994967025013, 0.0523359562429439, 0.0697564737441252, 0.0871557427476579, 0.104528463267653, 0.121869343405148, 0.139173100960065, 0.156434465040231,
		0.17364817766693, 0.190808995376545, 0.207911690817759, 0.224951054343865, 0.241921895599667, 0.25881904510252, 0.275637355816999, 0.292371704722737, 0.309016994374947, 0.325568154457156,
		0.342020143325669, 0.3583679495453, 0.374606593415912, 0.390731128489273, 0.4067366430758, 0.4226182617407, 0.438371146789077, 0.453990499739547, 0.46947156278589, 0.484809620246337,
		0.5, 0.515038074910054, 0.529919264233205, 0.544639035015027, 0.559192903470747, 0.573576436351046, 0.587785252292473, 0.601815023152048, 0.615661475325659, 0.629320391049838,
		0.642787609686539, 0.656059028990507, 0.669130606358858, 0.681998360062499, 0.694658370458997, 0.707106781186547, 0.719339800338651, 0.731353701619171, 0.743144825477394, 0.754709580222772,
		0.766044443118978, 0.777145961456971, 0.788010753606722, 0.798635510047293, 0.809016994374947, 0.819152044288992, 0.829037572555042, 0.838670567945424, 0.848048096156426, 0.857167300702112,
		0.866025403784438, 0.874619707139396, 0.882947592858927, 0.891006524188368, 0.898794046299167, 0.90630778703665, 0.913545457642601, 0.92050485345244, 0.927183854566787, 0.933580426497202,
		0.939692620785908, 0.945518575599317, 0.951056516295154, 0.956304755963035, 0.961261695938319, 0.965925826289068, 0.970295726275996, 0.974370064785235, 0.978147600733806, 0.981627183447664,
		0.984807753012208, 0.987688340595138, 0.99026806874157, 0.992546151641322, 0.994521895368273, 0.996194698091746, 0.997564050259824, 0.998629534754574, 0.999390827019096, 0.999847695156391
	};

	public static double[] DTORYArray = new double[360]
	{
		0.0, 0.0174524064372835, 0.034899496702501, 0.0523359562429438, 0.0697564737441253, 0.0871557427476582, 0.104528463267653, 0.121869343405147, 0.139173100960065, 0.156434465040231,
		0.17364817766693, 0.190808995376545, 0.207911690817759, 0.224951054343865, 0.241921895599668, 0.258819045102521, 0.275637355816999, 0.292371704722737, 0.309016994374947, 0.325568154457157,
		0.342020143325669, 0.3583679495453, 0.374606593415912, 0.390731128489274, 0.4067366430758, 0.422618261740699, 0.438371146789077, 0.453990499739547, 0.469471562785891, 0.484809620246337,
		0.5, 0.515038074910054, 0.529919264233205, 0.544639035015027, 0.559192903470747, 0.573576436351046, 0.587785252292473, 0.601815023152048, 0.615661475325658, 0.629320391049837,
		0.642787609686539, 0.656059028990507, 0.669130606358858, 0.681998360062498, 0.694658370458997, 0.707106781186547, 0.719339800338651, 0.73135370161917, 0.743144825477394, 0.754709580222772,
		0.766044443118978, 0.777145961456971, 0.788010753606722, 0.798635510047293, 0.809016994374947, 0.819152044288992, 0.829037572555042, 0.838670567945424, 0.848048096156426, 0.857167300702112,
		0.866025403784439, 0.874619707139396, 0.882947592858927, 0.891006524188368, 0.898794046299167, 0.90630778703665, 0.913545457642601, 0.92050485345244, 0.927183854566787, 0.933580426497202,
		0.939692620785908, 0.945518575599317, 0.951056516295154, 0.956304755963035, 0.961261695938319, 0.965925826289068, 0.970295726275996, 0.974370064785235, 0.978147600733806, 0.981627183447664,
		0.984807753012208, 0.987688340595138, 0.99026806874157, 0.992546151641322, 0.994521895368273, 0.996194698091746, 0.997564050259824, 0.998629534754574, 0.999390827019096, 0.999847695156391,
		1.0, 0.999847695156391, 0.999390827019096, 0.998629534754574, 0.997564050259824, 0.996194698091746, 0.994521895368273, 0.992546151641322, 0.99026806874157, 0.987688340595138,
		0.984807753012208, 0.981627183447664, 0.978147600733806, 0.974370064785235, 0.970295726275996, 0.965925826289068, 0.961261695938319, 0.956304755963036, 0.951056516295154, 0.945518575599317,
		0.939692620785908, 0.933580426497202, 0.927183854566787, 0.92050485345244, 0.913545457642601, 0.90630778703665, 0.898794046299167, 0.891006524188368, 0.882947592858927, 0.874619707139396,
		0.866025403784439, 0.857167300702112, 0.848048096156426, 0.838670567945424, 0.829037572555042, 0.819152044288992, 0.809016994374947, 0.798635510047293, 0.788010753606722, 0.777145961456971,
		0.766044443118978, 0.754709580222772, 0.743144825477394, 0.731353701619171, 0.719339800338651, 0.707106781186548, 0.694658370458997, 0.681998360062499, 0.669130606358858, 0.656059028990507,
		0.642787609686539, 0.629320391049837, 0.615661475325658, 0.601815023152048, 0.587785252292473, 0.573576436351046, 0.559192903470747, 0.544639035015027, 0.529919264233205, 0.515038074910054,
		0.5, 0.484809620246337, 0.469471562785891, 0.453990499739547, 0.438371146789077, 0.4226182617407, 0.4067366430758, 0.390731128489274, 0.374606593415912, 0.3583679495453,
		0.342020143325669, 0.325568154457157, 0.309016994374948, 0.292371704722737, 0.275637355816999, 0.258819045102521, 0.241921895599668, 0.224951054343865, 0.207911690817759, 0.190808995376545,
		0.17364817766693, 0.156434465040231, 0.139173100960065, 0.121869343405148, 0.104528463267654, 0.0871557427476582, 0.0697564737441255, 0.0523359562429438, 0.0348994967025011, 0.0174524064372834,
		1.22460635382238E-16, -0.0174524064372836, -0.0348994967025009, -0.0523359562429436, -0.0697564737441253, -0.0871557427476579, -0.104528463267653, -0.121869343405147, -0.139173100960066, -0.156434465040231,
		-0.17364817766693, -0.190808995376545, -0.20791169081776, -0.224951054343865, -0.241921895599668, -0.258819045102521, -0.275637355816999, -0.292371704722737, -0.309016994374947, -0.325568154457157,
		-0.342020143325669, -0.3583679495453, -0.374606593415912, -0.390731128489274, -0.4067366430758, -0.422618261740699, -0.438371146789077, -0.453990499739547, -0.469471562785891, -0.484809620246337,
		-0.5, -0.515038074910054, -0.529919264233205, -0.544639035015027, -0.559192903470747, -0.573576436351046, -0.587785252292473, -0.601815023152048, -0.615661475325658, -0.629320391049838,
		-0.642787609686539, -0.656059028990507, -0.669130606358858, -0.681998360062498, -0.694658370458997, -0.707106781186547, -0.719339800338651, -0.73135370161917, -0.743144825477394, -0.754709580222772,
		-0.766044443118978, -0.777145961456971, -0.788010753606722, -0.798635510047293, -0.809016994374947, -0.819152044288992, -0.829037572555042, -0.838670567945424, -0.848048096156426, -0.857167300702112,
		-0.866025403784438, -0.874619707139396, -0.882947592858927, -0.891006524188368, -0.898794046299167, -0.90630778703665, -0.913545457642601, -0.92050485345244, -0.927183854566787, -0.933580426497202,
		-0.939692620785908, -0.945518575599317, -0.951056516295154, -0.956304755963035, -0.961261695938319, -0.965925826289068, -0.970295726275996, -0.974370064785235, -0.978147600733806, -0.981627183447664,
		-0.984807753012208, -0.987688340595138, -0.99026806874157, -0.992546151641322, -0.994521895368273, -0.996194698091746, -0.997564050259824, -0.998629534754574, -0.999390827019096, -0.999847695156391,
		-1.0, -0.999847695156391, -0.999390827019096, -0.998629534754574, -0.997564050259824, -0.996194698091746, -0.994521895368273, -0.992546151641322, -0.99026806874157, -0.987688340595138,
		-0.984807753012208, -0.981627183447664, -0.978147600733806, -0.974370064785235, -0.970295726275997, -0.965925826289068, -0.961261695938319, -0.956304755963035, -0.951056516295154, -0.945518575599317,
		-0.939692620785908, -0.933580426497202, -0.927183854566787, -0.92050485345244, -0.913545457642601, -0.90630778703665, -0.898794046299167, -0.891006524188368, -0.882947592858927, -0.874619707139396,
		-0.866025403784439, -0.857167300702112, -0.848048096156426, -0.838670567945424, -0.829037572555042, -0.819152044288992, -0.809016994374948, -0.798635510047293, -0.788010753606722, -0.777145961456971,
		-0.766044443118978, -0.754709580222772, -0.743144825477395, -0.73135370161917, -0.719339800338651, -0.707106781186548, -0.694658370458998, -0.681998360062498, -0.669130606358858, -0.656059028990507,
		-0.64278760968654, -0.629320391049838, -0.615661475325658, -0.601815023152048, -0.587785252292473, -0.573576436351046, -0.559192903470747, -0.544639035015027, -0.529919264233205, -0.515038074910054,
		-0.5, -0.484809620246337, -0.469471562785891, -0.453990499739547, -0.438371146789078, -0.422618261740699, -0.4067366430758, -0.390731128489274, -0.374606593415912, -0.358367949545301,
		-0.342020143325669, -0.325568154457157, -0.309016994374948, -0.292371704722737, -0.275637355816999, -0.258819045102521, -0.241921895599668, -0.224951054343865, -0.20791169081776, -0.190808995376545,
		-0.17364817766693, -0.156434465040231, -0.139173100960066, -0.121869343405147, -0.104528463267653, -0.0871557427476583, -0.0697564737441256, -0.0523359562429444, -0.0348994967025008, -0.0174524064372836
	};


	public static string InstalledDotNetVersions
	{
		get
		{
			if (HasRegistryReadPermission && string.IsNullOrEmpty(string_0))
			{
				string_0 = string.Join(Environment.NewLine, DotnetVersionHelper.GetVersion().ToArray());
			}
			return string_0;
		}
	}

	public static double RotationAngle => Configuration.GetConfiguration().RotationAngle;

	public static DialogResult ShowMessageRemoveInFuture(string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0) =>
		ShowMessage(string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);

	public static DialogResult ShowMessage(IWin32Window iwin32Window_0, string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0) =>
		NativeDialogs.Show(iwin32Window_0?.Handle ?? GetDialogOwner(null), string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);

	public static DialogResult ShowMessage(Window window_0, string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		if (window_0 != null && !window_0.Dispatcher.CheckAccess())
		{
			return window_0.Dispatcher.Invoke(() => ShowMessage(window_0, string_1, string_2, messageBoxButtons_0, messageBoxIcon_0));
		}

		DialogResult Show() => NativeDialogs.Show(GetDialogOwner(window_0), string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);

		return System.Windows.Application.Current?.Dispatcher.CheckAccess() == true ? ExecuteShowMessageBox(Show) : Show();
	}

	public static DialogResult ShowMessage(string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0) =>
		ShowMessage((Window)null, string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);

	public static DialogResult ShowMessage(string string_1, string string_2) =>
		ShowMessage(string_1, string_2, MessageBoxButtons.OK, MessageBoxIcon.None);

	public static DialogResult ShowMessage(string string_1) => ShowMessage(string_1, ProductIdentity.Name);

	internal static bool ConfirmWithVerification(Window owner, string text, string caption, string verification, out bool verified)
	{
		if (NativeDialogs.TryShow(GetDialogOwner(owner), text, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
			verification, out DialogResult result, out verified))
		{
			return result == DialogResult.Yes;
		}

		var dialog = new FrmMessageBoxExtended(text, caption, verification, MessageBoxIcon.Warning, CommonEnums.MessageBoxButtons.YesNo);
		if (owner?.IsVisible == true)
		{
			dialog.Owner = owner;
		}
		bool confirmed = dialog.ShowDialog() == true;
		verified = dialog.IsDoNotShowChecked;
		return confirmed;
	}

	private static IntPtr GetDialogOwner(Window owner)
	{
		if (owner?.IsVisible == true)
		{
			return new WindowInteropHelper(owner).Handle;
		}

		IntPtr active = NativeDialogs.GetActiveWindow();
		if (active != IntPtr.Zero)
		{
			return active;
		}

		Window main = ApplicationExtensions.BaseOwner;
		return main?.Dispatcher.CheckAccess() == true && main.IsVisible ? new WindowInteropHelper(main).Handle : IntPtr.Zero;
	}

	public static T ExecuteShowMessageBox<T>(Func<T> func_0)
	{
		using (new OverrideCursor(System.Windows.Input.Cursors.Arrow))
		{
			return func_0();
		}
	}

	public static string DecodeEncodedNonAsciiCharacters(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return string_1;
		}
		if (dictionary_0.TryGetValue(string_1, out var value))
		{
			return value;
		}
		int length = string_1.Length;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < length; i++)
		{
			char c = string_1[i];
			if (c == '\\' && i + 6 < length && (string_1[i + 1] == 'U' || string_1[i + 1] == 'u') && string_1[i + 2] == '+')
			{
				string s = string_1.Substring(i + 3, 4);
				if (int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
				{
					c = (char)result;
					i += 6;
				}
			}
			stringBuilder.Append(c);
		}
		value = stringBuilder.ToString().Replace("%%d", '°'.ToString()).Replace("%%c", 'Ø'.ToString());
		dictionary_0.Add(string_1, value);
		return value;
	}


	public static string GetHelpFilePath()
	{
		CommonEnums.eLanguare currentLanguage = Configuration.GetConfiguration().CurrentLanguage;
		if (CommonEnums.eLanguare.Turkey == currentLanguage)
		{
			return Path.Combine(Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath), "Help\\Guide.tr-TR.html");
		}
		return Path.Combine(Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath), "Help\\Guide.html");
	}
}
