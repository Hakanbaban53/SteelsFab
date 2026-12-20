using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CommonResources
{
    [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
    [DebuggerNonUserCode]
    [CompilerGenerated]
    public class Property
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
                    ResourceManager resourceManager = SteelsCAM.Localization.LocalizedText.ForSection("Properties");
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

        public static string Accuracy => ResourceManager.GetString("Accuracy", cultureInfo_0);

        public static string Angle => ResourceManager.GetString("Angle", cultureInfo_0);

        public static string Angle_of_Ellipse => ResourceManager.GetString("Angle_of_Ellipse", cultureInfo_0);

        public static string Arc => ResourceManager.GetString("Arc", cultureInfo_0);

        public static string ArcCenter => ResourceManager.GetString("ArcCenter", cultureInfo_0);

        public static string Bottom => ResourceManager.GetString("Bottom", cultureInfo_0);

        public static string Center_Of_Arc => ResourceManager.GetString("Center_Of_Arc", cultureInfo_0);

        public static string Center_Point_of_Circle => ResourceManager.GetString("Center_Point_of_Circle", cultureInfo_0);

        public static string Center_Point_of_Ellipse => ResourceManager.GetString("Center_Point_of_Ellipse", cultureInfo_0);

        public static string Center_Point_of_Polygon => ResourceManager.GetString("Center_Point_of_Polygon", cultureInfo_0);

        public static string CenterPoint => ResourceManager.GetString("CenterPoint", cultureInfo_0);

        public static string Chamfer_Description => ResourceManager.GetString("Chamfer_Description", cultureInfo_0);

        public static string Circle => ResourceManager.GetString("Circle", cultureInfo_0);

        public static string ClockWise => ResourceManager.GetString("ClockWise", cultureInfo_0);

        public static string CONNECT_WIDTH => ResourceManager.GetString("CONNECT_WIDTH", cultureInfo_0);

        public static string CONNECTION_LINE_WIDTH => ResourceManager.GetString("CONNECTION_LINE_WIDTH", cultureInfo_0);

        public static string ControlPoint => ResourceManager.GetString("ControlPoint", cultureInfo_0);

        public static string COORDINATES => ResourceManager.GetString("COORDINATES", cultureInfo_0);

        public static string CorrectionTolerance => ResourceManager.GetString("CorrectionTolerance", cultureInfo_0);

        public static string CURRENT_DESIRED_DIMENSIONS => ResourceManager.GetString("CURRENT_DESIRED_DIMENSIONS", cultureInfo_0);

        public static string CURRENT_DIMENSION => ResourceManager.GetString("CURRENT_DIMENSION", cultureInfo_0);

        public static string Degree => ResourceManager.GetString("Degree", cultureInfo_0);

        public static string degree_for_rotation => ResourceManager.GetString("degree_for_rotation", cultureInfo_0);

        public static string DeleteGroup => ResourceManager.GetString("DeleteGroup", cultureInfo_0);

        public static string DeleteGroup1 => ResourceManager.GetString("DeleteGroup1", cultureInfo_0);

        public static string DESIRED_DIMENSION => ResourceManager.GetString("DESIRED_DIMENSION", cultureInfo_0);

        public static string Diameter => ResourceManager.GetString("Diameter", cultureInfo_0);

        public static string Direction => ResourceManager.GetString("Direction", cultureInfo_0);

        public static string Dist_Chamfer_X => ResourceManager.GetString("Dist_Chamfer_X", cultureInfo_0);

        public static string Dist_Chamfer_Y => ResourceManager.GetString("Dist_Chamfer_Y", cultureInfo_0);

        public static string Dist_Step_X => ResourceManager.GetString("Dist_Step_X", cultureInfo_0);

        public static string Dist_Step_Y => ResourceManager.GetString("Dist_Step_Y", cultureInfo_0);

        public static string Distance_Between => ResourceManager.GetString("Distance_Between", cultureInfo_0);

        public static string DoPartialOffset => ResourceManager.GetString("DoPartialOffset", cultureInfo_0);

        public static string EditQuantity => ResourceManager.GetString("EditQuantity", cultureInfo_0);

        public static string Ellipse => ResourceManager.GetString("Ellipse", cultureInfo_0);

        public static string End_Point_of_Line => ResourceManager.GetString("End_Point_of_Line", cultureInfo_0);

        public static string End_Point_of_Rectangle => ResourceManager.GetString("End_Point_of_Rectangle", cultureInfo_0);

        public static string EndAngle => ResourceManager.GetString("EndAngle", cultureInfo_0);

        public static string EndPoint => ResourceManager.GetString("EndPoint", cultureInfo_0);

        public static string ENTER_BOTTOM_MARGIN => ResourceManager.GetString("ENTER_BOTTOM_MARGIN", cultureInfo_0);

        public static string ENTER_CHAMFER_LENGTH_IN_XY => ResourceManager.GetString("ENTER_CHAMFER_LENGTH_IN_XY", cultureInfo_0);

        public static string Enter_Distance_For_First_Line => ResourceManager.GetString("Enter_Distance_For_First_Line", cultureInfo_0);

        public static string Enter_Distance_For_Second_Line => ResourceManager.GetString("Enter_Distance_For_Second_Line", cultureInfo_0);

        public static string ENTER_LEFT_MARGIN => ResourceManager.GetString("ENTER_LEFT_MARGIN", cultureInfo_0);

        public static string ENTER_NEW_SHEET_SIZE => ResourceManager.GetString("ENTER_NEW_SHEET_SIZE", cultureInfo_0);

        public static string ENTER_QUNATITY => ResourceManager.GetString("ENTER_QUNATITY", cultureInfo_0);

        public static string ENTER_RIGHT_MARGIN => ResourceManager.GetString("ENTER_RIGHT_MARGIN", cultureInfo_0);

        public static string ENTER_ROTATION_ANGLE => ResourceManager.GetString("ENTER_ROTATION_ANGLE", cultureInfo_0);

        public static string ENTER_SHEET_FILENAME => ResourceManager.GetString("ENTER_SHEET_FILENAME", cultureInfo_0);

        public static string ENTER_SHEET_SIZE => ResourceManager.GetString("ENTER_SHEET_SIZE", cultureInfo_0);

        public static string ENTER_STEP_LINE_LENGTH => ResourceManager.GetString("ENTER_STEP_LINE_LENGTH", cultureInfo_0);

        public static string ENTER_THE_SIZE_OF_THE_ELLIPSE => ResourceManager.GetString("ENTER_THE_SIZE_OF_THE_ELLIPSE", cultureInfo_0);

        public static string ENTER_TOP_MARGIN => ResourceManager.GetString("ENTER_TOP_MARGIN", cultureInfo_0);

        public static string EnterText => ResourceManager.GetString("EnterText", cultureInfo_0);

        public static string Exclude => ResourceManager.GetString("Exclude", cultureInfo_0);

        public static string Expand_to_see_Line_Points => ResourceManager.GetString("Expand_to_see_Line_Points", cultureInfo_0);

        public static string Fill_Parts_With_Color => ResourceManager.GetString("Fill_Parts_With_Color", cultureInfo_0);

        public static string First_Distance => ResourceManager.GetString("First_Distance", cultureInfo_0);

        public static string FirstPoint => ResourceManager.GetString("FirstPoint", cultureInfo_0);

        public static string FitInside => ResourceManager.GetString("FitInside", cultureInfo_0);

        public static string FOLDER_NAME => ResourceManager.GetString("FOLDER_NAME", cultureInfo_0);

        public static string FontSize => ResourceManager.GetString("FontSize", cultureInfo_0);

        public static string FontStyle => ResourceManager.GetString("FontStyle", cultureInfo_0);

        public static string For_Arc_Circle_Polygon_minimum_value_X_Y => ResourceManager.GetString("For_Arc_Circle_Polygon_minimum_value_X_Y", cultureInfo_0);

        public static string HasEmptyPoint => ResourceManager.GetString("HasEmptyPoint", cultureInfo_0);

        public static string Height => ResourceManager.GetString("Height", cultureInfo_0);

        public static string ImportDxf => ResourceManager.GetString("ImportDxf", cultureInfo_0);

        public static string inside_or_outside_offset => ResourceManager.GetString("inside_or_outside_offset", cultureInfo_0);

        public static string Is_Default_Value => ResourceManager.GetString("Is_Default_Value", cultureInfo_0);

        public static string Is_Default_Value_Description => ResourceManager.GetString("Is_Default_Value_Description", cultureInfo_0);

        public static string IsLeadIn => ResourceManager.GetString("IsLeadIn", cultureInfo_0);

        public static string KeepOriginalShape => ResourceManager.GetString("KeepOriginalShape", cultureInfo_0);

        public static string LeadPointOnShape => ResourceManager.GetString("LeadPointOnShape", cultureInfo_0);

        public static string Left => ResourceManager.GetString("Left", cultureInfo_0);

        public static string Length => ResourceManager.GetString("Length", cultureInfo_0);

        public static string Line => ResourceManager.GetString("Line", cultureInfo_0);

        public static string Margin => ResourceManager.GetString("Margin", cultureInfo_0);

        public static string Note => ResourceManager.GetString("Note", cultureInfo_0);

        public static string Number_Of_Vertex => ResourceManager.GetString("Number_Of_Vertex", cultureInfo_0);

        public static string NumberOfVertex => ResourceManager.GetString("NumberOfVertex", cultureInfo_0);

        public static string Offset_By => ResourceManager.GetString("Offset_By", cultureInfo_0);

        public static string OffsetBy => ResourceManager.GetString("OffsetBy", cultureInfo_0);

        public static string OffsetInside => ResourceManager.GetString("OffsetInside", cultureInfo_0);

        public static string OtherLeadPoint => ResourceManager.GetString("OtherLeadPoint", cultureInfo_0);

        public static string Points => ResourceManager.GetString("Points", cultureInfo_0);

        public static string Points_of_Polyline => ResourceManager.GetString("Points_of_Polyline", cultureInfo_0);

        public static string Polygon => ResourceManager.GetString("Polygon", cultureInfo_0);

        public static string PolygonSides => ResourceManager.GetString("PolygonSides", cultureInfo_0);

        public static string Polyline => ResourceManager.GetString("Polyline", cultureInfo_0);

        public static string PolylinePoints => ResourceManager.GetString("PolylinePoints", cultureInfo_0);

        public static string Quantity => ResourceManager.GetString("Quantity", cultureInfo_0);

        public static string Radius => ResourceManager.GetString("Radius", cultureInfo_0);

        public static string Radius_of_Arc => ResourceManager.GetString("Radius_of_Arc", cultureInfo_0);

        public static string Radius_of_Circle => ResourceManager.GetString("Radius_of_Circle", cultureInfo_0);

        public static string Radius_of_Polygon => ResourceManager.GetString("Radius_of_Polygon", cultureInfo_0);

        public static string Radius_RoundCorner => ResourceManager.GetString("Radius_RoundCorner", cultureInfo_0);

        public static string Rectangle => ResourceManager.GetString("Rectangle", cultureInfo_0);

        public static string ReferencePoint => ResourceManager.GetString("ReferencePoint", cultureInfo_0);

        public static string Right => ResourceManager.GetString("Right", cultureInfo_0);

        public static string Rotation => ResourceManager.GetString("Rotation", cultureInfo_0);

        public static string SAVE_ALL_FILES => ResourceManager.GetString("SAVE_ALL_FILES", cultureInfo_0);

        public static string SCALE => ResourceManager.GetString("SCALE", cultureInfo_0);

        public static string SCALE_VALUE => ResourceManager.GetString("SCALE_VALUE", cultureInfo_0);

        public static string Scalling => ResourceManager.GetString("Scalling", cultureInfo_0);

        public static string Second_Distance => ResourceManager.GetString("Second_Distance", cultureInfo_0);

        public static string SELECT_TEXT_FONT_SETTINGS => ResourceManager.GetString("SELECT_TEXT_FONT_SETTINGS", cultureInfo_0);

        public static string SHEET_CODE => ResourceManager.GetString("SHEET_CODE", cultureInfo_0);

        public static string SHEET_NAME => ResourceManager.GetString("SHEET_NAME", cultureInfo_0);

        public static string should_do_partial_offset => ResourceManager.GetString("should_do_partial_offset", cultureInfo_0);

        public static string should_keep_original_shape_or_replace => ResourceManager.GetString("should_keep_original_shape_or_replace", cultureInfo_0);

        public static string Show_Part_Id => ResourceManager.GetString("Show_Part_Id", cultureInfo_0);

        public static string Show_Toolpath => ResourceManager.GetString("Show_Toolpath", cultureInfo_0);

        public static string Sides => ResourceManager.GetString("Sides", cultureInfo_0);

        public static string Sides_of_Polygon => ResourceManager.GetString("Sides_of_Polygon", cultureInfo_0);

        public static string Size => ResourceManager.GetString("Size", cultureInfo_0);

        public static string SLANT => ResourceManager.GetString("SLANT", cultureInfo_0);

        public static string Specify_Accuracy_value => ResourceManager.GetString("Specify_Accuracy_value", cultureInfo_0);

        public static string Specify_Offset_value => ResourceManager.GetString("Specify_Offset_value", cultureInfo_0);

        public static string Specify_sides_for_polygon => ResourceManager.GetString("Specify_sides_for_polygon", cultureInfo_0);

        public static string Specify_Text_To_Display => ResourceManager.GetString("Specify_Text_To_Display", cultureInfo_0);

        public static string Specify_X_factor_for_scalling => ResourceManager.GetString("Specify_X_factor_for_scalling", cultureInfo_0);

        public static string Specify_Y_factor_for_scalling => ResourceManager.GetString("Specify_Y_factor_for_scalling", cultureInfo_0);

        public static string Start_Point_of_Line => ResourceManager.GetString("Start_Point_of_Line", cultureInfo_0);

        public static string Start_Point_of_Rectangle => ResourceManager.GetString("Start_Point_of_Rectangle", cultureInfo_0);

        public static string StartAngle => ResourceManager.GetString("StartAngle", cultureInfo_0);

        public static string StartPoint => ResourceManager.GetString("StartPoint", cultureInfo_0);

        public static string Stepline_Description => ResourceManager.GetString("Stepline_Description", cultureInfo_0);

        public static string STEPLINE_X_AXIS => ResourceManager.GetString("STEPLINE_X_AXIS", cultureInfo_0);

        public static string STEPLINE_Y_AXIS => ResourceManager.GetString("STEPLINE_Y_AXIS", cultureInfo_0);

        public static string STOCK_MANAGEMENT => ResourceManager.GetString("STOCK_MANAGEMENT", cultureInfo_0);

        public static string SweepAngle => ResourceManager.GetString("SweepAngle", cultureInfo_0);

        public static string Text => ResourceManager.GetString("Text", cultureInfo_0);

        public static string TEXT_ANGLE => ResourceManager.GetString("TEXT_ANGLE", cultureInfo_0);

        public static string TEXT_FONT => ResourceManager.GetString("TEXT_FONT", cultureInfo_0);

        public static string TEXT_HEIGHT => ResourceManager.GetString("TEXT_HEIGHT", cultureInfo_0);

        public static string TEXT_SIZE => ResourceManager.GetString("TEXT_SIZE", cultureInfo_0);

        public static string TEXT_STYLE => ResourceManager.GetString("TEXT_STYLE", cultureInfo_0);

        public static string TEXT_WIDTH => ResourceManager.GetString("TEXT_WIDTH", cultureInfo_0);

        public static string TextFont => ResourceManager.GetString("TextFont", cultureInfo_0);

        public static string Tolerance => ResourceManager.GetString("Tolerance", cultureInfo_0);

        public static string ToleranceDescription => ResourceManager.GetString("ToleranceDescription", cultureInfo_0);

        public static string Top => ResourceManager.GetString("Top", cultureInfo_0);

        public static string Ungroup_all_the_groups => ResourceManager.GetString("Ungroup_all_the_groups", cultureInfo_0);

        public static string Ungroup_selected_group => ResourceManager.GetString("Ungroup_selected_group", cultureInfo_0);

        public static string Ungroup_selected_Shape => ResourceManager.GetString("Ungroup_selected_Shape", cultureInfo_0);

        public static string UNITS => ResourceManager.GetString("UNITS", cultureInfo_0);

        public static string USER_DATA => ResourceManager.GetString("USER_DATA", cultureInfo_0);

        public static string Width => ResourceManager.GetString("Width", cultureInfo_0);

        public static string X_Axis => ResourceManager.GetString("X_Axis", cultureInfo_0);

        public static string X_point_of_line => ResourceManager.GetString("X_point_of_line", cultureInfo_0);

        public static string X_point_of_line_with_full_precision_value => ResourceManager.GetString("X_point_of_line_with_full_precision_value", cultureInfo_0);

        public static string X_Radius_of_Ellipse => ResourceManager.GetString("X_Radius_of_Ellipse", cultureInfo_0);

        public static string XRadius => ResourceManager.GetString("XRadius", cultureInfo_0);

        public static string XScallingFactor => ResourceManager.GetString("XScallingFactor", cultureInfo_0);

        public static string XWhole => ResourceManager.GetString("XWhole", cultureInfo_0);

        public static string Y_Axis => ResourceManager.GetString("Y_Axis", cultureInfo_0);

        public static string Y_point_of_line => ResourceManager.GetString("Y_point_of_line", cultureInfo_0);

        public static string Y_point_of_line_with_full_precision_value => ResourceManager.GetString("Y_point_of_line_with_full_precision_value", cultureInfo_0);

        public static string Y_Radius_of_Ellipse => ResourceManager.GetString("Y_Radius_of_Ellipse", cultureInfo_0);

        public static string YRadius => ResourceManager.GetString("YRadius", cultureInfo_0);

        public static string YScallingFactor => ResourceManager.GetString("YScallingFactor", cultureInfo_0);

        public static string YWhole => ResourceManager.GetString("YWhole", cultureInfo_0);

        internal Property()
        {
        }
    }
}
