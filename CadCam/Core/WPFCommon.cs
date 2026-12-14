using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Media;

namespace SteelsCAM.CadCam;

public class WPFCommon
{
	public const double DefaultWidth = 4.0;

	public const Keys DefaultPanKey = Keys.Alt;

	public const double DefaultZoomFactor = 0.4000000059604645;

	public const double DefaultZoom = 1.0;

	public const double MaxZoom = 15.0;

	public const double ZoomFactor = 0.20000000298023224;

	public const int DefaultNodePointRectWidthHeight = 5;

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

	public const string SELECTION_ERROR_SELECTSHAPE = "SELECTION_ERROR_SELECTSHAPE";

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

	public const string CAM_SHAPE_INVALID = "CAM_SHAPE_INVALID";

	public const string CAM_SHAPE_CHECK_EEROR = "CAM_SHAPE_CHECK_EEROR";

	public const string SHAPE_IS_CLOSED = "SHAPE_IS_CLOSED";

	public const string CHECK_CLOSED_SHAPE = "CHECK_CLOSED_SHAPE";

	public const string SELECT_SHAPE = "SELECT_SHAPE";

	public const string CAD_CAM_FILE_FILTER = "CADCAM Files .CCA|*.CCA";

	public const string DXF_FILE_FILTER = "DXF Files .DXF|*.DXF";

	public const string CAM_FILE_FILTER = "CAM Files .CCM|*.CCM";

	public const string GCODE_FILE_FILTER = "NC Files .NC|*.NC";

	public const string ESSI_FILE_FILTER = "ESSI Files .mpg|*.mpg|ESSI Files .ESSI|*.ESSI";

	public const string DEFAULT_FILE_NAME = "DEFAULT_FILE_NAME";

	public const string DO_YOU_WANT_TO_SAVE_FILE = "DO_YOU_WANT_TO_SAVE_FILE";

	public const string SAVE_FILE = "SAVE_FILE";

	public const string PROBLEM_IN_CREATING_CAM_SHAPE = "PROBLEM_IN_CREATING_CAM_SHAPE";

	public const string FILE_NOT_FOUND = "FILE_NOT_FOUND";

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

	public const string CCA_FILE_EXT = "CCA_FILE_EXT";

	public const string CCM_FILE_EXT = "CCM_FILE_EXT";

	public const string SIDES_VALUE_MESSAGE = "SIDES_VALUE_MESSAGE";

	public const string ROTATION_VALUE_MESSAGE = "ROTATION_VALUE_MESSAGE";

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

	public const string LEADIN_LEADOUT_CAPTION = "LEADIN_LEADOUT_CAPTION";

	public const string INVALID_OFFSET_BY_VALUE = "INVALID_OFFSET_BY_VALUE";

	public const string INVALID_IS_DEFAULT_OFFSET_BY_VALUE = "INVALID_IS_DEFAULT_OFFSET_BY_VALUE";

	public const string MULTIPLE_LINES_SELECTED = "MULTIPLE_LINES_SELECTED";

	public const string NESTING_COMPLETED = "NESTING_COMPLETED";

	public const string FILES_SAVED = "FILES_SAVED";

	public const string SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO = "SHEET_MARGIN_CAN_NOT_BE_LESS_THAT_ZERO";

	public const string SHEET_MARGIN_ERROR = "SHEET_MARGIN_ERROR";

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

	public const string VALIDATECUTTINGTOOL = "VALIDATECUTTINGTOOL";

	public const string INVALID_SHAPE_FOR_OFFSET = "INVALID_SHAPE_FOR_OFFSET";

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

	public const int TrackingID = 101;

	public const double DefaultLayerWidth = 0.0;

	public const double LeadInLeadOutDistance = 5.0;

	public const int SINGLE_SHEET = 1;

	public const double DEFAULT_ROTATION_ANGLE = 90.0;

	public const string IdleMode = " ";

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

	public const string DarwRemnant = "DarwRemnant";

	public const string MoveLeadInLeadOut = "MoveLeadInLeadOut";

	public const string ERROR_IN_SHAPE = "ERROR_IN_SHAPE";

	public const string LoadPrevioiusNestingShapes = "LoadPrevioiusNestingShapes";

	public const string Loading = "Loading";

	public const string DimensionPoint1 = "DimensionPoint1";

	public const string DimensionPoint2 = "DimensionPoint2";

	public const string MEASURE_DIMENSION = "MEASURE_DIMENSION";

	public const string SELECT_FIRST_POINT = "SELECT_FIRST_POINT";

	public const string FIRST_POINT = "FIRST_POINT";

	public const string SELECT_SECOND_POINT = "SELECT_SECOND_POINT";

	public const string SECOND_POINT = "SECOND_POINT";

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

	public const string RADIUS = "RADIUS";

	public const string TEXT = "TEXT";

	public const string MOUSE_COORDI = "MOUSE_COORDI";

	public const string COORDI = "COORDI";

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

	public static Color DefaultColor = Colors.Black;

	public static double TWOPI = Math.PI * 2.0;

