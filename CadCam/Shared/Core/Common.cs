using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class Common
    {
        public static class StatusBarMessages
        {
            public const string ENTERTHELENGTHANDANGLEVALUES = "ENTER_THE_LENGTH_AND_ANGLE_VALUES";

            public const string ENTERTHELENGHTANDWIDTHVALUES = "ENTER_THE_LENGHT_AND_WIDTH_VALUES";

            public const string ENTERTHEDIAMETERORRADIUSVALUES = "ENTER_THE_DIAMETER_OR_RADIUS_VALUES";

            public const string ENTERTHESIDESQUANTITY = "ENTER_THE_SIDES_QUANTITY";

            public const string ENTERTHECENTERPOINTORSELECTWITHMOUSE = "ENTER_THE_CENTER_POINT_OR_SELECT_WITH_MOUSE";

            public const string ENTERTHERADIUSVALUE = "ENTER_THE_RADIUS_VALUE";

            public const string ENTERTHESTARTANGLEORSELECTWITHMOUSE = "ENTER_THE_START_ANGLE_OR_SELECT_WITH_MOUSE";

            public const string ENTERTHEENDANGLEORSELECTWITHMOUSE = "ENTER_THE_END_ANGLE_OR_SELECT_WITH_MOUSE";

            public const string ENTERTHESTARTPOINTORSELECTWITHMOUSE = "ENTER_THE_START_POINT_OR_SELECT_WITH_MOUSE";

            public const string SELECTTHEENDPOINT = "SELECT_THE_END_POINT";

            public const string ENTERTHEMINORRADIUS = "ENTER_THE_MINOR_RADIUS";

            public const string ENTERTHEMAJORRADIUS = "ENTER_THE_MAJOR_RADIUS";

            public const string IDLEMODE = "IDLE_MODE";

            public const string SELECTSTARTPOINT = "SELECT_START_POINT";

            public const string RIGHTCLICKTHEMOUSE = "RIGHT_CLICK_THE_MOUSE";

            public const string SELECTCENTERPOINT = "SELECT_CENTER_POINT";

            public const string INPUTLENGTHWIDTH = "INPUT_LENGTH_WIDTH";

            public const string SELECTREFERENCEPOINT = "SELECT_REFERENCE_POINT";

            public const string INPUTRADIUS = "INPUT_RADIUS";

            public const string INPUTTHEDIMENSION = "INPUT_THE_DIMENSION";

            public const string INPUTTOLERANCEVALUE = "INPUT_TOLERANCE_VALUE";

            public const string OPERATIONFAILED = "OPERATION_FAILED";

            public const string SELECTSECONDPOINT = "SELECT_SECOND_POINT";

            public const string REFERENCEPOINT = "REFERENCE_POINT";

            public const string ROTATIONANGLE = "ROTATION_ANGLE";

            public const string SELECTANEWLEADINLEADOUTPOSITIONONTHECONTOUR = "SELECT_A_NEW_LEAD_IN_LEAD_OUT_POSITION_ON_THE_CONTOUR";

            public const string SELECTANEWLEADINLEADOUTPOSITIONONTHECONTOURORCONTINUOUSLYLEFTCLICKTHEMOUSETOMODIFYLEAD = "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";

            public const string INPUTTOLERANCEVALUECLICKAPPLY = "INPUT_TOLERANCE_VALUE_CLICK_APPLY";

            public const string ON = "ON";

            public const string OFF = "OFF";

            public const string SELECTIONMODE = "SELECTION_MODE";

            public const string SELECTIONMODEPART = "SELECTION_MODE_PART";

            public const string SELECTIONMODECONTOUR = "SELECTION_MODE_CONTOUR";

            public const string SELECTIONMODEEDGE = "SELECTION_MODE_EDGE";

            public const string SELECTAPPLICATIONONTHEWINDOW = "SELECT_APPLICATION_ON_THE_WINDOW";

            public const string LINE = "LINE";

            public const string INPUTLENGTHANDANGLE = "INPUT_LENGTH_AND_ANGLE";

            public const string LINESELECTSTARTPOINT = "LINE_SELECT_START_POINT";

            public const string SPLINE = "SPLINE";

            public const string SELECTNEXTPOINT = "SELECT_NEXT_POINT";

            public const string PRESSENTERTOEND = "PRESS_ENTER_TO_END";

            public const string RECTANGLE = "RECTANGLE";

            public const string INPUTLENGTHWIDTHANDANGLE = "INPUT_LENGTH_WIDTH_AND_ANGLE";

            public const string CIRCLE = "CIRCLE";

            public const string POLYGON = "POLYGON";

            public const string INPUTSIDESRADIUS = "INPUT_SIDES_RADIUS";

            public const string ARC = "ARC";

            public const string POINT = "POINT";

            public const string ELLIPSE = "ELLIPSE";

            public const string SLOT = "SLOT";

            public const string TRIM = "TRIM";

            public const string SELECTUNWANTEDOBJECTS = "SELECT_UNWANTED_OBJECTS";

            public const string EXTEND = "EXTEND";

            public const string SELECTTHEOBJECTTOBEEXTENDEDTO = "SELECT_THE_OBJECT_TO_BE_EXTENDED_TO";

            public const string CLICKONTHEOBJECTTOEXTEND = "CLICK_ON_THE_OBJECT_TO_EXTEND";

            public const string OFFSET = "OFFSET";

            public const string INPUTTHEOFFSETVALUE = "INPUT_THE_OFFSET_VALUE";

            public const string SELECTOFFSETSIDE = "SELECT_OFFSET_SIDE";

            public const string SCALE = "SCALE";

            public const string INPUTSCALEVALUE = "INPUT_SCALE_VALUE";

            public const string CHAMFER = "CHAMFER";

            public const string SELECTFIRSTEDGE = "SELECT_FIRST_EDGE";

            public const string SELECTSECONDEDGE = "SELECT_SECOND_EDGE";

            public const string STEPLINE = "STEPLINE";

            public const string ROUNDCORNER = "ROUNDCORNER";

            public const string SHAPELIBRARY = "SHAPELIBRARY";

            public const string SelectShape = "SELECT_SHAPE";

            public const string TEXTTOOLS = "TEXTTOOLS";

            public const string INPUTTEXTVARIABLE = "INPUT_TEXT_VARIABLE";

            public const string DETECTERROR = "DETECTERROR";

            public const string CLICKDETECTERROR = "CLICK_DETECT_ERROR";

            public const string DETECTERRORFIXERROR = "DETECT_ERROR_FIX_ERROR";

            public const string REDUCENODE = "REDUCENODE";

            public const string SELECTSHAPE = "SELECTSHAPE";

            public const string SELECTOBJECTPRESSCTRLFORMULTISELECTION = "SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION";

            public const string SELECTOBJECTPRESSCTRLFORMULTISELECTIONORRIGHTCLICKFOREDGESELECTIONMODE = "SELECT_OBJECT_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_EDGE_SELECTION_MODE";

            public const string SELECTEDGEPRESSCTRLFORMULTISELECTIONORRIGHTCLICKFOROBJECTSELECTIONMODE = "SELECT_EDGE_PRESS_CTRL_FOR_MULTI_SELECTION_OR_RIGHT_CLICK_FOR_OBJECT_SELECTION_MODE";

            public const string MOVESHAPE = "MOVESHAPE";

            public const string INPUTDISTANCEANDANGLE = "INPUT_DISTANCE_AND_ANGLE";

            public const string COPYSHAPE = "COPYSHAPE";

            public const string INPUTDISTANCEBETWEENANGLE = "INPUT_DISTANCE_BETWEEN_ANGLE";

            public const string COPYARRAY = "COPYARRAY";

            public const string INPUTVARIABLES = "INPUT_VARIABLES";

            public const string MIRRORCAD = "MIRRORCAD";

            public const string SELECTMIRRORLINEFIRSTPOINT = "SELECT_MIRROR_LINE_FIRST_POINT";

            public const string SELECTMIRRORLINESECONDPOINT = "SELECT_MIRROR_LINE_SECOND_POINT";

            public const string ROTATECAD = "ROTATECAD";

            public const string INPUTROTATEANGLE = "INPUT_ROTATE_ANGLE";

            public const string HORIZONTALDIMENSION = "HORIZONTAL_DIMENSION";

            public const string VERTICALDIMENSION = "VERTICAL_DIMENSION";

            public const string POLARDIMENSION = "POLAR_DIMENSION";

            public const string ANGULARDIMENSION = "ANGULAR_DIMENSION";

            public const string SELECTFIRSTOBJECT = "SELECT_FIRST_OBJECT";

            public const string SELECTSECONDOBJECT = "SELECT_SECOND_OBJECT";

            public const string DIAMETERDIMENSION = "DIAMETER_DIMENSION";

            public const string SELECTOBJECT = "SELECT_OBJECT";

            public const string COMMONCUTSELECTION = "COMMONCUTSELECTION";

            public const string CLICKONARROWTOPERFORMCOMMONCUT = "CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT";

            public const string PRESSITOSELECTNEWOBJECT = "PRESS_I_TO_SELECT_NEW_OBJECT";

            public const string PATTERN = "PATTERN";

            public const string SELECTCOMMONCUTOBJECT = "SELECT_COMMON_CUT_OBJECT";

            public const string SELECTOBJECTTOINITIATEPATTERN = "SELECT_OBJECT_TO_INITIATE_PATTERN";

            public const string CLICKONARROWTOSELECTDIRECTION = "CLICK_ON_ARROW_TO_SELECT_DIRECTION";

            public const string PRESSITOSTARTNEWPATTERN = "PRESS_I_TO_START_NEW_PATTERN";

            public const string DELETEPATTERN = "DELETE_PATTERN";

            public const string CLICKONPATTERNTODELETE = "CLICK_ON_PATTERN_TO_DELETE";

            public const string NEWPOSITIONWILLBEAPPLIEDONALLIDENTICALPARTS = "NEW_POSITION_WILL_BE_APPLIED_ON_ALL_IDENTICAL_PARTS";

            public const string CLICKONLEADINLEADOUTTODELETE = "CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE";

            public const string CONTINUOUSLYLEFTCLICKTHEMOUSETOMODIFYLEAD = "CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";

            public const string INPUTTHECONNECTIONWIDTH = "INPUT_THE_CONNECTION_WIDTH";

            public const string SELECTCONNECTIONSTARTPOINT = "SELECT_CONNECTION_START_POINT";

            public const string SELECTCONNECTIONENDPOINT = "SELECT_CONNECTION_END_POINT";

            public const string CLICKONCONNECTIONTODELETE = "CLICK_ON_CONNECTION_TO_DELETE";

            public const string DRAWREMNANTPATH = "DRAW_REMNANT_PATH";

            public const string REMNANTSHEETAREA = "REMNANT_SHEET_AREA";

            public const string DELETEREMNANTPATH = "DELETE_REMNANT_PATH";

            public const string CLICKTHEWANTEDCORNER = "CLICK_THE_WANTED_CORNER";

            public const string SELECTTHECORNERTOBEDELETED = "SELECT_THE_CORNER_TO_BE_DELETED";

            public const string SELECTANYPOINTONTHECUTTINGPATH = "SELECT_ANY_POINT_ON_THE_CUTTING_PATH";

            public const string PRESSF9TOPREVIEWBEVEL = "PRESS_F9_TO_PREVIEW_BEVEL";

            public const string CLICKONANOBJECTTODELETEBEVEL = "CLICK_ON_AN_OBJECT_TO_DELETE_BEVEL";

            public const string SELECTFIRSTBEVELOBJECT = "SELECT_FIRST_BEVEL_OBJECT";

            public const string SELECTSECONDBEVELOBJECT = "SELECT_SECOND_BEVEL_OBJECT";

            public const string PRESSPLUSMINUSTOMODIFYOBJECTLENGTH = "PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH";

            public const string PRESSCTRLPLUSTOMEETOBJECTS = "PRESS_CTRL_PLUS_TO_MEET_OBJECTS";

            public const string CLICKONLEADINLEADOUTTOCONVERT = "CLICK_ON_LEAD_IN_LEAD_OUT_TO_CONVERT";

            public const string SELECTANEDGEFORLASTCUT = "SELECT_AN_EDGE_FOR_LAST_CUT";

            public const string CLICKONEDGETOGENERATELEADPOINT = "CLICK_ON_EDGE_TO_GENERATE_LEAD_POINT";

            public const string CLICKONPIERCINGHOLETHATYOUWANTTOMAKEBEVELPIERCINGHOLE = "CLICK_ON_PIERCING_HOLE_THAT_YOU_WANT_TO_MAKE_BEVEL_PIERCING_HOLE";

            public const string CLICKONLOOPTHATYOUWANTTOMODIFY = "CLICK_ON_LOOP_THAT_YOU_WANT_TO_MODIFY";

            public const string DRAGMOUSETOMODIFYRADIUSORLENGHTOFLOOP = "DRAG_MOUSE_TO_MODIFY_RADIUS_OR_LENGHT_OF_LOOP";

            public const string TEMPORARYTRACKINGSTATUS = "TEMPORARY_TRACKING_STATUS";

            public const string TEMPORARYTRACKINGACQUISITIONMETHODSTATUS = "TEMPORARY_TRACKING_ACQUISITION_METHOD_STATUS";

            public const string TEMPORARYTRACKINGACQUISITIONMETHODSHORTCUT = "TEMPORARY_TRACKING_ACQUISITION_METHOD_SHORT_CUT";

            public const string AUTOMATICACQUISITION = "AUTOMATIC_ACQUISITION";

            public const string SHIFTTOACQUIRE = "SHIFT_TO_ACQUIRE";

            public const string SELECTANEDGETOCUT = "SELECT_AN_EDGE_TO_CUT";

            public const string SELECTANEDGENOTTOCUT = "SELECT_AN_EDGE_NOT_TO_CUT";

            public const string SELECTEDGEFORCUTTINGDIRECTION = "SELECT_EDGE_FOR_CUTTING_DIRECTION";
        }

        public const string DXFCREATEDBY = "Created By Steel's CAM V";

        public const double DefaultWidth = 4.0;

        public const double ZoomFactor = 0.20000000298023224;

        public const string ElapsedTime = "ElapsedTime";

        public const string Cancel = "Cancel";

        public const string CancellingOperation = "CancellingOperation";

        public const string SELECTSHAPETOEDITPROPERTY = "SELECT_SHAPE_TO_EDIT_PROPERTY";

        public const string SELECTIONERRORSELECTSHAPE = "SELECTION_ERROR_SELECTSHAPE";

        public const string INVALIDSHAPESFORRECTANGULARCOMMONCUT = "INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT";

        public const string SHAPESAREALREADYEXPLODED = "SHAPES_ARE_ALREADY_EXPLODED";

        public const string MARKINGOPERATIONFAIL = "MARKING_OPERATION_FAIL";

        public const string MARKINGINTERSECTHOLE = "MARKING_INTERSECT_HOLE";

        public const string MARKINGNOTFIT = "MARKING_NOTFIT";

        public const string MARKINGOUTOFSHAPE = "MARKING_OUT_OF_SHAPE";

        public const string MARKINGOUTOFREMNANT = "MARKING_OUT_OF_REMNANT";

        public const string REMNANTMARKINGNOTALLOW = "REMNANT_MARKING_NOT_ALLOW";

        public const string BEVEL = "BEVEL";

        public const string TOPBEVELISNOTPOSSIBLEFORGIVENPARAMETERS = "TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS";

        public const string BOTTOMBEVELISNOTPOSSIBLEFORGIVENPARAMETERS = "BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS";

        public const string SELECTBEVELOBJECTSFROMASAMEPART = "SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART";

        public const string SELECTDIFFERENTBEVELOBJECTS = "SELECT_DIFFERENT_BEVEL_OBJECTS";

        public const string SELECTBEVELOBJECTSOFSAMEBEVELCUTTINGTYPE = "SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE";

        public const string BEVELSHAPEDISTORTDUETOSELECTEDBEVELEDGES = "BEVEL_SHAPE_DISTORT_DUE_TO_SELECTED_BEVEL_EDGES";

        public const string DOYOUWANTTOCONTINUE = "DO_YOU_WANT_TO_CONTINUE";

        public const string CAXISFAILED = "C_AXIS_FAILED";

        public const string REMNANT = "REMNANT";

        public const string AUTOREMNANTISALREADYEXISTDOYOUWANTTOUPDATE = "AUTO_REMNANT_IS_ALREADY_EXIST_DO_YOU_WANT_TO_UPDATE";

        public const string INVALIDREMNANTEXISTONSHEET = "INVALID_REMNANT_EXIST_ON_SHEET";

        public const string NOCLOSEDSHAPEFOUND = "NO_CLOSED_SHAPE_FOUND";

        public const string CLOSEDSHAPE = "CLOSED_SHAPE";

        public const string FEATUREUNDERDEVELOPMENT = "FEATURE_UNDER_DEVELOPMENT";

        public const string FEATUREDEVELOPMENTERROR = "FEATURE_DEVELOPMENT_ERROR";

        public const string ANGLEVALUEMESSAGE = "ANGLE_VALUE_MESSAGE";

        public const string ERROR = "ERROR";

        public const string COULDTAKETIMEMESSAGE = "COULD_TAKE_TIME_MESSAGE";

        public const string CONTINUE = "CONTINUE";

        public const string SCALINGERRORSAMESCALE = "SCALING_ERROR_SAMESCALE";

        public const string SCALLINGNOTE = "SCALLING_NOTE";

        public const string CAMSHAPEADDMESSAGE = "CAM_SHAPE_ADD_MESSAGE";

        public const string CAMSHAPENOTVALIDLENGTHMESSAGE = "CAM_SHAPE_NOT_VALID_LENGTH_MESSAGE";

        public const string AUTOCOMMONCUTLEADGENERATIONCAPTION = "AUTO_COMMON_CUT_LEAD_GENERATION_CAPTION";

        public const string AUTOCOMMONCUTLEADGENERATIONFAILED = "AUTO_COMMON_CUT_LEAD_GENERATION_FAILED";

        public const string NESTINGSAVED = "NESTING_SAVED";

        public const string DOYOUWANTTOLOADREMANTTOOLPATH = "DO_YOU_WANT_TO_LOAD_REMANT_TOOLPATH";

        public const string OPENNESTINGCAPTION = "OPEN_NESTING_CAPTION";

        public const string DOYOUWANTTOKEEPORIGINALSHAPES = "DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES";

        public const string MIRROR = "MIRROR";

        public const string LEADINPOINTORLEADOUTPOINTOUTSIDEOFCANVAS = "LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS";

        public const string DONOTSHOWTHISMESSAGEAGAIN = "DO_NOT_SHOW_THIS_MESSAGE_AGAIN";

        public const string LEADCANNOTBEGENERATEDUETOINTERSECTION = "LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION";

        public const string PIERCINGWILLOVERLAPTHEPART = "PIERCING_WILL_OVERLAP_THE_PART";

        public const string LEADINLEADOUTWILLDISTORTSHAPES = "LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES";

        public const string EDITLEADINLEADOUTMANUALLY = "EDIT_LEAD_IN_LEAD_OUT_MANUALLY";

        public const string CHANGECUTTINGSEQUENCE = "CHANGE_CUTTINGSEQUENCE";

        public const string SEQUENCECHANGEWARNING = "SEQUENCECHANGE_WARNING";

        public const string CAMSHAPEINVALID = "CAM_SHAPE_INVALID";

        public const string CAMSHAPECHECKEEROR = "CAM_SHAPE_CHECK_EEROR";

        public const string CLOSESHAPECHECKEEROR = "CLOSE_SHAPE_CHECK_EEROR";

        public const string SHAPEISCLOSED = "SHAPE_IS_CLOSED";

        public const string CHECKCLOSEDSHAPE = "CHECK_CLOSED_SHAPE";

        public const string SELECTSHAPE = "SELECT_SHAPE";

        public const string CADCAMFILEFILTER = "CADCAM Files .CCA|*.CCA";

        public const string DXFFILEFILTER = "DXF Files .DXF|*.DXF";

        public const string CAMFILEFILTER = "CAM Files .CCM|*.CCM";

        public const string GCODEFILEFILTER = "CAM Files .CAM|*.CAM";

        public const string ESSIFILEFILTER = "ESSI Files .mpg|*.mpg";

        public const string DEFAULTFILENAME = "DEFAULT_FILE_NAME";

        public const string DOYOUWANTTOSAVEFILE = "DO_YOU_WANT_TO_SAVE_FILE";

        public const string SAVEFILE = "SAVE_FILE";

        public const string PROBLEMINCREATINGCAMSHAPE = "PROBLEM_IN_CREATING_CAM_SHAPE";

        public const string FILENOTFOUND = "FILE_NOT_FOUND";

        public const string CALCULATORNOTFOUND = "CALCULATOR_NOT_FOUND";

        public const string DXFFILEIMPORT = "DXF_FILE_IMPORT";

        public const string DXFFILEEXPORT = "DXF_FILE_EXPORT";

        public const string CCAFILEIMPORT = "CCA_FILE_IMPORT";

        public const string CCMFILEIMPORT = "CCM_FILE_IMPORT";

        public const string CCAFILEEXPORT = "CCA_FILE_EXPORT";

        public const string CCMFILEEXPORT = "CCM_FILE_EXPORT";

        public const string PLEASESELECTONLYOBJECTTOVIEWPROPERTY = "PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY";

        public const string SHAPEOUTOFSHEET = "SHAPE_OUT_OF_SHEET";

        public const string OUTOFSHEET = "OUT_OF_SHEET";

        public const string SELECTFILE = "SELECT_FILE";

        public const string ENTERFILENAME = "ENTER_FILE_NAME";

        public const string FILEFORMAT = "FILE_FORMAT";

        public const string ADDFILE = "ADD_FILE";

        public const string DXFFILEEXT = "DXF_FILE_EXT";

        public const string ESSIFILEEXT = "ESSI_FILE_EXT";

        public const string CCAFILEEXT = "CCA_FILE_EXT";

        public const string CCMFILEEXT = "CCM_FILE_EXT";

        public const string CCNFILEEXT = "CCN_FILE_EXT";

        public const string SIDESVALUEMESSAGE = "SIDES_VALUE_MESSAGE";

        public const string INVALIDPROPERTYVALUEMESSAGE = "INVALID_PROPERTY_VALUE_MESSAGE";

        public const string ROTATIONVALUEMESSAGE = "ROTATION_VALUE_MESSAGE";

        public const string SCALLINGVALUEMESSAGE = "SCALLING_VALUE_MESSAGE";

        public const string SHAPESOUTOFSHEET = "SHAPES_OUT_OF_SHEET";

        public const string SHAPEOUTOFSHEETORINTERSECTWITH = "SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH";

        public const string CAMSHAPEROTATIONFAILED = "CAM_SHAPE_ROTATION_FAILED";

        public const string CAMROTATION = "CAM_ROTATION";

        public const string CAMFLIP = "CAM_FLIP";

        public const string CUTTINGPATHWILLBEDELETED = "CUTTING_PATH_WILL_BE_DELETED";

        public const string CUTTINGPATH = "CUTTING_PATH";

        public const string OPERATIONFAILED = "OPERATION_FAILED";

        public const string DISTANCEBTWSHAPESLEADINLEADOUTVALIDATION = "DISTANCE_BTWSHAPES_LEADINLEADOUT_VALIDATION";

        public const string DISTANCEISTOOLARGEFORSELECTEDSHAPES = "DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES";

        public const string RADIUSISTOOLARGEFORSELECTEDSHAPES = "RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES";

        public const string LEADINLEADOUTCAPTION = "LEADIN_LEADOUT_CAPTION";

        public const string INVALIDOFFSETBYVALUE = "INVALID_OFFSET_BY_VALUE";

        public const string INVALIDISDEFAULTOFFSETBYVALUE = "INVALID_IS_DEFAULT_OFFSET_BY_VALUE";

        public const string MULTIPLELINESSELECTED = "MULTIPLE_LINES_SELECTED";

        public const string NESTINGINPROGRESS = "NESTING_IN_PROGRESS";

        public const string NESTINGCOMPLETED = "NESTING_COMPLETED";

        public const string NESTINGCANCELED = "NESTING_CANCELED";

        public const string FILESSAVED = "FILES_SAVED";

        public const string SHEETMARGINCANNOTBELESSTHATZERO = "SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO";

        public const string SHEETMARGINERROR = "SHEET_MARGIN_ERROR";

        public const string STANDARDPARTSETTINGSSAVED = "STANDARD_PART_SETTINGS_SAVED";

        public const string STANDARDPARTSETTINGSSAVINGFAILED = "STANDARD_PART_SETTINGS_SAVING_FAILED";

        public const string STANDARDPARTSETTINGS = "STANDARD_PART_SETTINGS";

        public const string NOSHAPEFOUND = "NO_SHAPE_FOUND";

        public const string NOTFOUND = "NOT_FOUND";

        public const string VALUENOTFOUNDDATABASE = "VALUE_NOT_FOUND_DATABASE";

        public const string VALUENOTFOUNDDATABASE1 = "VALUE_NOT_FOUND_DATABASE1";

        public const string VALUENOTFOUNDDATABASE2 = "VALUE_NOT_FOUND_DATABASE2";

        public const string VALUENOTFOUNDDATABASE3 = "VALUE_NOT_FOUND_DATABASE3";

        public const string VALUENOTFOUNDDATABASE4 = "VALUE_NOT_FOUND_DATABASE4";

        public const string VALUENOTFOUNDDATABASE5 = "VALUE_NOT_FOUND_DATABASE5";

        public const string DATABASE = "DATABASE";

        public const string SAVEDPLATE = "SAVED_PLATE";

        public const string MATERIALMANAGEMENTCAPTION = "MATERIALMANAGEMENTCAPTION";

        public const string ALPHABETICMATERIALNAME = "ALPHABETIC_MATERIAL_NAME";

        public const string VALMATERIALDELETE = "VAL_MATERIAL_DELETE";

        public const string VALMATERIALTYPEDELETE = "VAL_MATERIAL_TYPE_DELETE";

        public const string ADDMATERIALTYPEFAIL = "ADD_MATERIAL_TYPE_FAIL";

        public const string VALMSGMATERIALTYPENAME = "VALMSG_MATERIALTYPE_NAME";

        public const string VALMSGMATERIALTHICKNESS = "VALMSG_MATERIAL_THICKNESS";

        public const string UNIQUEMATERIALTHICKNESS = "UNIQUE_MATERIAL_THICKNESS";

        public const string DATAADDFAILED = "DATA_ADD_FAILED";

        public const string DATAUPDATEFAILED = "DATA_UPDATE_FAILED";

        public const string DATADELETEFAILED = "DATA_DELETE_FAILED";

        public const string VALIDMATERIALNAME = "VALID_MATERIAL_NAME";

        public const string VALIDMATERIALDENSITY = "VALID_MATERIAL_DENSITY";

        public const string UNIQUEMATERIALNAME = "UNIQUE_MATERIAL_NAME";

        public const string UNIQUEMATERIALTYPENAME = "UNIQUE_MATERIALTYPE_NAME";

        public const string VALIDMATERIALTYPENAME = "VALID_MATERIALTYPE_NAME";

        public const string EMPTYMATERIAL = "EMPTY_MATERIAL";

        public const string EMPTYMATERIALTYPE = "EMPTY_MATERIAL_TYPE";

        public const string INVALIDMATERIALTYPE = "INVALID_MATERIAL_TYPE";

        public const string VALIDATECUTTINGTOOL = "VALIDATECUTTINGTOOL";

        public const string INVALIDSHAPEFOROFFSET = "INVALID_SHAPE_FOR_OFFSET";

        public const string OffsetFailureWarning = "Offset_Failure_Warning";

        public const string INVALIDSHAPE = "INVALID_SHAPE";

        public const string INVALIDOFFSET = "INVALID_OFFSET";

        public const string SELECTTEXTSHAPE = "SELECT_TEXT_SHAPE";

        public const string VALIDTEXTSHAPE = "VALID_TEXT_SHAPE";

        public const string COMINGSOON = "COMING_SOON";

        public const string SIMULATORCANVAS = "SIMULATORCANVAS";

        public const string VALMSGMATERIALTHICKNESSOFFSETCUTTING = "VALMSG_MATERIAL_THICKNESS_OFFSET_CUTTING";

        public const string INVALIDGROUPSHAPE = "INVALID_GROUP_SHAPE";

        public const string INSUFFICIENTGROUPINGPARTS = "INSUFFICIENT_GROUPING_PARTS";

        public const string PARTISEXCLUDED = "PART_IS_EXCLUDED";

        public const string INVALIDCOPYASARRAYSHAPE = "INVALID_COPYASARRAY_SHAPE";

        public const string INSUFFICIENTCOPYASARRAYPARTS = "INSUFFICIENT_COPYASARRAY_PARTS";

        public const string INVALIDDIRECTORYPATH = "INVALID_DIRECTORY_PATH";

        public const string DIRECTORYPATHERROR = "DIRECTORY_PATH_ERROR";

        public const string GENERATETOOLPATHBEFOREEXPORTFILE = "GENERATE_TOOLPATH_BEFORE_EXPORT_FILE";

        public const string GENERATETOOLPATHBEFORESIMULATION = "GENERATE_TOOLPATH_BEFORE_SIMULATION";

        public const string NOPARTSAVAILABLEONSHEET = "NO_PARTS_AVAILABLE_ON_SHEET";

        public const string REMNANTHASNOTOOLPATH = "REMNANT_HAS_NO_TOOLPATH";

        public const string DOYOUWANTTOSAVEIT = "DO_YOU_WANT_TO_SAVE_IT";

        public const string SAVE = "SAVE";

        public const string EXPORTERROR = "EXPORT_ERROR";

        public const string WANTTOREMOVEALLOBJECTS = "WANT_TO_REMOVE_ALL_OBJECTS";

        public const string CLEARALL = "CLEAR_ALL";

        public const string CONVERTEDTEXTTOVECTOR = "CONVERTED_TEXT_TO_VECTOR";

        public const string TEXTTOVECTOR = "TEXT_TO_VECTOR";

        public const string CORRECTCONTOURSUCCESS = "CORRECT_CONTOUR_SUCCESS";

        public const string REDUCENODES = "REDUCE_NODES";

        public const string NODESREDUCEDFROMTO = "NODES_REDUCED_FROM_TO";

        public const string CONVERTTOARCS = "CONVERT_TO_ARCS";

        public const string NUMBEROFARCS = "NUMBER_OF_ARCS";

        public const string NUMBEROFLINES = "NUMBER_OF_LINES";

        public const string COUNTINGNODESANDCONTOURS = "COUNTING_NODES_AND_CONTOURS";

        public const string CONVERSIONINPROGRESS = "CONVERSION_IN_PROGRESS";

        public const string THEREARENOELIGIBLEOBJECTSFOUNDFORCONVERSION = "THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION";

        public const string CORRECTCONTOURFAIL = "CORRECT_CONTOUR_FAIL";

        public const string SHEETNAMETOSAVE = "SHEET_NAME_TO_SAVE";

        public const string INVALIDPARTCONNECTION = "INVALID_PART_CONNECTION";

        public const string INVALIDPARTCONNECTIONMESSAGE = "INVALID_PART_CONNECTION_MESSAGE";

        public const string PLEASEWAIT = "PLEASE_WAIT";

        public const string NESTINGPROGRESSPLEASEWAIT = "NESTING_PROGRESS_PLEASE_WAIT";

        public const string PARTCONNECTIONINPROGRESS = "PART_CONNECTION_IN_PROGRESS";

        public const string PLEASETRYAGAINBYINCREASINGVALUEOFTOLERANCE = "PLEASE_TRY_AGAIN_BY_INCREASING_VALUE_OF_TOLERANCE";

        public const string ERRORSIZEISBIGGERTHANGIVENTOLERANCE = "ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE";

        public const string PLEASEINCREASETOLERANCEVALUE = "PLEASE_INCREASE_TOLERANCE_VALUE";

        public const string ERRORSAREHILIGHTEDPLEASECORRECTERRORS = "ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS";

        public const string DetectingOverlappingIntersectionConnection = "DetectingOverlappingIntersectionConnection";

        public const string FinalizingErrorDetectionProcess = "FinalizingErrorDetectionProcess";

        public const string ResolvingIntersections = "ResolvingIntersections";

        public const string ResolvingOverlapping = "ResolvingOverlapping";

        public const string ResolvingConnection = "ResolvingConnection";


        public const string INVALIDURL = "INVALID_URL";



        public const string STOCKSHEETDOESNOTMATCHMEASUREMENTUNIT = "STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT";

        public const string ALTERNATELEADSETTINGSNOTFOUND = "ALTERNATE_LEAD_SETTINGS_NOT_FOUND";

        public const string ALTERNATELEADSETTINGS = "ALTERNATE_LEAD_SETTINGS";

        public const string LEADSETTINGSSAVINGFAILED = "LEAD_SETTINGS_SAVING_FAILED";

        public const string LEADSETTINGS = "LEAD_SETTINGS";

        public const string LEADSETTINGSSAVED = "LEAD_SETTINGS_SAVED";

        public const string DOYOUWANTTOUPDATESHEETSTOCKQUANTITYINDATABASE = "DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE";

        public const string UPDATESHEETSTOCK = "UPDATE_SHEET_STOCK";

        public const string SHEETQUANTITYISDEDUCTEDFROMSTOCKMANAGEMENT = "SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT";

        public const string SHEETQUANTITYISNOTDEDUCTEDFROMSTOCKMANAGEMENT = "SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT";

        public const string ORIGINPOINT = "ORIGIN_POINT";

        public const string INVALIDORIGINPOINT = "INVALID_ORIGIN_POINT";

        public const string CreatingPAIRS = "Creating_PAIRS";

        public const string INVALIDMARKINGONLEAD = "INVALID_MARKING_ONLEAD";

        public const string INVALIDMARKINGONLEADINFO = "INVALID_MARKING_ONLEAD_INFO";

        public const string NOMATCHSHAPESFOUNDFORMARKING = "NOMATCH_SHAPES_FOUND_FOR_MARKING";

        public const string TRYLEADDELETEINFO = "TRYLEADDELETE_INFO";

        public const string LASTCUTEDGE = "LAST_CUT_EDGE";

        public const string LEADISREQUIREDONASHAPETOPERFORMTHISOPERATION = "LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION";

        public const string LASTCUTEDGECANNOTPERFORMONMICROJOINSHAPE = "LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE";

        public const string LASTCUTEDGECANNOTPERFORMONCUTEDGENOTCUTEDGESHAPE = "LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE";

        public const string BEVELISREQUIRETOPERFORMLASTCUTEDGE = "BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE";

        public const string BEVELISREQUIRETOPERFORMDELETEBEVEL = "BEVEL_IS_REQUIRE_TO_PERFORM_DELETE_BEVEL";

        public const string ONLYEDGEBEVEL = "ONLY_EDGE_BEVEL";

        public const string LEADISALREADYEXISTFORSELECTEDEDGE = "LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE";

        public const string PLEASEWAITPERFORMINGNESTING = "PLEASE_WAIT_PERFORMING_NESTING";

        public const string CANCELLINGNESTING = "CANCELLING_NESTING";

        public const string SOMECONTOURSHAVENOTBEENCUT = "SOME_CONTOURS_HAVE_NOT_BEEN_CUT";

        public const string Warning = "Warning";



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

        public const string ERRORINSHAPE = "ERROR_IN_SHAPE";

        public const string LoadPrevioiusNestingShapes = "LoadPrevioiusNestingShapes";

        public const string LoadPrevioiusNestedJob = "LoadPrevioiusNestedJob";

        public const string Loading = "Loading";

        public const string DimensionPoint1 = "DimensionPoint1";

        public const string DimensionPoint2 = "DimensionPoint2";

        public const string MEASUREDIMENSION = "MEASURE_DIMENSION";

        public const string SELECTFIRSTPOINT = "SELECT_FIRST_POINT";

        public const string FIRSTPOINT = "FIRST_POINT";

        public const string SELECTSECONDPOINT = "SELECT_SECOND_POINT";

        public const string SECONDPOINT = "SECOND_POINT";

        public const string SELECTOBJECT = "SELECT_OBJECT";

        public const string SELECTFIRSTOBJECT = "SELECT_FIRST_OBJECT";

        public const string SELECTSECONDOBJECT = "SELECT_SECOND_OBJECT";

        public const string LINESAREPARALLEL = "LINES_ARE_PARALLEL";

        public const string ANGULARDIMENSION = "ANGULAR_DIMENSION";

        public const string SPECIFYCURVEDOBJECT = "SPECIFY_CURVED_OBJECT";

        public const string DIAMETERDIMENSION = "DIAMETER_DIMENSION";

        public const string DOYOUWANTTODELETESELECTEDFOLDER = "DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER";

        public const string DELETEFOLDER = "DELETE_FOLDER";

        public const string ROTATIONANGLE = "ROTATION_ANGLE";

        public const string REFERENCEPOINT = "REFERENCE_POINT";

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

        public const string POLYLINE = "POLY_LINE";

        public const string ELLIPSE = "ELLIPSE";

        public const string ARC = "ARC";

        public const string POLYGON = "POLYGON";

        public const string STARTPOINT = "START_POINT";

        public const string ENDPOINT = "END_POINT";

        public const string LENGTH = "LENGTH";

        public const string ANGLE = "ANGLE";

        public const string CENTERPOINT = "CENTER_POINT";

        public const string HEIGHT = "HEIGHT";

        public const string SIDES = "SIDES";

        public const string POINT = "POINT";

        public const string WIDTH = "WIDTH";

        public const string NAME = "NAME";

        public const string TRANSPARENCY = "TRANSPARENCY";

        public const string IMAGE = "IMAGE";

        public const string RADIUS = "RADIUS";

        public const string TEXT = "TEXT";

        public const string MOUSECOORDI = "MOUSE_COORDI";

        public const string COORDI = "COORDI";

        public const string SetOptionsForPdfExport = "SetOptionsForPdfExport";

        public const string ENTERTHESIZEOFTHEELLIPSE = "ENTER_THE_SIZE_OF_THE_ELLIPSE";

        public const string LEADISNOTGENERATEDONOUTERBEFOREINNER = "LEAD_IS_NOT_GENERATED_ON_OUTER_BEFORE_INNER";

        public const string INVALIDLEADGENERATION = "INVALID_LEAD_GENERATION";

        public const string MICROJOINTNOTVALIDATTHISPOINT = "MICRO_JOINT_NOT_VALID_AT_THIS_POINT";

        public const string SELECTANYEDGEOFPARTTOSTARTCOMMONCUT = "SELECT_ANY_EDGE_OF_PART_TO_START_COMMONCUT";

        public const string SELECTEDGETOSTART = "SELECT_EDGE_TO_START";

        public const string COMMONCUTSTARTED = "COMMONCUT_STARTED";

        public const string SELECTREFERENCEPOINT = "SELECT_REFERENCE_POINT";

        public const string SPLINE = "Spline";

        public const string DELETELEADTOPERFORMTHISOPERATION = "DELETE_LEAD_TO_PERFORM_THIS_OPERATION";

        public const string INVALIDOPERATION = "INVALID_OPERATION";

        public const string DELETESHEET = "DELETE_SHEET";

        public const string DELETESHEETAREYOUSURE = "DELETE_SHEET_ARE_YOU_SURE";

        public const string DELETESHEETS = "DELETE_SHEETS";

        public const string DELETESHEETSAREYOUSURE = "DELETE_SHEETS_ARE_YOU_SURE";

        public const string CUTEDGE = "CUT_EDGE";

        public const string NOTCUTEDGE = "NOT_CUT_EDGE";

        public const string THISCOMMANDISFORSTRAIGHTCUTONLY = "THIS_COMMAND_IS_FOR_STRAIGHT_CUT_ONLY";

        public const string NOSHAPEFOUNDFLYCUT = "NO_SHAPE_FOUND_FLYCUT";

        public const string SHAPEHASNOLEAD = "SHAPE_HAS_NO_LEAD";

        public const string GENERATETOOLPATH = "GENERATE_TOOLPATH";

        public const string PROPERTYNOTSUPPORTED = "PROPERTY_NOT_SUPPORTED";



        public const string DETECTERROR = "DETECT_ERROR";

        public const string FIXERROR = "FIX_ERROR";

        public const string DETECTINGOVERLAPPING = "DETECTING_OVERLAPPING";

        public const string DETECTINGINTERSECTION = "DETECTING_INTERSECTION";

        public const string DETECTINGNOTCONNECTEDPOINTS = "DETECTING_NOT_CONNECTED_POINTS";

        public const string RESOLVEINGOVERLAPPING = "RESOLVEING_OVERLAPPING";

        public const string RESOLVEINGNOTCONNECTEDPOINTS = "RESOLVEING_NOTCONNECTED_POINTS";

        public const string RESOLVINGINTERSECTION = "RESOLVING_INTERSECTION";

        public const string ERRORHASBEENDETECTEDINSHAPE = "ERROR_HAS_BEEN_DETECTED_IN_SHAPE";

        public const string COMMONCUTFAIL = "COMMONCUT_FAIL";

        public const string COMMONCUTFAILONSELECTEDEDGES = "COMMONCUT_FAIL_ON_SELECTED_EDGES";

        public const string COMMONCUTFAILINTERSECTIONWITHOTHERS = "COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS";

        public const string COMMONCUTEXPLODE = "COMMONCUT_EXPLODE";

        public const string COMMONCUTEXPLODECONFIRMATIONMESSAGE = "COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE";

        public const string COMMONCUTFAILLEADALREADYEXISTS = "COMMONCUT_FAIL_LEAD_ALREADY_EXISTS";

        public const string COMMONCUTFAILHASMICROJOINT = "COMMONCUT_FAIL_HAS_MICROJOINT";

        public const string COMMONCUTFAILHASPATTERN = "COMMONCUT_FAIL_HAS_PATTERN";

        public const string COMMONCUTFAILHASBEVEL = "COMMONCUT_FAIL_HAS_BEVEL";

        public const string OPERATIONFAILHASPATTERN = "OPERATION_FAIL_HAS_PATTERN";

        public const string MICROJOINTCANNOTPERFORMONCOMMONCUT = "MICROJOINT_CAN_NOT_PERFORM_ON_COMMON_CUT";

        public const string MICROJOINTCANNOTPERFORMONBEVEL = "MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL";

        public const string BEVELCANNOTPERFORMONCONNECTEDPARTS = "BEVEL_CAN_NOT_PERFORM_ON_CONNECTED_PARTS";

        public const string PARTSPACING = "PART_SPACING";

        public const string RENESTINGREQUIRED = "RENESTING_REQUIRED";

        public const string FOLDERNAME = "FOLDER_NAME";

        public const string ACCESSDENIED = "ACCESS_DENIED";

        public const string FOLDERACCESSDENIED = "FOLDER_ACCESS_DENIED";

        public const string INVALID = "INVALID";

        public const string FOLDERCONTAINSINVALIDCHARACTERS = "FOLDER_CONTAINS_INVALID_CHARACTERS";

        public static readonly bool AllowParallelOffset = true;

        private static readonly Dictionary<string, string> dictionary_0 = [];

        public static readonly Version DXFExportFirstpointVersion = new("6.0.51.1675");

        public static readonly double TWOPI = Math.PI * 2.0;

        internal static ReadOnlySpan<double> DTORXArray =>
        [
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
        ];

        internal static ReadOnlySpan<double> DTORYArray =>
        [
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
        ];


        public static double RotationAngle => Configuration.GetConfiguration().RotationAngle;

        public static CommonEnums.MessageBoxResult ShowMessage(string? text, string? title = null,
            CommonEnums.MessageBoxButtons buttons = CommonEnums.MessageBoxButtons.Ok,
            CommonEnums.MessageBoxIcon icon = CommonEnums.MessageBoxIcon.None)
        {
            return DialogHelper.ShowMessage(null, text, title, buttons, icon);
        }

        public static string DecodeEncodedNonAsciiCharacters(string string1)
        {
            if (string.IsNullOrEmpty(string1))
            {
                return string1;
            }
            if (dictionary_0.TryGetValue(string1, out string? value))
            {
                return value;
            }
            int length = string1.Length;
            StringBuilder stringBuilder = new();
            for (int i = 0; i < length; i++)
            {
                char c = string1[i];
                if (c == '\\' && i + 6 < length && (string1[i + 1] == 'U' || string1[i + 1] == 'u') && string1[i + 2] == '+')
                {
                    string s = string1.Substring(i + 3, 4);
                    if (int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int result))
                    {
                        c = (char)result;
                        i += 6;
                    }
                }
                _ = stringBuilder.Append(c);
            }
            value = stringBuilder.ToString()
                .Replace("%%d", '°'.ToString(), StringComparison.Ordinal)
                .Replace("%%c", 'Ø'.ToString(), StringComparison.Ordinal);
            dictionary_0.Add(string1, value);
            return value;
        }
    }
}
