using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class DimensionUpdateHelper
{
	private class Class1254
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		public string String_0
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		public string String_1
		{
			[CompilerGenerated]
			get
			{
				return string_1;
			}
			[CompilerGenerated]
			set
			{
				string_1 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1255
	{
		public DimensionParameter updatedDimensionParameter;

		public bool _003CGetNewDimensionParameterOnMoveOperation_003Eb__0(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnMoveOperation_003Eb__1(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}

		public bool _003CGetNewDimensionParameterOnMoveOperation_003Eb__2(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnMoveOperation_003Eb__3(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}
	}

	[CompilerGenerated]
	private sealed class Class1256
	{
		public DimensionParameter updatedDimensionParameter;

		public bool _003CGetNewDimensionParameterOnRotateOperation_003Eb__a(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnRotateOperation_003Eb__b(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}

		public bool _003CGetNewDimensionParameterOnRotateOperation_003Eb__c(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnRotateOperation_003Eb__d(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}
	}

	[CompilerGenerated]
	private sealed class Class1257
	{
		public DimensionParameter updatedDimensionParameter;

		public bool _003CGetNewDimensionParameterOnScaleOperation_003Eb__14(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnScaleOperation_003Eb__15(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}

		public bool _003CGetNewDimensionParameterOnScaleOperation_003Eb__16(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool _003CGetNewDimensionParameterOnScaleOperation_003Eb__17(IDrawObject x)
		{
			return x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First();
		}
	}

	[CompilerGenerated]
	private sealed class Class1258
	{
		public DimensionParameter dimensionParameter;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionParameter.AssociatedIDrawObjects.First();
		}
	}

	[CompilerGenerated]
	private sealed class Class1259
	{
		public DimensionParameter dimensionParameter;

		public bool _003CCloneDimensionParameter_003Eb__2a(Class1254 x)
		{
			return x.String_0 == dimensionParameter.Object1.Id;
		}

		public bool _003CCloneDimensionParameter_003Eb__2b(Class1254 x)
		{
			return x.String_0 == dimensionParameter.Object2.Id;
		}

		public bool _003CCloneDimensionParameter_003Eb__2c(Class1254 x)
		{
			return x.String_0 == dimensionParameter.Object1.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1260
	{
		public IDrawObject idrawObject_0;

		public bool method_0(Class1254 class1254_0)
		{
			return class1254_0.String_0 == idrawObject_0.Id;
		}

		public bool method_1(string string_0)
		{
			return string_0 == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1261
	{
		public Class1260 class1260_0;

		public DimensionTool dimensionTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last();
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First();
		}
	}

	[CompilerGenerated]
	private sealed class Class1262
	{
		public string string_0;

		public bool method_0(DimensionTool dimensionTool_0)
		{
			return dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Any((string string_1) => string_1 == string_0);
		}

		public bool method_1(string string_1)
		{
			return string_1 == string_0;
		}

		public bool method_2(string string_1)
		{
			return string_1 == string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1263
	{
		public DimensionParameter dimensionParameter;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == dimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool method_1(Class1254 class1254_0)
		{
			return class1254_0.String_0 == idrawObject_0.Id;
		}

		public bool method_2(Class1254 class1254_0)
		{
			return class1254_0.String_0 == dimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool method_3(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == dimensionParameter.AssociatedIDrawObjects.First();
		}

		public bool method_4(Class1254 class1254_0)
		{
			return class1254_0.String_0 == idrawObject_0.Id;
		}

		public bool method_5(Class1254 class1254_0)
		{
			return class1254_0.String_0 == dimensionParameter.AssociatedIDrawObjects.First();
		}

		public bool method_6(Class1254 class1254_0)
		{
			return class1254_0.String_0 == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class1264
	{
		public DimensionParameter dimensionParameter;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionParameter.AssociatedIDrawObjects.Last();
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == dimensionParameter.AssociatedIDrawObjects.First();
		}
	}

	private static List<Class1254> list_0 = new List<Class1254>();

	public static double AxisForFlip = -1.0;

	private static bool bool_0 = false;

	[CompilerGenerated]
	private static UnitPoint unitPoint_0;

	[CompilerGenerated]
	private static bool bool_1;

	[CompilerGenerated]
	private static UnitPoint unitPoint_1;

	[CompilerGenerated]
	private static double double_0;

	[CompilerGenerated]
	private static UnitPoint unitPoint_2;

	[CompilerGenerated]
	private static double double_1;

	[CompilerGenerated]
	private static double double_2;

	[CompilerGenerated]
	private static bool bool_2;

	[CompilerGenerated]
	private static CommonEnums.eFlipType eFlipType_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	public static UnitPoint OffsetPoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_0;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_0 = value;
		}
	}

	public static bool ApplyNewShapeAssociation
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public static UnitPoint ReferencePoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_1;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_1 = value;
		}
	}

	public static double RotationAngle
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public static UnitPoint OriginPoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_2;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_2 = value;
		}
	}

	public static double XScaleFactor
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public static double YScaleFactor
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public static bool CloneMirrorObjects
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public static CommonEnums.eFlipType FlipType
	{
		[CompilerGenerated]
		get
		{
			return eFlipType_0;
		}
		[CompilerGenerated]
		set
		{
			eFlipType_0 = value;
		}
	}

	public static void UpdateDimensions(WPFCommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_1, CommonEnums.eCommandType eCommandType_0, bool bool_3 = true)
	{
	}

	private static void smethod_0(DimensionTool dimensionTool_0, UnitPoint unitPoint_3)
	{
		dimensionTool_0.Move(unitPoint_3);
	}

	private static DimensionParameter GetNewDimensionParameterOnMoveOperation(DimensionParameter dimensionParameter, List<IDrawObject> selectedObjects, IDrawObject associatedObject)
	{
		DimensionParameter result = null;
		bool flag = false;
		int num = 0;
		DimensionParameter updatedDimensionParameter = CloneDimensionParameter(dimensionParameter);
		switch (updatedDimensionParameter.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.DimensionReferencePoint1 += OffsetPoint;
			}
			else if (updatedDimensionParameter.AssociatedIDrawObjects.Last() == associatedObject.Id)
			{
				num++;
				updatedDimensionParameter.DimensionReferencePoint2 += OffsetPoint;
			}
			if (flag)
			{
				if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last()))
				{
					num++;
					updatedDimensionParameter.DimensionReferencePoint2 += OffsetPoint;
				}
			}
			else if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First()))
			{
				num++;
				updatedDimensionParameter.DimensionReferencePoint1 += OffsetPoint;
			}
			if (num == 2)
			{
				updatedDimensionParameter.DimensionLocationPoint += OffsetPoint;
			}
			result = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		case CommonEnums.DimensionType.Angular:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.Object1.Move(OffsetPoint);
			}
			else if (updatedDimensionParameter.AssociatedIDrawObjects.Last() == associatedObject.Id)
			{
				num++;
				updatedDimensionParameter.Object2.Move(OffsetPoint);
			}
			if (flag)
			{
				if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last()))
				{
					num++;
					updatedDimensionParameter.Object2.Move(OffsetPoint);
				}
			}
			else if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First()))
			{
				num++;
				updatedDimensionParameter.Object1.Move(OffsetPoint);
			}
			if (num == 2)
			{
				updatedDimensionParameter.DimensionLocationPoint += OffsetPoint;
			}
			result = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		case CommonEnums.DimensionType.Diameter:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.Object1.Move(OffsetPoint);
			}
			if (num == 1)
			{
				updatedDimensionParameter.DimensionLocationPoint += OffsetPoint;
			}
			result = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		}
		return result;
	}

	private static DimensionParameter GetNewDimensionParameterOnRotateOperation(DimensionParameter dimensionParameter, List<IDrawObject> selectedObjects, IDrawObject associatedObject)
	{
		List<string> list_ = new List<string>();
		if (ApplyNewShapeAssociation && !(bool_0 ? smethod_8(dimensionParameter, selectedObjects, associatedObject) : smethod_7(dimensionParameter, selectedObjects, associatedObject, ref list_)))
		{
			return null;
		}
		DimensionParameter dimensionParameter2 = null;
		bool flag = false;
		int num = 0;
		DimensionParameter updatedDimensionParameter = CloneDimensionParameter(dimensionParameter);
		switch (updatedDimensionParameter.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.DimensionReferencePoint1 = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionReferencePoint1, ReferencePoint, RotationAngle);
			}
			else if (updatedDimensionParameter.AssociatedIDrawObjects.Last() == associatedObject.Id)
			{
				num++;
				updatedDimensionParameter.DimensionReferencePoint2 = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionReferencePoint2, ReferencePoint, RotationAngle);
			}
			if (flag)
			{
				if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last()))
				{
					num++;
					updatedDimensionParameter.DimensionReferencePoint2 = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionReferencePoint2, ReferencePoint, RotationAngle);
				}
			}
			else if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First()))
			{
				num++;
				updatedDimensionParameter.DimensionReferencePoint1 = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionReferencePoint1, ReferencePoint, RotationAngle);
			}
			if (num == 2)
			{
				updatedDimensionParameter.DimensionLocationPoint = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionLocationPoint, ReferencePoint, RotationAngle);
			}
			dimensionParameter2 = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		case CommonEnums.DimensionType.Angular:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.Object1.RotateShape(RotationAngle, ReferencePoint);
			}
			else if (updatedDimensionParameter.AssociatedIDrawObjects.Last() == associatedObject.Id)
			{
				num++;
				updatedDimensionParameter.Object2.RotateShape(RotationAngle, ReferencePoint);
			}
			if (flag)
			{
				if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.Last()))
				{
					num++;
					updatedDimensionParameter.Object2.RotateShape(RotationAngle, ReferencePoint);
				}
			}
			else if (selectedObjects.Exists((IDrawObject x) => x.Id == updatedDimensionParameter.AssociatedIDrawObjects.First()))
			{
				num++;
				updatedDimensionParameter.Object1.RotateShape(RotationAngle, ReferencePoint);
			}
			if (num == 2)
			{
				updatedDimensionParameter.DimensionLocationPoint = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionLocationPoint, ReferencePoint, RotationAngle);
			}
			dimensionParameter2 = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		case CommonEnums.DimensionType.Diameter:
			if (updatedDimensionParameter.AssociatedIDrawObjects.First() == associatedObject.Id)
			{
				num++;
				flag = true;
				updatedDimensionParameter.Object1.RotateShape(RotationAngle, ReferencePoint);
			}
			if (num == 1)
			{
				updatedDimensionParameter.DimensionLocationPoint = PointHelper.GetRotatedPoint(updatedDimensionParameter.DimensionLocationPoint, ReferencePoint, RotationAngle);
			}
			dimensionParameter2 = GetNewDimensionParameter(updatedDimensionParameter);
			break;
		}
		if (ApplyNewShapeAssociation)
		{
			dimensionParameter2.AssociatedIDrawObjects = list_;
		}
		return dimensionParameter2;
	}

	private static IDrawObject smethod_1(IDrawObject idrawObject_0, UnitPoint unitPoint_3, UnitPoint unitPoint_4, double double_3, double double_4)
	{
		IDrawObject drawObject = null;
		LineTool lineTool = idrawObject_0.Clone() as LineTool;
		lineTool.Move(unitPoint_3);
		UnitPoint scaledPoint = PointHelper.GetScaledPoint(lineTool.LineParam.StartPoint, double_3, double_4);
		UnitPoint scaledPoint2 = PointHelper.GetScaledPoint(lineTool.LineParam.EndPoint, double_3, double_4);
		drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(scaledPoint, scaledPoint2));
		drawObject.Move(unitPoint_4);
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	private static bool smethod_2(DimensionParameter dimensionParameter_0, List<IDrawObject> list_1, IDrawObject idrawObject_0)
	{
		bool result = false;
		if (dimensionParameter_0.AssociatedIDrawObjects.Count > 1)
		{
			if (dimensionParameter_0.AssociatedIDrawObjects.First() == idrawObject_0.Id)
			{
				dimensionParameter_0.AssociatedIDrawObjects.Remove(idrawObject_0.Id);
				if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.Last()))
				{
					result = true;
				}
			}
			else if (dimensionParameter_0.AssociatedIDrawObjects.Last() == idrawObject_0.Id)
			{
				dimensionParameter_0.AssociatedIDrawObjects.Remove(idrawObject_0.Id);
				if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.First()))
				{
					result = true;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	private static DimensionParameter FlipDimensionParameterObjects(DimensionParameter dimensionParameter, double axisForFlip)
	{
		switch (dimensionParameter.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
			dimensionParameter.DimensionReferencePoint1 = smethod_6(axisForFlip, dimensionParameter.DimensionReferencePoint1);
			dimensionParameter.DimensionReferencePoint2 = smethod_6(axisForFlip, dimensionParameter.DimensionReferencePoint2);
			dimensionParameter.DimensionLocationPoint = smethod_6(axisForFlip, dimensionParameter.DimensionLocationPoint);
			break;
		case CommonEnums.DimensionType.Angular:
			smethod_5(axisForFlip, dimensionParameter.Object1);
			smethod_5(axisForFlip, dimensionParameter.Object2);
			dimensionParameter.DimensionLocationPoint = smethod_6(axisForFlip, dimensionParameter.DimensionLocationPoint);
			break;
		case CommonEnums.DimensionType.Diameter:
			smethod_5(axisForFlip, dimensionParameter.Object1);
			dimensionParameter.DimensionLocationPoint = smethod_6(axisForFlip, dimensionParameter.DimensionLocationPoint);
			break;
		}
		return dimensionParameter;
	}

	private static double smethod_3(List<IDrawObject> list_1)
	{
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
		PointF location = boundingRectangle.Location;
		double num = 0.0;
		if (FlipType == CommonEnums.eFlipType.XFlip)
		{
			return LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectangle.Width, location.Y)).X;
		}
		return LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectangle.Height)).Y;
	}

	private static void smethod_4(double double_3, List<IDrawObject> list_1)
	{
		foreach (IDrawObject item in list_1)
		{
			smethod_5(double_3, item);
		}
	}

	private static void smethod_5(double double_3, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is ArcTool)
		{
			UnitPoint[] points = idrawObject_0.ShapeParam.Points;
			UnitPoint[] array = new UnitPoint[points.Length];
			for (int i = 0; i < points.Length; i++)
			{
				UnitPoint unitPoint = default;
				unitPoint = ((FlipType != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[i].X, double_3) : new UnitPoint(double_3, points[i].Y));
				ref UnitPoint reference = ref array[points.Length - i - 1];
				reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
			}
			idrawObject_0.ShapeParam.Points = array;
		}
		else
		{
			UnitPoint[] points2 = idrawObject_0.ShapeParam.Points;
			UnitPoint[] array2 = new UnitPoint[points2.Length];
			for (int j = 0; j < points2.Length; j++)
			{
				UnitPoint unitPoint2 = default;
				unitPoint2 = ((FlipType != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points2[j].X, double_3) : new UnitPoint(double_3, points2[j].Y));
				ref UnitPoint reference2 = ref array2[j];
				reference2 = PointHelper.GetRotatedPoint(points2[j], unitPoint2, 180.0);
			}
			idrawObject_0.ShapeParam.Points = array2;
		}
	}

	private static UnitPoint smethod_6(double double_3, UnitPoint unitPoint_3)
	{
		UnitPoint unitPoint = new UnitPoint(unitPoint_3);
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint unitPoint2 = default;
		return PointHelper.GetRotatedPoint(unitPoint_1: (FlipType != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint.X, double_3) : new UnitPoint(double_3, unitPoint.Y), unitPoint_0: unitPoint, double_0: 180.0);
	}

	private static DimensionParameter GetNewDimensionParameter(DimensionParameter dimensionParameter)
	{
		DimensionParameter result = null;
		switch (dimensionParameter.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
		{
			DimensionParameter dimensionParameter4 = new DimensionParameter(dimensionParameter.DimensionReferencePoint1, dimensionParameter.DimensionReferencePoint2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType);
			dimensionParameter4.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter4;
			break;
		}
		case CommonEnums.DimensionType.Angular:
		{
			DimensionParameter dimensionParameter3 = new DimensionParameter(dimensionParameter.Object1, dimensionParameter.Object2, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType);
			dimensionParameter3.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter3;
			break;
		}
		case CommonEnums.DimensionType.Diameter:
		{
			DimensionParameter dimensionParameter2 = new DimensionParameter(dimensionParameter.Object1, dimensionParameter.DimensionLocationPoint, dimensionParameter.DimensionType);
			dimensionParameter2.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter2;
			break;
		}
		}
		return result;
	}

	private static DimensionParameter CloneDimensionParameter(DimensionParameter dimensionParameter, bool assignIdFromMapping = false)
	{
		DimensionParameter result = null;
		switch (dimensionParameter.DimensionType)
		{
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		case CommonEnums.DimensionType.Align:
		{
			DimensionParameter dimensionParameter4 = new DimensionParameter(new UnitPoint(dimensionParameter.DimensionReferencePoint1), new UnitPoint(dimensionParameter.DimensionReferencePoint2), new UnitPoint(dimensionParameter.DimensionLocationPoint), dimensionParameter.DimensionType);
			dimensionParameter4.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter4;
			break;
		}
		case CommonEnums.DimensionType.Angular:
		{
			IDrawObject drawObject = dimensionParameter.Object1.Clone();
			if (assignIdFromMapping)
			{
				Class1254 class2 = list_0.Where((Class1254 x) => x.String_0 == dimensionParameter.Object1.Id).FirstOrDefault();
				drawObject.Id = ((class2 != null) ? class2.String_1 : drawObject.Id);
			}
			else
			{
				drawObject.Id = dimensionParameter.Object1.Id;
			}
			IDrawObject drawObject2 = dimensionParameter.Object2.Clone();
			if (assignIdFromMapping)
			{
				Class1254 class3 = list_0.Where((Class1254 x) => x.String_0 == dimensionParameter.Object2.Id).FirstOrDefault();
				drawObject2.Id = ((class3 != null) ? class3.String_1 : drawObject2.Id);
			}
			else
			{
				drawObject2.Id = dimensionParameter.Object2.Id;
			}
			DimensionParameter dimensionParameter3 = new DimensionParameter(drawObject, drawObject2, new UnitPoint(dimensionParameter.DimensionLocationPoint), dimensionParameter.DimensionType);
			dimensionParameter3.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter3;
			break;
		}
		case CommonEnums.DimensionType.Diameter:
		{
			IDrawObject drawObject = dimensionParameter.Object1.Clone();
			if (assignIdFromMapping)
			{
				Class1254 @class = list_0.Where((Class1254 x) => x.String_0 == dimensionParameter.Object1.Id).FirstOrDefault();
				drawObject.Id = ((@class != null) ? @class.String_1 : drawObject.Id);
			}
			else
			{
				drawObject.Id = dimensionParameter.Object1.Id;
			}
			DimensionParameter dimensionParameter2 = new DimensionParameter(drawObject, new UnitPoint(dimensionParameter.DimensionLocationPoint), dimensionParameter.DimensionType);
			dimensionParameter2.AssociatedIDrawObjects = dimensionParameter.AssociatedIDrawObjects;
			result = dimensionParameter2;
			break;
		}
		}
		return result;
	}

	[Obsolete("Not in use now", true)]
	public static void MapOriginalCloneObject(WPFCommonCanvas wpfcommonCanvas_0, List<IDrawObject> list_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (list_1.Count == 0)
		{
			return;
		}
		Class1254 @class = list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == idrawObject_0.Id).FirstOrDefault();
		if (@class != null)
		{
			@class.String_1 = idrawObject_1.Id;
			return;
		}
		List<DimensionTool> list = wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.Where((IDrawObject drawObject) => drawObject.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>().ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (DimensionTool dimensionTool_0 in list)
		{
			if (!dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Exists((string string_0) => string_0 == idrawObject_0.Id))
			{
				continue;
			}
			if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Count > 1)
			{
				if (dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First() == idrawObject_0.Id)
				{
					if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last()))
					{
						Class1254 class2 = new Class1254();
						class2.String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Last();
						class2.String_1 = string.Empty;
						Class1254 item = class2;
						list_0.Add(item);
					}
				}
				else if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First()))
				{
					Class1254 class3 = new Class1254();
					class3.String_0 = dimensionTool_0.DimensionParam.AssociatedIDrawObjects.First();
					class3.String_1 = string.Empty;
					Class1254 item2 = class3;
					list_0.Add(item2);
				}
			}
			else
			{
				Class1254 class4 = new Class1254();
				class4.String_0 = idrawObject_0.Id;
				class4.String_1 = idrawObject_1.Id;
				Class1254 item3 = class4;
				list_0.Add(item3);
			}
		}
	}

	public static void MapOriginalCloneObject(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		Class1254 @class = new Class1254();
		@class.String_0 = idrawObject_0.Id;
		@class.String_1 = idrawObject_1.Id;
		Class1254 item = @class;
		list_0.Add(item);
	}

	public static void MapOriginalCloneObject(List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			Class1254 @class = new Class1254();
			@class.String_0 = list_1[i].Id;
			@class.String_1 = list_2[i].Id;
			Class1254 item = @class;
			list_0.Add(item);
		}
	}

	public static void UpdateCloneObjectsInMapping(List<IDrawObject> list_1)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			list_0[i].String_1 = list_1[i].Id;
		}
	}

	public static void UpdateAssociatedDrawingObjectIds(DataModel dataModel_0, List<IDrawObject> list_1)
	{
		if (list_1 == null || list_1.Count == 0 || list_0.Count == 0)
		{
			return;
		}
		List<DimensionTool> list = dataModel_0.InactiveLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).Cast<DimensionTool>().ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int num = 0; num < list_0.Count; num++)
		{
			string string_0 = list_0[num].String_1;
			string id = list_1[num].Id;
			List<DimensionTool> list2 = list.Where((DimensionTool dimensionTool_0) => dimensionTool_0.DimensionParam.AssociatedIDrawObjects.Any((string text) => text == string_0)).ToList();
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				DimensionTool dimensionTool = list2[num2];
				if (dimensionTool != null && dimensionTool.DimensionParam.AssociatedIDrawObjects.Exists((string text) => text == string_0))
				{
					dimensionTool.DimensionParam.AssociatedIDrawObjects.Remove(string_0);
					dimensionTool.DimensionParam.AssociatedIDrawObjects.Add(id);
				}
			}
		}
	}

	public static void ClearOriginalCloneObjectMapping()
	{
		list_0.Clear();
	}

	private static bool smethod_7(DimensionParameter dimensionParameter_0, List<IDrawObject> list_1, IDrawObject idrawObject_0, ref List<string> list_2)
	{
		bool result = false;
		if (dimensionParameter_0.AssociatedIDrawObjects.Count > 1)
		{
			if (dimensionParameter_0.AssociatedIDrawObjects.First() == idrawObject_0.Id)
			{
				if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.Last()))
				{
					result = true;
					list_2.Add(list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == idrawObject_0.Id).FirstOrDefault().String_1);
					list_2.Add(list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == dimensionParameter_0.AssociatedIDrawObjects.Last()).FirstOrDefault().String_1);
				}
			}
			else if (dimensionParameter_0.AssociatedIDrawObjects.Last() == idrawObject_0.Id && list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.First()))
			{
				result = true;
				list_2.Add(list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == idrawObject_0.Id).FirstOrDefault().String_1);
				list_2.Add(list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == dimensionParameter_0.AssociatedIDrawObjects.First()).FirstOrDefault().String_1);
			}
		}
		else
		{
			result = true;
			Class1254 @class = list_0.Where((Class1254 class1254_0) => class1254_0.String_0 == idrawObject_0.Id).FirstOrDefault();
			if (@class != null)
			{
				list_2.Add(@class.String_1);
			}
		}
		return result;
	}

	private static bool smethod_8(DimensionParameter dimensionParameter_0, List<IDrawObject> list_1, IDrawObject idrawObject_0)
	{
		bool result = false;
		if (dimensionParameter_0.AssociatedIDrawObjects.Count > 1)
		{
			if (dimensionParameter_0.AssociatedIDrawObjects.First() == idrawObject_0.Id)
			{
				if (list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.Last()))
				{
					result = true;
				}
			}
			else if (dimensionParameter_0.AssociatedIDrawObjects.Last() == idrawObject_0.Id && list_1.Exists((IDrawObject drawObject) => drawObject.Id == dimensionParameter_0.AssociatedIDrawObjects.First()))
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public static List<IDrawObject> GetIDrawObjectsFromCamShape(List<IDrawObject> list_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_1.ToList())
		{
			if (!(item is CAMShapeTool))
			{
				continue;
			}
			CAMShapeTool cAMShapeTool = item as CAMShapeTool;
			foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
			{
				list.Add(drawingObject);
			}
			foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
			{
				foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
				{
					list.Add(drawingObject2);
				}
			}
		}
		return list;
	}

	public static bool IsAnyDimensionExistOnCanvas(WPFCommonCanvas wpfcommonCanvas_0)
	{
		return wpfcommonCanvas_0.DataModel.InactiveLayer.Objects.Count() > 0;
	}

	public static bool IsAnyDimensionExistOnCanvas(ICanvasLayer icanvasLayer_0)
	{
		return icanvasLayer_0.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).Count() > 0;
	}

	[CompilerGenerated]
	private static bool smethod_9(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_11(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
	}
}