	public static Color DefaultBackgroundColor = Colors.LightGray;

	public static Color DefaultNodePointColor = Colors.Yellow;

	public static Color DefaultNodePointBackColor = Colors.Blue;

	public static string MyGallery_Path = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + Path.DirectorySeparatorChar + "MyGallery" + Path.DirectorySeparatorChar;

	[CompilerGenerated]
	private static Func<System.Windows.Controls.Control, bool> func_0;

	public static double RotationAngle => Configuration.GetConfiguration().RotationAngle;

	public static DialogResult ShowMessageRemoveInFuture(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return Common.ShowMessage(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	public static DialogResult ShowMessage(IWin32Window iwin32Window_0, string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return Common.ShowMessage(iwin32Window_0, string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	public static DialogResult ShowMessage(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return Common.ShowMessage(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	public static DialogResult ShowMessage(string string_0, string string_1)
	{
		return Common.ShowMessage(string_0, string_1);
	}

	public static DialogResult ShowMessage(string string_0)
	{
		return Common.ShowMessage(string_0);
	}


	public static Window GetParentWindow(DependencyObject dependencyObject_0)
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent == null)
		{
			return null;
		}
		if (parent is Window result)
		{
			return result;
		}
		return GetParentWindow(parent);
	}

	public static bool IsValid(DependencyObject dependencyObject_0)
	{
		if (Validation.GetHasError(dependencyObject_0))
		{
			return false;
		}
		System.Windows.Controls.Control control = GetTypedChild<System.Windows.Controls.Control>(dependencyObject_0).FirstOrDefault((System.Windows.Controls.Control control_0) => Validation.GetHasError(control_0));
		if (control != null)
		{
			control.Focus();
			return false;
		}
		return true;
	}

	public static bool IsValidData<T>(T gparam_0) where T : class
	{
		List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
		ValidationContext validationContext = new ValidationContext(gparam_0, null, null);
		return Validator.TryValidateObject(gparam_0, validationContext, validationResults, validateAllProperties: true);
	}

	public static T GetTypedParent<T>(DependencyObject dependencyObject_0) where T : class
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent == null)
		{
			return null;
		}
		if (parent is T result)
		{
			return result;
		}
		return GetTypedParent<T>(parent);
	}

	public static IEnumerable<T> GetTypedChild<T>(DependencyObject dependencyObject_0) where T : class
	{
		if (dependencyObject_0 == null)
		{
			yield return null;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			if (child == null)
			{
				yield return null;
			}
			if (!(child is T val))
			{
				foreach (T item in GetTypedChild<T>(child))
				{
					yield return item;
				}
			}
			else
			{
				yield return val;
			}
		}
	}

	public static IEnumerable<T> GetTypedLogicalChild<T>(DependencyObject dependencyObject_0) where T : class
	{
		if (dependencyObject_0 == null)
		{
			yield break;
		}
		foreach (object child in LogicalTreeHelper.GetChildren(dependencyObject_0))
		{
			if (!(child is DependencyObject dependencyObject))
			{
				continue;
			}
			if (!(dependencyObject is T val))
			{
				foreach (T item in GetTypedLogicalChild<T>(dependencyObject))
				{
					yield return item;
				}
			}
			else
			{
				yield return val;
			}
		}
	}

	public static T FindChildElement<T>(DependencyObject dependencyObject_0, string string_0, CommonEnums.SearchElementBy searchElementBy_0)
	{
		if (dependencyObject_0 == null)
		{
			return default;
		}
		T val = default;
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			T val2 = (T)(object)((child is T) ? child : null);
			if (val2 == null)
			{
				val = FindChildElement<T>(child, string_0, searchElementBy_0);
				if (val != null)
				{
					break;
				}
				continue;
			}
			if (!string.IsNullOrEmpty(string_0))
			{
				if (!(child is FrameworkElement frameworkElement))
				{
					continue;
				}
				bool flag = false;
				switch (searchElementBy_0)
				{
				case CommonEnums.SearchElementBy.Name:
					if (frameworkElement.Name == string_0)
					{
						flag = true;
					}
					break;
				case CommonEnums.SearchElementBy.Tag:
					if (frameworkElement.Tag != null && frameworkElement.Tag.ToString() == string_0)
					{
						flag = true;
					}
					break;
				}
				if (flag)
				{
					val = (T)(object)child;
					break;
				}
				continue;
			}
			val = (T)(object)child;
			break;
		}
		return val;
	}

	public static IEnumerable<T> FindVisualChildren<T>(DependencyObject dependencyObject_0)
	{
		if (dependencyObject_0 == null || dependencyObject_0 == null)
		{
			yield break;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			if (child != null && child is T)
			{
				yield return (T)(object)child;
			}
			foreach (T item in FindVisualChildren<T>(child))
			{
				yield return item;
			}
		}
	}

	[CompilerGenerated]
	private static bool smethod_0(System.Windows.Controls.Control control_0)
	{
		return Validation.GetHasError(control_0);
	}
}
