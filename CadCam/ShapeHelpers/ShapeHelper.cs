using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ExceptionHandling;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.ShapeHelpers;

public partial class ShapeHelper
{
	public class VertexConnection
	{
		public enum ConnectionType
		{
			StartStart,
			StartEnd,
			EndStart,
			EndEnd
		}

		[CompilerGenerated]
		private ConnectionType connectionType_0;

		[CompilerGenerated]
		private double double_0;

		public ConnectionType Type
		{
			[CompilerGenerated]
			get
			{
				return connectionType_0;
			}
			[CompilerGenerated]
			set
			{
				connectionType_0 = value;
			}
		}

		public double Distance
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
	}

	public class VertexConnection2
	{
		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private double double_0;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		public double Distance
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
	}

	[CompilerGenerated]
	private sealed class Class2143
	{
		public List<VertexConnection> list_0;

		private static Func<VertexConnection, double> func_0;

		public bool method_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2144
	{
		public List<VertexConnection> list_0;

		private static Func<VertexConnection, double> func_0;

		public bool method_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2145
	{
		public List<VertexConnection> list_0;

		private static Func<VertexConnection, double> func_0;

		public bool method_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2146
	{
		public List<VertexConnection> list_0;

		private static Func<VertexConnection, double> func_0;

		public bool method_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2147
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_4(List<IDrawObject> list_2)
		{
			list_1.AddRange(list_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class2148
	{
		public List<IDrawObject> list_0;

		public CloseShapeTool closeShapeTool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_4(List<IDrawObject> list_1)
		{
			closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2149
	{
		public IDrawObject idrawObject_0;

		public void method_0(IDrawObject idrawObject_1)
		{
			idrawObject_1.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
			idrawObject_1.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
			idrawObject_1.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
			idrawObject_1.OperationMode = idrawObject_0.OperationMode;
			idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		}

		public void method_1(IDrawObject idrawObject_1)
		{
			idrawObject_1.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
			idrawObject_1.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
			idrawObject_1.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
			idrawObject_1.OperationMode = idrawObject_0.OperationMode;
			idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		}

		public void method_2(IDrawObject idrawObject_1)
		{
			idrawObject_1.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
			idrawObject_1.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
			idrawObject_1.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
			idrawObject_1.OperationMode = idrawObject_0.OperationMode;
			idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
		}
	}

	[CompilerGenerated]
	private sealed class Class2150
	{
		public IDrawObject idrawObject_0;

		public void method_0(IDrawObject idrawObject_1)
		{
			idrawObject_1.SetProperties(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_1)
		{
			idrawObject_1.SetProperties(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_1)
		{
			idrawObject_1.SetProperties(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2151
	{
		private sealed class Class2152
		{
			public Class2151 class2151_0;

			public IDrawObject idrawObject_0;

			public bool method_0(CommonEnums.eOperationMode eOperationMode_0)
			{
				return idrawObject_0.OperationMode.Mode != eOperationMode_0;
			}
		}

		public List<CommonEnums.eOperationMode> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Any((CommonEnums.eOperationMode eOperationMode_0) => idrawObject_0.OperationMode.Mode != eOperationMode_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2153
	{
		private sealed class Class2154
		{
			public Class2153 class2153_0;

			public IDrawObject idrawObject_0;

			public bool method_0(CommonEnums.eOperationMode eOperationMode_0)
			{
				return idrawObject_0.OperationMode.Mode != eOperationMode_0;
			}
		}

		public List<CommonEnums.eOperationMode> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Any((CommonEnums.eOperationMode eOperationMode_0) => idrawObject_0.OperationMode.Mode != eOperationMode_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2155
	{
		public bool bool_0;

		public UnitPoint[] method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPolylinePoints(bool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2156
	{
		public PathGeometry pathGeometry_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			pathGeometry_0.AddGeometry(closeShapeTool_0.CloseShapeGeometry);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			PathFigure iDrawPathFigure = GetIDrawPathFigure(idrawObject_0);
			iDrawPathFigure.IsClosed = false;
			iDrawPathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(iDrawPathFigure);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		}

		public void method_3(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		}
	}

	[CompilerGenerated]
	private sealed class Class2157
	{
		public PathGeometry pathGeometry_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			pathGeometry_0.Figures.Add(GetCloseShapePathFigure(closeShapeTool_0));
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		}
	}

	[CompilerGenerated]
	private sealed class Class2158
	{
		public PathGeometry pathGeometry_0;

		public PathGeometry pathGeometry_1;

		public PathGeometry pathGeometry_2;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			pathGeometry_0.Figures.Add(GetCloseShapePathFigure(closeShapeTool_0));
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_1.Figures.Add(closeShapePathFigure);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_2.Figures.Add(closeShapePathFigure);
		}
	}

	[CompilerGenerated]
	private sealed class Class2159
	{
		public StreamGeometryContext streamGeometryContext_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			smethod_25(streamGeometryContext_0, new List<IDrawObject> { idrawObject_0 }, bool_0: false, bool_1: false);
		}
	}

	[CompilerGenerated]
	private sealed class Class2160
	{
		public List<IDrawObject> list_0;

		public void method_0(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2161
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private static class Class2162
	{
		public static CallSite<Action<CallSite, Type, object, object, CommonEnums.eDrawingColorType>> callSite_0;

		public static CallSite<Func<CallSite, object, object>> callSite_1;

		public static CallSite<Func<CallSite, object, object>> callSite_2;

		public static CallSite<Func<CallSite, object, object>> callSite_3;

		public static CallSite<Func<CallSite, object, object>> callSite_4;

		public static CallSite<Action<CallSite, Type, object, object, object, object, object, CommonEnums.eDrawingColorType>> callSite_5;

		public static CallSite<Func<CallSite, object, object>> callSite_6;

		public static CallSite<Func<CallSite, object, object>> callSite_7;

		public static CallSite<Func<CallSite, object, object>> callSite_8;

		public static CallSite<Func<CallSite, object, object>> callSite_9;

		public static CallSite<Func<CallSite, object, object>> callSite_10;

		public static CallSite<Func<CallSite, object, object>> callSite_11;

		public static CallSite<Func<CallSite, object, object>> callSite_12;

		public static CallSite<Action<CallSite, Type, object, object, object, object, object, CommonEnums.eDrawingColorType>> callSite_13;

		public static CallSite<Func<CallSite, object, object>> callSite_14;

		public static CallSite<Func<CallSite, object, object>> callSite_15;

		public static CallSite<Func<CallSite, object, object>> callSite_16;

		public static CallSite<Func<CallSite, object, object>> callSite_17;

		public static CallSite<Func<CallSite, object, object>> callSite_18;

		public static CallSite<Func<CallSite, object, object>> callSite_19;

		public static CallSite<Func<CallSite, object, object>> callSite_20;

		public static CallSite<Action<CallSite, Type, object, object, CommonEnums.eDrawingColorType>> callSite_21;

		public static CallSite<Func<CallSite, object, object>> callSite_22;

		public static CallSite<Func<CallSite, object, object>> callSite_23;

		public static CallSite<Func<CallSite, object, object>> callSite_24;

		public static CallSite<Action<CallSite, Type, object, object, object, object, object, CommonEnums.eDrawingColorType>> callSite_25;

		public static CallSite<Func<CallSite, object, object>> callSite_26;

		public static CallSite<Func<CallSite, object, object>> callSite_27;

		public static CallSite<Func<CallSite, object, object>> callSite_28;

		public static CallSite<Func<CallSite, object, object>> callSite_29;

		public static CallSite<Func<CallSite, object, object>> callSite_30;

		public static CallSite<Func<CallSite, object, object>> callSite_31;

		public static CallSite<Func<CallSite, object, object>> callSite_32;

		public static CallSite<Func<CallSite, object, object>> callSite_33;

		public static CallSite<Func<CallSite, object, object>> callSite_34;
	}

	[CompilerGenerated]
	private sealed class Class2163
	{
		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == list_0.First().Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2164
	{
		public Class2163 class2163_0;

		public IDrawObject idrawObject_0;

		public bool method_0(KeyValuePair<string, string> keyValuePair_0)
		{
			return keyValuePair_0.Value == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2165
	{
		public Class2164 class2164_0;

		public Class2163 class2163_0;

		public KeyValuePair<string, string> keyValuePair_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id == keyValuePair_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class Class2166
	{
		public Class2163 class2163_0;

		public IDrawObject idrawObject_0;

		public KeyValuePair<string, string> keyValuePair_0;

		public bool method_0(KeyValuePair<string, string> keyValuePair_1)
		{
			return keyValuePair_1.Value == idrawObject_0.Id;
		}

		public bool method_1(IDrawObject idrawObject_1)
		{
			return idrawObject_1 == idrawObject_0;
		}

		public bool method_2(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == keyValuePair_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class Class2167
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}

		public void method_4(List<IDrawObject> list_2)
		{
			list_1.AddRange(list_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class2168
	{
		public StartPointEndPointPair[] startPointEndPointPair_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0, ParallelLoopState parallelLoopState_0)
		{
			startPointEndPointPair_0[int_0] = GetStartPointEndPointPair(list_0[int_0]);
		}
	}

	[CompilerGenerated]
	private sealed class Class2169
	{
		public List<PointOfShape> list_0;

		public UnitPoint unitPoint_0;

		public CommonEnums.eShapePoints eShapePoints_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) != 0.0)
			{
				smethod_41(list_0, idrawObject_0);
			}
		}

		public bool method_1(PointOfShape pointOfShape_0)
		{
			if (pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0) && pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
			{
				return pointOfShape_0.WhichPoint == CommonEnums.eShapePoints.End;
			}
			return false;
		}

		public bool method_2(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0);
		}

		public void method_3(PointOfShape pointOfShape_0)
		{
			list_0.Remove(pointOfShape_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2170
	{
		public Class2169 class2169_0;

		public List<VertexConnection2> points;

		private static Func<VertexConnection2, double> func_0;

		public bool method_0(VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance == points.Min((VertexConnection2 vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2171
	{
		public Class2169 class2169_0;

		public IDrawObject idrawObject_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject == idrawObject_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2172
	{
		public Class2171 class2171_0;

		public Class2169 class2169_0;

		public List<PointOfShape> list_0;

		public PointOfShape pointOfShape_0;

		public UnitPoint unitPoint_0;

		public List<PointOfShape> list_1;

		public PointOfShape pointOfShape_1;

		public UnitPoint unitPoint_1;

		public bool method_0(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.DrawObject == pointOfShape_0.DrawObject;
		}

		public bool method_1(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.PointOfObject.IsConnected(unitPoint_0, class2169_0.double_0);
		}

		public void method_2(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public void method_3(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public void method_4(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public bool method_5(PointOfShape pointOfShape_2)
		{
			if (pointOfShape_2.PointOfObject.IsConnected(unitPoint_1, class2169_0.double_0))
			{
				return pointOfShape_2.WhichPoint == class2169_0.eShapePoints_0;
			}
			return false;
		}

		public bool method_6(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.PointOfObject.IsConnected(unitPoint_1, class2169_0.double_0);
		}

		public bool method_7(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.DrawObject == pointOfShape_1.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2173
	{
		public Class2172 class2172_0;

		public Class2171 class2171_0;

		public Class2169 class2169_0;

		public int int_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject == class2172_0.list_1[int_0].DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2174
	{
		private sealed class Class2175
		{
			public Class2174 class2174_0;

			public Class2172 class2172_0;

			public Class2171 class2171_0;

			public Class2169 class2169_0;

			public PointOfShape pointOfShape_0;

			public bool method_0(PointOfShape pointOfShape_1)
			{
				return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
			}
		}

		public Class2172 class2172_0;

		public Class2171 class2171_0;

		public Class2169 class2169_0;

		public PointOfShape pointOfShape_0;

		public List<PointOfShape> list_0;

		public bool method_0(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.PointOfObject.IsConnected(pointOfShape_0.PointOfObject, class2169_0.double_0);
		}

		public void method_1(PointOfShape pointOfShape_1)
		{
			Class2172 class2172_0 = this.class2172_0;
			Class2171 class2171_0 = this.class2171_0;
			Class2169 class2169_0 = this.class2169_0;
			list_0.AddRange(this.class2172_0.list_0.Where((PointOfShape pointOfShape) => pointOfShape.DrawObject == pointOfShape_1.DrawObject));
		}
	}

	[CompilerGenerated]
	private sealed class Class2176
	{
		public Class2172 class2172_0;

		public Class2171 class2171_0;

		public Class2169 class2169_0;

		public PointOfShape pointOfShape_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.IsConnected(pointOfShape_0.PointOfObject, class2169_0.double_0);
		}

		public bool method_1(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2177
	{
		public Class2172 class2172_0;

		public Class2171 class2171_0;

		public Class2169 class2169_0;

		public PointOfShape pointOfShape_0;

		public bool method_0(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}

		public bool method_1(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2178
	{
		public List<PointOfShape> list_0;

		public UnitPoint unitPoint_0;

		public CommonEnums.eShapePoints eShapePoints_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(GetStartPoint(idrawObject_0), GetEndPoint(idrawObject_0)) != 0.0)
			{
				smethod_41(list_0, idrawObject_0);
			}
		}

		public bool method_1(PointOfShape pointOfShape_0)
		{
			if (pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0) && pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
			{
				return pointOfShape_0.WhichPoint == CommonEnums.eShapePoints.End;
			}
			return false;
		}

		public bool method_2(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0);
		}

		public void method_3(PointOfShape pointOfShape_0)
		{
			list_0.Remove(pointOfShape_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2179
	{
		public Class2178 class2178_0;

		public List<VertexConnection2> points;

		private static Func<VertexConnection2, double> func_0;

		public bool method_0(VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance == points.Min((VertexConnection2 vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class2180
	{
		public Class2178 class2178_0;

		public IDrawObject idrawObject_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject == idrawObject_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2181
	{
		public Class2180 class2180_0;

		public Class2178 class2178_0;

		public List<PointOfShape> list_0;

		public PointOfShape pointOfShape_0;

		public UnitPoint unitPoint_0;

		public List<PointOfShape> list_1;

		public PointOfShape pointOfShape_1;

		public UnitPoint unitPoint_1;

		public bool method_0(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.DrawObject == pointOfShape_0.DrawObject;
		}

		public bool method_1(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.PointOfObject.IsConnected(unitPoint_0, class2178_0.double_0);
		}

		public void method_2(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public void method_3(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public void method_4(PointOfShape pointOfShape_2)
		{
			list_0.Remove(pointOfShape_2);
		}

		public bool method_5(PointOfShape pointOfShape_2)
		{
			if (pointOfShape_2.PointOfObject.IsConnected(unitPoint_1, class2178_0.double_0))
			{
				return pointOfShape_2.WhichPoint == class2178_0.eShapePoints_0;
			}
			return false;
		}

		public bool method_6(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.PointOfObject.IsConnected(unitPoint_1, class2178_0.double_0);
		}

		public bool method_7(PointOfShape pointOfShape_2)
		{
			return pointOfShape_2.DrawObject == pointOfShape_1.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2182
	{
		public Class2181 class2181_0;

		public Class2180 class2180_0;

		public Class2178 class2178_0;

		public int int_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject == class2181_0.list_1[int_0].DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2183
	{
		private sealed class Class2184
		{
			public Class2183 class2183_0;

			public Class2181 class2181_0;

			public Class2180 class2180_0;

			public Class2178 class2178_0;

			public PointOfShape pointOfShape_0;

			public bool method_0(PointOfShape pointOfShape_1)
			{
				return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
			}
		}

		public Class2181 class2181_0;

		public Class2180 class2180_0;

		public Class2178 class2178_0;

		public PointOfShape pointOfShape_0;

		public List<PointOfShape> list_0;

		public bool method_0(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.PointOfObject.IsConnected(pointOfShape_0.PointOfObject, class2178_0.double_0);
		}

		public void method_1(PointOfShape pointOfShape_1)
		{
			Class2181 class2181_0 = this.class2181_0;
			Class2180 class2180_0 = this.class2180_0;
			Class2178 class2178_0 = this.class2178_0;
			list_0.AddRange(this.class2181_0.list_0.Where((PointOfShape pointOfShape) => pointOfShape.DrawObject == pointOfShape_1.DrawObject));
		}
	}

	[CompilerGenerated]
	private sealed class Class2185
	{
		public Class2181 class2181_0;

		public Class2180 class2180_0;

		public Class2178 class2178_0;

		public PointOfShape pointOfShape_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.IsConnected(pointOfShape_0.PointOfObject, class2178_0.double_0);
		}

		public bool method_1(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2186
	{
		public Class2181 class2181_0;

		public Class2180 class2180_0;

		public Class2178 class2178_0;

		public PointOfShape pointOfShape_0;

		public bool method_0(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}

		public bool method_1(PointOfShape pointOfShape_1)
		{
			return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
		}
	}

	[CompilerGenerated]
	private sealed class Class2187
	{
		public IDrawObject idrawObject_0;

		public bool method_0(string string_0)
		{
			return string_0 == idrawObject_0.LoopId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2188
	{
		private sealed class Class2189
		{
			public Class2188 class2188_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1.Id == idrawObject_0.Id;
			}
		}

		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(list_0.FirstOrDefault((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id));
		}
	}

	[CompilerGenerated]
	private sealed class Class2190
	{
		public List<IDrawObject> list_0;

		public void method_0(List<IDrawObject> list_1)
		{
			list_0.AddRange(list_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2191
	{
		public Class2190 class2190_0;

		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2192
	{
		public Class2190 class2190_0;

		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public bool method_0(IDrawObject idrawObject_2)
		{
			return idrawObject_2 == idrawObject_0;
		}

		public bool method_1(IDrawObject idrawObject_2)
		{
			return idrawObject_2 == idrawObject_1;
		}

		public bool method_2(IDrawObject idrawObject_2)
		{
			return idrawObject_2 == idrawObject_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2193
	{
		public CommonEnums.eArc3PDirection eArc3PDirection_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1)
			{
				return;
			}
			closeShapeTool_0.CloseShapeParam.DrawingObjects = ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, eArc3PDirection_0);
			for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
			{
				IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
				if (drawObject.ObjectType == CommonEnums.eShape.Curve)
				{
					closeShapeTool_0.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2194
	{
		private sealed class Class2195
		{
			public Class2194 class2194_0;

			public IDrawObject idrawObject_0;

			public void method_0(List<IDrawObject> list_0)
			{
				list_0.Remove(idrawObject_0);
			}
		}

		public List<List<IDrawObject>> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.ForEach((List<IDrawObject> list_0) =>
			{
				list_0.Remove(idrawObject_0);
			});
		}
	}

	[CompilerGenerated]
	private sealed class Class2196
	{
		public List<IDrawObject> list_0;

		public bool method_0(List<IDrawObject> list_1)
		{
			return list_1 != list_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2197
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Contains(string_0);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Contains(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2198
	{
		public List<List<IDrawObject>> list_0;

		public List<List<IDrawObject>> list_1;

		public void method_0(List<IDrawObject> list_2)
		{
			list_0.Add(list_2.ToList());
		}

		public void method_1(List<IDrawObject> list_2)
		{
			list_1.Add(list_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class2199
	{
		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2200
	{
		public List<IDrawObject> list_0;

		public void method_0(AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0)
		{
			list_0.AddRange(autoOrderedCommonCutLeadPoint_0.DrawObjects.CloneWithSameId());
		}
	}

	[CompilerGenerated]
	private sealed class Class2201
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2202
	{
		public IDrawObject[] idrawObject_0;

		public List<IDrawObject> list_0;

		public void method_0(int int_0)
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject.ObjectType == CommonEnums.eShape.Spline)
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				PolyLineTool polyLine = PolyLineTool.GetPolyLine(polylinePoints);
				polyLine.SetProperties(drawObject);
				idrawObject_0[int_0] = polyLine;
			}
			else
			{
				idrawObject_0[int_0] = drawObject;
			}
		}
	}

	private const double double_0 = 4.0;

	public static string TransparentColor = CAMShapeTool.TransparentFill;

	private static readonly Random random_0 = new Random();

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint[]> func_5;

	[CompilerGenerated]
	private static Func<UnitPoint, System.Windows.Point> func_6;

	[CompilerGenerated]
	private static Func<UnitPoint, System.Windows.Point> func_7;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_8;

	[CompilerGenerated]
	private static Func<UnitPoint, System.Windows.Point> func_9;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_10;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_11;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_12;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_13;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_14;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_15;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_16;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_17;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_18;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_19;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_20;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_21;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_22;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_23;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_24;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_25;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_26;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_27;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_28;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_29;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_30;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_31;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_32;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_33;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_34;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_35;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_36;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_37;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_38;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_39;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_40;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_41;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_42;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_43;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_44;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_45;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_46;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_47;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_48;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_49;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_50;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_51;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_52;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_53;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_54;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_55;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_56;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_57;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_58;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_59;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_60;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_61;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_62;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_63;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_64;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_65;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_66;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_67;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_68;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_69;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_70;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_71;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_72;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_73;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_74;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_75;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_76;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_77;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_78;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_79;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_80;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_81;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_82;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_83;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_84;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_85;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_86;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_87;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_88;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_89;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_90;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_91;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_92;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_93;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_94;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_95;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_96;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_97;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_98;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_99;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_100;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_101;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_102;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_103;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_104;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_105;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_106;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_107;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_108;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_109;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_110;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_111;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_112;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_113;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_114;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_115;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_116;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_117;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_118;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_119;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_120;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_121;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_122;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_123;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_124;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_125;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_126;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_127;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_128;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_129;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_130;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_131;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_132;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_133;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_134;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_135;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_136;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_137;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_138;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_139;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_140;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_141;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_142;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_143;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_144;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_145;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_146;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_147;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_148;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_149;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_150;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_151;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_152;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_153;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_154;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_155;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_156;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_157;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_158;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_159;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, bool> func_160;

	[CompilerGenerated]
	private static Func<Tuple<IDrawObject, CommonEnums.eDrawingColorType>, IDrawObject> func_161;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_162;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_163;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_164;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_165;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_166;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_167;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_168;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_169;

	[CompilerGenerated]
	private static Func<PointOfShape, bool> func_170;

	[CompilerGenerated]
	private static Func<PointOfShape, UnitPoint> func_171;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_172;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_173;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_174;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_175;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_176;

	[CompilerGenerated]
	private static Func<PointOfShape, bool> func_177;

	[CompilerGenerated]
	private static Func<PointOfShape, UnitPoint> func_178;

	[CompilerGenerated]
	private static Func<IDrawObject, int> func_179;

	[CompilerGenerated]
	private static Predicate<List<IDrawObject>> predicate_4;

	[CompilerGenerated]
	private static Predicate<List<IDrawObject>> predicate_5;

	[CompilerGenerated]
	private static Predicate<List<IDrawObject>> predicate_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_180;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_7;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_8;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_9;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_10;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_11;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_181;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_12;

	public static bool IsCloseShape(double double_1, List<IDrawObject> list_0, List<IShapeParameter> list_1)
	{
		list_0.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list_0, double_1, ref list_1);
		if (closedShapes.IsNullOrEmpty())
		{
			return false;
		}
		return true;
	}

	public static void CheckForCloseShape(ref WPFCadCanvas wpfcadCanvas_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		ToleranceInput toleranceInput = new ToleranceInput();
		toleranceInput.Tolerance = configuration.ToleranceValue;
		ToleranceInput gparam_ = toleranceInput;
		gparam_ = DialogHelper.GetDialogInput(gparam_);
		if (gparam_ != null)
		{
			configuration.ToleranceValue = gparam_.Tolerance;
			Configuration.Save(configuration);
			wpfcadCanvas_0.UpdateConfiguration();
			CheckForCloseShape(ref wpfcadCanvas_0, configuration.ToleranceValue);
		}
	}

	public static void CheckForCloseShape(ref WPFCadCanvas wpfcadCanvas_0, double double_1)
	{
		List<IShapeParameter> list_ = new List<IShapeParameter>();
		List<IDrawObject> list = wpfcadCanvas_0.DataModel.SelectedObjects.ToList();
		foreach (IDrawObject @object in wpfcadCanvas_0.DataModel.BackgroundLayer.Objects)
		{
			wpfcadCanvas_0.DataModel.RemoveFromSelectedObjectList(@object);
		}
		if (smethod_0(double_1, ref wpfcadCanvas_0, ref list_))
		{
			return;
		}
		if (list_.Count > 0)
		{
			foreach (IShapeParameter item in list_)
			{
				UnitPoint[] array;
				if (item is LightCurveParameter)
				{
					List<UnitPoint> list2 = new List<UnitPoint>();
					LightCurveParameter lightCurveParameter = item as LightCurveParameter;
					list2.Add(new UnitPoint(lightCurveParameter.X1, lightCurveParameter.Y1));
					list2.Add(new UnitPoint(lightCurveParameter.X2, lightCurveParameter.Y2));
					array = list2.ToArray();
				}
				else if (item is LightLineParameter)
				{
					List<UnitPoint> list3 = new List<UnitPoint>();
					LightLineParameter lightLineParameter = item as LightLineParameter;
					list3.Add(new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1));
					list3.Add(new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
					array = list3.ToArray();
				}
				else
				{
					array = item.Points;
				}
				foreach (IDrawObject item2 in list)
				{
					UnitPoint[] points = item2.ShapeParam.Points;
					int num = points.Count();
					array.Count();
					if (points.Except(array).Count() < num)
					{
						wpfcadCanvas_0.DataModel.AddObjectToSelectedList(item2);
						break;
					}
				}
			}
			return;
		}
		List<IDrawObject> list_2 = new List<IDrawObject>();
		if (!HitUtil.IsShapeSelfIntersectsForAll(wpfcadCanvas_0.DataModel.DrawingObjects, double_1, ref list_2))
		{
			return;
		}
		foreach (IDrawObject item3 in list_2)
		{
			wpfcadCanvas_0.DataModel.AddObjectToSelectedList(item3);
		}
	}

	private static bool smethod_0(double double_1, ref WPFCadCanvas wpfcadCanvas_0, ref List<IShapeParameter> list_0)
	{
		if (wpfcadCanvas_0.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return false;
		}
		List<IDrawObject> list = new List<IDrawObject>(wpfcadCanvas_0.DataModel.SelectedObjects);
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list, double_1, ref list_0);
		wpfcadCanvas_0.DataModel.RemoveSelectedObjects();
		wpfcadCanvas_0.DataModel.DeselectedAllShapes();
		if (closedShapes.Count > 0 && list_0.Count <= 0)
		{
			try
			{
				CAMShapeTool cAMShapeTool = new CAMShapeTool(closedShapes, MarkingHelper.GetMarkingShapes(wpfcadCanvas_0.DataModel.SelectedObjects.ToList()), OpenShapeHelper.GetOpenShapes(wpfcadCanvas_0.DataModel.SelectedObjects.ToList()), null, bool_0: true);
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
					return true;
				}
				Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return false;
			}
			catch (CustomException ex)
			{
				_ = ex.Shapes;
				Common.ShowMessage(ex.Message, CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return false;
			}
			catch (Exception)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return false;
			}
		}
		Common.ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
		return false;
	}

	private static void smethod_1(LineTool lineTool_0, LineTool lineTool_1)
	{
		if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint))
		{
			lineTool_1.LineParam.ChangeParameterOrder();
		}
		else
		{
			if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint))
			{
				return;
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint))
			{
				lineTool_0.LineParam.ChangeParameterOrder();
				return;
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint))
			{
				lineTool_0.ShapeParam.ChangeParameterOrder();
				lineTool_1.ShapeParam.ChangeParameterOrder();
				return;
			}
			List<VertexConnection> list_0 = new List<VertexConnection>();
			double double_ = double.NaN;
			if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartEnd,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartStart,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndEnd,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndStart,
					Distance = double_
				});
			}
			if (list_0.Count == 0)
			{
				return;
			}
			VertexConnection vertexConnection = list_0.FirstOrDefault((VertexConnection vertexConnection_0) => vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection2) => vertexConnection2.Distance));
			if (vertexConnection != null)
			{
				switch (vertexConnection.Type)
				{
				case VertexConnection.ConnectionType.StartStart:
					lineTool_0.LineParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.StartEnd:
					lineTool_0.ShapeParam.ChangeParameterOrder();
					lineTool_1.ShapeParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.EndEnd:
					lineTool_1.LineParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.EndStart:
					break;
				}
			}
		}
	}

	private static void smethod_2(LineTool lineTool_0, CurveTool curveTool_0, bool bool_0)
	{
		if (bool_0)
		{
			if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
			{
				return;
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
			{
				lineTool_0.LineParam.ChangeParameterOrder();
				curveTool_0.CurveParam.ChangeParameterOrder();
				return;
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint))
			{
				lineTool_0.LineParam.ChangeParameterOrder();
				return;
			}
			if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint))
			{
				curveTool_0.CurveParam.ChangeParameterOrder();
				return;
			}
			List<VertexConnection> list_0 = new List<VertexConnection>();
			double double_ = double.NaN;
			if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartEnd,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.StartPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartStart,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndEnd,
					Distance = double_
				});
			}
			if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndStart,
					Distance = double_
				});
			}
			if (list_0.Count == 0)
			{
				return;
			}
			VertexConnection vertexConnection = list_0.FirstOrDefault((VertexConnection vertexConnection_0) => vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection3) => vertexConnection3.Distance));
			if (vertexConnection == null)
			{
				return;
			}
			switch (vertexConnection.Type)
			{
			case VertexConnection.ConnectionType.StartStart:
			{
				CurveParameter curveParam = curveTool_0.CurveParam;
				if (!ArcHelper.IsPointInCurve(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam.Direction))
				{
					lineTool_0.LineParam.ChangeParameterOrder();
				}
				break;
			}
			case VertexConnection.ConnectionType.StartEnd:
				lineTool_0.LineParam.ChangeParameterOrder();
				curveTool_0.CurveParam.ChangeParameterOrder();
				break;
			case VertexConnection.ConnectionType.EndEnd:
				curveTool_0.CurveParam.ChangeParameterOrder();
				break;
			case VertexConnection.ConnectionType.EndStart:
				break;
			}
		}
		else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint))
		{
			lineTool_0.LineParam.ChangeParameterOrder();
			curveTool_0.CurveParam.ChangeParameterOrder();
		}
		else if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
		{
			curveTool_0.CurveParam.ChangeParameterOrder();
		}
		else if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint))
		{
			lineTool_0.LineParam.ChangeParameterOrder();
		}
		else
		{
			if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint))
			{
				return;
			}
			List<VertexConnection> list_1 = new List<VertexConnection>();
			double double_2 = double.NaN;
			if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
			{
				list_1.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartEnd,
					Distance = double_2
				});
			}
			if (curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
			{
				list_1.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartStart,
					Distance = double_2
				});
			}
			if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
			{
				list_1.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndEnd,
					Distance = double_2
				});
			}
			if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_2))
			{
				list_1.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndStart,
					Distance = double_2
				});
			}
			if (list_1.Count == 0)
			{
				return;
			}
			VertexConnection vertexConnection2 = list_1.FirstOrDefault((VertexConnection vertexConnection_0) => vertexConnection_0.Distance == list_1.Min((VertexConnection vertexConnection3) => vertexConnection3.Distance));
			if (vertexConnection2 == null)
			{
				return;
			}
			switch (vertexConnection2.Type)
			{
			case VertexConnection.ConnectionType.StartStart:
				curveTool_0.CurveParam.ChangeParameterOrder();
				break;
			case VertexConnection.ConnectionType.StartEnd:
				lineTool_0.LineParam.ChangeParameterOrder();
				curveTool_0.CurveParam.ChangeParameterOrder();
				break;
			case VertexConnection.ConnectionType.EndStart:
				if (!curveTool_0.CurveParam.StartPoint.IsConnected(lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_2))
				{
					CurveParameter curveParam2 = curveTool_0.CurveParam;
					if (ArcHelper.IsPointInCurve(curveParam2.CenterPoint, curveParam2.Radius, curveParam2.StartAngle, curveParam2.EndAngle, lineTool_0.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam2.Direction))
					{
						lineTool_0.LineParam.ChangeParameterOrder();
					}
				}
				break;
			case VertexConnection.ConnectionType.EndEnd:
				lineTool_0.LineParam.ChangeParameterOrder();
				break;
			}
		}
	}

	private static void smethod_3(CurveTool curveTool_0, CurveTool curveTool_1)
	{
		if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint) && curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
		{
			return;
		}
		if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
		{
			curveTool_0.CurveParam.ChangeParameterOrder();
			curveTool_1.CurveParam.ChangeParameterOrder();
		}
		else if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
		{
			curveTool_0.CurveParam.ChangeParameterOrder();
		}
		else if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint))
		{
			curveTool_1.CurveParam.ChangeParameterOrder();
		}
		else
		{
			if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint))
			{
				return;
			}
			List<VertexConnection> list_0 = new List<VertexConnection>();
			double double_ = double.NaN;
			if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartEnd,
					Distance = double_
				});
			}
			if (curveTool_0.CurveParam.StartPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.StartStart,
					Distance = double_
				});
			}
			if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndEnd,
					Distance = double_
				});
			}
			if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref double_))
			{
				list_0.Add(new VertexConnection
				{
					Type = VertexConnection.ConnectionType.EndStart,
					Distance = double_
				});
			}
			if (list_0.Count == 0)
			{
				return;
			}
			VertexConnection vertexConnection = list_0.FirstOrDefault((VertexConnection vertexConnection_0) => vertexConnection_0.Distance == list_0.Min((VertexConnection vertexConnection2) => vertexConnection2.Distance));
			if (vertexConnection != null)
			{
				switch (vertexConnection.Type)
				{
				case VertexConnection.ConnectionType.StartStart:
					curveTool_0.CurveParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.StartEnd:
					curveTool_0.CurveParam.ChangeParameterOrder();
					curveTool_1.CurveParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.EndEnd:
					curveTool_1.CurveParam.ChangeParameterOrder();
					break;
				case VertexConnection.ConnectionType.EndStart:
					break;
				}
			}
		}
	}

	public static List<IDrawObject> MeetLines(LineTool lineTool_0, LineTool lineTool_1, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.MeetTolerance))
		{
			UnitPoint unitPoint_1 = UnitPoint.Empty;
			if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_1, bool_0: true, bool_1: true))
			{
				if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1) > double_1 * 2.0)
				{
					unitPoint_1 = lineTool_1.LineParam.StartPoint;
				}
				lineTool_0.LineParam.EndPoint = unitPoint_1;
				lineTool_1.LineParam.StartPoint = unitPoint_1;
				list.Add(lineTool_0);
				list.Add(lineTool_1);
			}
			else
			{
				lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
				list.Add(lineTool_0);
				list.Add(lineTool_1);
			}
			return list;
		}
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_2, bool_0: true, bool_1: true))
		{
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_2, CommonConstants.PointTolerance);
			bool flag2 = LineHelper.IsPointInLine(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, unitPoint_2, CommonConstants.PointTolerance);
			if (flag && flag2)
			{
				lineTool_0.LineParam.EndPoint = unitPoint_2;
				lineTool_1.LineParam.StartPoint = unitPoint_2;
				list.Add(lineTool_0);
				list.Add(lineTool_1);
			}
			else if (flag)
			{
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item);
				list.Add(lineTool_1);
			}
			else if (flag2)
			{
				IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item2);
				list.Add(lineTool_1);
			}
			else
			{
				UnitPoint p = FindOffsetCenterPoint(lineTool_0, lineTool_1, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter = new CurveParameter(lineTool_0.LineParam.EndPoint, p, lineTool_1.LineParam.StartPoint);
				curveParameter.IsGenerated = true;
				CurveParameter curveParameter2 = curveParameter;
				if (!curveParameter2.CenterPoint.IsNaN)
				{
					IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
					list.Add(lineTool_0);
					list.Add(item3);
					list.Add(lineTool_1);
				}
				else
				{
					IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
					list.Add(lineTool_0);
					list.Add(item4);
					list.Add(lineTool_1);
				}
			}
		}
		else
		{
			UnitPoint p2 = FindOffsetCenterPoint(lineTool_0, lineTool_1, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter3 = new CurveParameter(lineTool_0.LineParam.EndPoint, p2, lineTool_1.LineParam.StartPoint);
			curveParameter3.IsGenerated = true;
			CurveParameter curveParameter4 = curveParameter3;
			if (!curveParameter4.CenterPoint.IsNaN)
			{
				IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
				list.Add(lineTool_0);
				list.Add(item5);
				list.Add(lineTool_1);
			}
			else
			{
				IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item6);
				list.Add(lineTool_1);
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetLineCurve(LineTool lineTool_0, CurveTool curveTool_0, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
		{
			lineTool_0.LineParam.EndPoint = curveTool_0.CurveParam.StartPoint;
			list.Add(lineTool_0);
			list.Add(curveTool_0);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
		if (num == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
			UnitPoint p = FindOffsetCenterPoint(lineTool_0, lineSegmentFragmentFromCurve, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(lineTool_0.LineParam.EndPoint, p, curveTool_0.CurveParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN)
			{
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				list.Add(lineTool_0);
				list.Add(item);
				list.Add(curveTool_0);
			}
			else
			{
				IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item2);
				list.Add(curveTool_0);
			}
		}
		else
		{
			UnitPoint unitPoint = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_1 = new UnitPoint(double_4, double_5);
			if (num == 2)
			{
				unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_1, bool_0: true);
			}
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
			bool flag2;
			if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
			{
				lineTool_0.LineParam.EndPoint = unitPoint;
				curveTool_0.CurveParam.StartPoint = unitPoint;
				list.Add(lineTool_0);
				list.Add(curveTool_0);
			}
			else if (flag2)
			{
				IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item3);
				list.Add(curveTool_0);
			}
			else if (flag)
			{
				IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
				list.Add(lineTool_0);
				list.Add(item4);
				list.Add(curveTool_0);
			}
			else
			{
				LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
				UnitPoint unitPoint2 = FindOffsetCenterPoint(lineTool_0, lineSegmentFragmentFromCurve2, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(lineTool_0.LineParam.EndPoint, unitPoint2, curveTool_0.CurveParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
				{
					IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					list.Add(lineTool_0);
					list.Add(item5);
					list.Add(curveTool_0);
				}
				else
				{
					IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
					list.Add(lineTool_0);
					list.Add(item6);
					list.Add(curveTool_0);
				}
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetCurveLine(CurveTool curveTool_0, LineTool lineTool_0, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.MeetTolerance))
		{
			curveTool_0.CurveParam.EndPoint = lineTool_0.LineParam.StartPoint;
			list.Add(curveTool_0);
			list.Add(lineTool_0);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
		if (num == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
			UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineTool_0, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(curveTool_0.CurveParam.EndPoint, p, lineTool_0.LineParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN)
			{
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				list.Add(curveTool_0);
				list.Add(item);
				list.Add(lineTool_0);
			}
			else
			{
				IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineTool_0.LineParam.StartPoint));
				list.Add(curveTool_0);
				list.Add(item2);
				list.Add(lineTool_0);
			}
		}
		else
		{
			UnitPoint unitPoint = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_1 = new UnitPoint(double_4, double_5);
			if (num == 2)
			{
				unitPoint = SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_1, bool_0: false);
			}
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
			bool flag2;
			if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint, CommonConstants.LineIntersectionTolerance)) && flag)
			{
				lineTool_0.LineParam.StartPoint = unitPoint;
				curveTool_0.CurveParam.EndPoint = unitPoint;
				list.Add(curveTool_0);
				list.Add(lineTool_0);
			}
			else if (flag2)
			{
				IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
				list.Add(curveTool_0);
				list.Add(item3);
				list.Add(lineTool_0);
			}
			else if (flag)
			{
				IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
				list.Add(curveTool_0);
				list.Add(item4);
				list.Add(lineTool_0);
			}
			else
			{
				LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
				UnitPoint unitPoint2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve2, lineTool_0, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(curveTool_0.CurveParam.EndPoint, unitPoint2, lineTool_0.LineParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
				{
					IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					list.Add(curveTool_0);
					list.Add(item5);
					list.Add(lineTool_0);
				}
				else
				{
					IDrawObject item6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
					list.Add(curveTool_0);
					list.Add(item6);
					list.Add(lineTool_0);
				}
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetCurveCurve(CurveTool curveTool_0, CurveTool curveTool_1, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
		{
			curveTool_0.CurveParam.EndPoint = curveTool_1.CurveParam.StartPoint;
			list.Add(curveTool_0);
			list.Add(curveTool_1);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		if (CircleHelper.CircleCirlceIntersection(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, curveTool_1.CurveParam.CenterPoint.X, curveTool_1.CurveParam.CenterPoint.Y, curveTool_1.CurveParam.Radius, ref double_2, ref double_3, ref double_4, ref double_5) == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
			LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
			UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(curveTool_0.CurveParam.EndPoint, p, curveTool_1.CurveParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN)
			{
				IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				list.Add(curveTool_0);
				list.Add(item);
				list.Add(curveTool_1);
			}
			else
			{
				IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
				list.Add(curveTool_0);
				list.Add(item2);
				list.Add(curveTool_1);
			}
		}
		else
		{
			UnitPoint unitPoint_1 = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_2 = new UnitPoint(double_4, double_5);
			unitPoint_1 = SelectArcAndArcIntersectionPoint(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
			if (curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
			{
				curveTool_0.CurveParam.EndPoint = unitPoint_1;
			}
			if (curveTool_1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
			{
				curveTool_1.CurveParam.StartPoint = unitPoint_1;
			}
			bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
			bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
			if (flag && flag2)
			{
				ArcHelper.ConnectCurvesToIntersectPoint(curveTool_0.CurveParam, curveTool_1.CurveParam, unitPoint_1);
				list.Add(curveTool_0);
				list.Add(curveTool_1);
			}
			else if (!flag && !flag2)
			{
				LineTool lineSegmentFragmentFromCurve3 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
				LineTool lineSegmentFragmentFromCurve4 = GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
				UnitPoint p2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve3, lineSegmentFragmentFromCurve4, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(curveTool_0.CurveParam.EndPoint, p2, curveTool_1.CurveParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN)
				{
					IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					list.Add(curveTool_0);
					list.Add(item3);
					list.Add(curveTool_1);
				}
				else
				{
					IDrawObject item4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve3.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint));
					list.Add(curveTool_0);
					list.Add(item4);
					list.Add(curveTool_1);
				}
			}
			else
			{
				IDrawObject item5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
				list.Add(curveTool_0);
				list.Add(item5);
				list.Add(curveTool_1);
			}
		}
		return list;
	}

	public static UnitPoint SelectLineAndArcIntersectionPoint(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
	{
		bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
		bool flag3;
		bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance)) && flag;
		bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
		bool flag6;
		bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance)) && flag4;
		if (flag2 && flag5)
		{
			return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
		}
		if (flag2)
		{
			return unitPoint_0;
		}
		if (flag5)
		{
			return unitPoint_1;
		}
		if (flag3 && flag6)
		{
			return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0)) ? unitPoint_0 : unitPoint_1;
		}
		if (flag3)
		{
			return unitPoint_0;
		}
		if (flag6)
		{
			return unitPoint_1;
		}
		if (flag && flag4)
		{
			return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
		}
		if (flag)
		{
			return unitPoint_0;
		}
		if (flag4)
		{
			return unitPoint_1;
		}
		if (bool_0)
		{
			return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0)) ? unitPoint_0 : unitPoint_1;
		}
		return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) < PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0)) ? unitPoint_0 : unitPoint_1;
	}

	public static UnitPoint SelectArcAndArcIntersectionPoint(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
		bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
		bool flag3 = flag && flag2;
		bool flag4 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
		bool flag5 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
		bool flag6 = flag4 && flag5;
		if (flag3 && flag6)
		{
			return (PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0) < PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1)) ? unitPoint_0 : unitPoint_1;
		}
		if (flag3)
		{
			return unitPoint_0;
		}
		if (flag6)
		{
			return unitPoint_1;
		}
		if (!flag && !flag2)
		{
			if (!flag4 && !flag5)
			{
				return unitPoint_0;
			}
			return unitPoint_1;
		}
		return unitPoint_0;
	}

	public static UnitPoint FindOffsetCenterPoint(LineTool lineTool_0, LineTool lineTool_1, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		bool flag = false;
		double num;
		double num2;
		if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW && !bool_0)
		{
			num = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
			num2 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
			flag = true;
		}
		else
		{
			num = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
			num2 = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
		}
		if (num2 < num)
		{
			num2 += 360.0;
		}
		double num3 = (num2 - num) / 2.0 + num;
		if (num == num2)
		{
			num3 = num + 90.0;
		}
		if (flag)
		{
			num3 += 180.0;
		}
		if (num3 > 360.0)
		{
			num3 -= 360.0;
		}
		return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num3), double_1, bool_0: false);
	}

	public static LineTool GetLineSegmentFragmentFromCurve(CurveTool curveTool_0, bool bool_0)
	{
		UnitPoint[] polylinePoints = curveTool_0.GetPolylinePoints(isAllPoints: true);
		List<UnitPoint> list = (bool_0 ? polylinePoints.Take(2).ToList() : polylinePoints.Skip(polylinePoints.Count() - 3).ToList());
		return (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[0], list.Last()));
	}

	public static UnitPoint SelectLineAndArcIntersectionPointExtended(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0)
	{
		bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
		bool flag3;
		bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance)) && flag;
		bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
		bool flag6;
		bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.LineIntersectionTolerance)) && flag4;
		if (flag2 && flag5)
		{
			UnitPoint result = ((!bool_0) ? ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0) : ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0));
			return result;
		}
		if (!flag3 && !flag6)
		{
			if (!flag && !flag4)
			{
				if (bool_0)
				{
					return (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
				}
				return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
			}
			UnitPoint result2;
			if (bool_0)
			{
				result2 = ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
			}
			else
			{
				result2 = ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
			}
			return result2;
		}
		UnitPoint result3;
		if (bool_0)
		{
			result3 = ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
		}
		else
		{
			result3 = ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
		}
		return result3;
	}

	[Obsolete]
	public static void ResolveLoopsExtended(ref List<IDrawObject> list_0, bool bool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint unitPoint_ = UnitPoint.Empty;
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		LineTool lineTool = null;
		CurveTool curveTool = null;
		LineTool lineTool2 = null;
		CurveTool curveTool2 = null;
		_ = list_0.Count;
		CommonEnums.eShape eShape = CommonEnums.eShape.Line;
		HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
		bool flag = false;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			int num = (i + 1) % list_0.Count;
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				curveTool = (CurveTool)drawObject;
				eShape = CommonEnums.eShape.Curve;
				break;
			case CommonEnums.eShape.Line:
				lineTool = (LineTool)drawObject;
				eShape = CommonEnums.eShape.Line;
				break;
			}
			for (int j = num; j < list_0.Count; j++)
			{
				flag = false;
				IDrawObject drawObject2 = list_0[j];
				switch (eShape)
				{
				case CommonEnums.eShape.Line:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				case CommonEnums.eShape.Curve:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				}
				if (drawObject2.ObjectType == CommonEnums.eShape.Line)
				{
					lineTool2 = (LineTool)drawObject2;
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
				{
					curveTool2 = (CurveTool)drawObject2;
				}
				switch (resolveIntersectionStatus)
				{
				case HitUtil.ResolveIntersectionStatus.ShapeClosed:
					return;
				default:
					continue;
				case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
					list_0.RemoveAt(i);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.Parallel:
				case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
					list_0.RemoveAt(j);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.IsIntersecting:
				case HitUtil.ResolveIntersectionStatus.Overlaps:
					if (smethod_9(list_0, i, j, bool_0, rectangleF_0))
					{
						if (drawObject.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool.LineParam.EndPoint = unitPoint_;
						}
						else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool.CurveParam.EndPoint = unitPoint_;
						}
						if (drawObject2.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool2.LineParam.StartPoint = unitPoint_;
						}
						else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool2.CurveParam.StartPoint = unitPoint_;
						}
						for (int k = i + 1; k < j; k++)
						{
							list_0.RemoveAt(i + 1);
						}
					}
					else
					{
						if (drawObject.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool.LineParam.StartPoint = unitPoint_;
						}
						else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool.CurveParam.StartPoint = unitPoint_;
						}
						if (drawObject2.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool2.LineParam.EndPoint = unitPoint_;
						}
						else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool2.CurveParam.EndPoint = unitPoint_;
						}
						smethod_6(list_0, i, j);
					}
					list.Add(unitPoint_);
					flag = true;
					break;
				}
				break;
			}
			if (flag)
			{
				i = -1;
			}
		}
	}

	public static void ResolveLoops(ref List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			if (item.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParameter = item.ShapeParam as CurveParameter;
				double num = Math.Abs(curveParameter.SweepAngle % 360.0);
				if (num == 0.0 || num > 359.5)
				{
					continue;
				}
			}
			list.Add(item);
		}
		list_0 = list;
		LineTool lineTool = null;
		CurveTool curveTool = null;
		LineTool lineTool2 = null;
		CurveTool curveTool2 = null;
		bool flag = false;
		CommonEnums.eShape eShape = CommonEnums.eShape.Line;
		HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		List<UnitPoint> list2 = new List<UnitPoint>();
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			int num2 = (i + 1) % list_0.Count;
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				curveTool = drawObject as CurveTool;
				eShape = CommonEnums.eShape.Curve;
				break;
			case CommonEnums.eShape.Line:
				lineTool = drawObject as LineTool;
				eShape = CommonEnums.eShape.Line;
				break;
			}
			for (int j = num2; j < list_0.Count; j++)
			{
				flag = false;
				IDrawObject drawObject2 = list_0[j];
				switch (eShape)
				{
				case CommonEnums.eShape.Line:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				case CommonEnums.eShape.Curve:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				}
				if (resolveIntersectionStatus != HitUtil.ResolveIntersectionStatus.NonIntersecting && smethod_5(list_0, unitPoint_, unitPoint_2))
				{
					return;
				}
				if (drawObject2.ObjectType == CommonEnums.eShape.Line)
				{
					lineTool2 = (LineTool)drawObject2;
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
				{
					curveTool2 = (CurveTool)drawObject2;
				}
				switch (resolveIntersectionStatus)
				{
				case HitUtil.ResolveIntersectionStatus.ShapeClosed:
					return;
				default:
					continue;
				case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
					list_0.RemoveAt(i);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.Parallel:
				case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
					list_0.RemoveAt(j);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.IsIntersecting:
				case HitUtil.ResolveIntersectionStatus.Overlaps:
					if (smethod_7(list_0, i, j))
					{
						if (drawObject.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool.LineParam.EndPoint = unitPoint_;
						}
						else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool.CurveParam.EndPoint = unitPoint_;
						}
						if (drawObject2.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool2.LineParam.StartPoint = unitPoint_;
						}
						else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool2.CurveParam.StartPoint = unitPoint_;
						}
						for (int k = i + 1; k < j; k++)
						{
							list_0.RemoveAt(i + 1);
						}
					}
					else
					{
						if (drawObject.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool.LineParam.StartPoint = unitPoint_;
						}
						else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool.CurveParam.StartPoint = unitPoint_;
						}
						if (drawObject2.ObjectType == CommonEnums.eShape.Line)
						{
							lineTool2.LineParam.EndPoint = unitPoint_;
						}
						else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
						{
							curveTool2.CurveParam.EndPoint = unitPoint_;
						}
						if (i == 0 && j == list_0.Count - 1)
						{
							break;
						}
						smethod_6(list_0, i, j);
					}
					list2.Add(unitPoint_);
					flag = true;
					break;
				}
				break;
			}
			if (flag)
			{
				i = -1;
			}
		}
	}

	private static UnitPoint smethod_4(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
		double num2 = PointHelper.Distance(unitPoint_0, unitPoint_2);
		if (!(num < num2))
		{
			return unitPoint_2;
		}
		return unitPoint_1;
	}

	private static bool smethod_5(List<IDrawObject> list_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		if (list_0.Count != 2)
		{
			return false;
		}
		if (unitPoint_0.IsEmpty && unitPoint_1.IsEmpty)
		{
			return true;
		}
		if (unitPoint_0.EqualsInPrecision4(unitPoint_1))
		{
			return false;
		}
		if (!unitPoint_0.IsNaN && !unitPoint_1.IsNaN)
		{
			IDrawObject drawObject = list_0[0];
			IDrawObject drawObject2 = list_0[1];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = drawObject as CurveTool;
				curveTool.CurveParam.StartPoint = smethod_4(curveTool.CurveParam.StartPoint, unitPoint_0, unitPoint_1);
				curveTool.CurveParam.EndPoint = smethod_4(curveTool.CurveParam.EndPoint, unitPoint_0, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = drawObject as LineTool;
				lineTool.LineParam.StartPoint = smethod_4(lineTool.LineParam.StartPoint, unitPoint_0, unitPoint_1);
				lineTool.LineParam.EndPoint = smethod_4(lineTool.LineParam.StartPoint, unitPoint_0, unitPoint_1);
				break;
			}
			}
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool2 = drawObject2 as CurveTool;
				curveTool2.CurveParam.StartPoint = smethod_4(curveTool2.CurveParam.StartPoint, unitPoint_0, unitPoint_1);
				curveTool2.CurveParam.EndPoint = smethod_4(curveTool2.CurveParam.EndPoint, unitPoint_0, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool2 = drawObject2 as LineTool;
				lineTool2.LineParam.StartPoint = smethod_4(lineTool2.LineParam.StartPoint, unitPoint_0, unitPoint_1);
				lineTool2.LineParam.EndPoint = smethod_4(lineTool2.LineParam.EndPoint, unitPoint_0, unitPoint_1);
				break;
			}
			}
			return true;
		}
		return false;
	}

	public static void ResolveLoopsForBevel(ref List<IDrawObject> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint unitPoint_ = UnitPoint.Empty;
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		LineTool lineTool = null;
		CurveTool curveTool = null;
		LineTool lineTool2 = null;
		CurveTool curveTool2 = null;
		_ = list_0.Count;
		CommonEnums.eShape eShape = CommonEnums.eShape.Line;
		HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
		bool flag = false;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			int num = (i + 1) % list_0.Count;
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				curveTool = (CurveTool)drawObject;
				eShape = CommonEnums.eShape.Curve;
				break;
			case CommonEnums.eShape.Line:
				lineTool = (LineTool)drawObject;
				eShape = CommonEnums.eShape.Line;
				break;
			}
			for (int j = num; j < list_0.Count; j++)
			{
				flag = false;
				IDrawObject drawObject2 = list_0[j];
				switch (eShape)
				{
				case CommonEnums.eShape.Line:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				case CommonEnums.eShape.Curve:
					resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
					break;
				}
				if (drawObject2.ObjectType == CommonEnums.eShape.Line)
				{
					lineTool2 = (LineTool)drawObject2;
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
				{
					curveTool2 = (CurveTool)drawObject2;
				}
				switch (resolveIntersectionStatus)
				{
				case HitUtil.ResolveIntersectionStatus.ShapeClosed:
					return;
				default:
					continue;
				case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
					list_0.RemoveAt(i);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.Parallel:
				case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
					list_0.RemoveAt(j);
					flag = true;
					break;
				case HitUtil.ResolveIntersectionStatus.IsIntersecting:
				case HitUtil.ResolveIntersectionStatus.Overlaps:
				{
					if (drawObject.ObjectType == CommonEnums.eShape.Line)
					{
						lineTool.LineParam.EndPoint = unitPoint_;
					}
					else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
					{
						curveTool.CurveParam.EndPoint = unitPoint_;
					}
					if (drawObject2.ObjectType == CommonEnums.eShape.Line)
					{
						lineTool2.LineParam.StartPoint = unitPoint_;
					}
					else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
					{
						curveTool2.CurveParam.StartPoint = unitPoint_;
					}
					List<IDrawObject> list2 = null;
					list2 = ((!smethod_7(list_0, i, j)) ? GetObjectsBetweenIndexes(list_0, j, i) : GetObjectsBetweenIndexes(list_0, i, j));
					if (list2 != null)
					{
						foreach (IDrawObject item in list2)
						{
							list_0.Remove(item);
						}
					}
					list.Add(unitPoint_);
					flag = true;
					break;
				}
				}
				break;
			}
			if (flag)
			{
				i = -1;
			}
		}
	}

	internal static void smethod_6(List<IDrawObject> list_0, int int_0, int int_1)
	{
		int count = list_0.Count;
		for (int i = int_1 + 1; i < count; i++)
		{
			list_0.RemoveAt(int_1 + 1);
		}
		for (int j = 0; j < int_0; j++)
		{
			list_0.RemoveAt(0);
		}
	}

	internal static bool smethod_7(List<IDrawObject> list_0, int int_0, int int_1)
	{
		if (int_0 + 1 == int_1)
		{
			return true;
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = int_0 + 1; i < int_1; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = (LineTool)drawObject;
				num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				break;
			}
			}
		}
		for (int j = int_1 + 1; j < list_0.Count; j++)
		{
			IDrawObject drawObject = list_0[j];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool2 = (CurveTool)drawObject;
				num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool2 = (LineTool)drawObject;
				num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
				break;
			}
			}
		}
		if (int_0 > 0)
		{
			for (int k = 0; k < int_0; k++)
			{
				IDrawObject drawObject = list_0[k];
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool3 = (CurveTool)drawObject;
					num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
					break;
				}
				case CommonEnums.eShape.Line:
				{
					LineTool lineTool3 = (LineTool)drawObject;
					num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
					break;
				}
				}
			}
		}
		return num.LessOrEqualsInPrecision4(num2);
	}

	internal static bool smethod_8(List<IDrawObject> list_0, int int_0, int int_1)
	{
		if (int_0 + 1 == int_1)
		{
			return true;
		}
		double num = 0.0;
		double num2 = 0.0;
		bool flag = false;
		bool flag2 = false;
		for (int i = int_0 + 1; i < int_1; i++)
		{
			flag = true;
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = (LineTool)drawObject;
				num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				break;
			}
			}
		}
		for (int j = int_1 + 1; j < list_0.Count; j++)
		{
			flag2 = true;
			IDrawObject drawObject = list_0[j];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool2 = (CurveTool)drawObject;
				num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool2 = (LineTool)drawObject;
				num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
				break;
			}
			}
		}
		if (int_0 > 0)
		{
			for (int k = 0; k < int_0; k++)
			{
				IDrawObject drawObject = list_0[k];
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool3 = (CurveTool)drawObject;
					num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
					break;
				}
				case CommonEnums.eShape.Line:
				{
					LineTool lineTool3 = (LineTool)drawObject;
					num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
					break;
				}
				}
			}
		}
		if (flag && flag2)
		{
			return num.LessOrEqualsInPrecision4(num2);
		}
		if (flag && !flag2)
		{
			return true;
		}
		if (!flag && flag2)
		{
			return false;
		}
		return false;
	}

	private static bool smethod_9(List<IDrawObject> list_0, int int_0, int int_1, bool bool_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		if (int_0 + 1 == int_1)
		{
			return true;
		}
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_1 = SteelsCAM.DrawingGeometry.RectangleF.Empty;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_2 = SteelsCAM.DrawingGeometry.RectangleF.Empty;
		double num = 0.0;
		double num2 = 0.0;
		for (int i = int_0 + 1; i < int_1; i++)
		{
			IDrawObject drawObject = list_0[i];
			rectangleF_1 = ((i == int_0 + 1) ? drawObject.GetBoundingRect() : SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF_1, drawObject.GetBoundingRect()));
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = (LineTool)drawObject;
				num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				break;
			}
			}
		}
		for (int j = int_1 + 1; j < list_0.Count; j++)
		{
			IDrawObject drawObject = list_0[j];
			rectangleF_2 = ((j == int_1 + 1) ? drawObject.GetBoundingRect() : SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF_2, drawObject.GetBoundingRect()));
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool2 = (CurveTool)drawObject;
				num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool2 = (LineTool)drawObject;
				num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
				break;
			}
			}
		}
		if (int_0 > 0)
		{
			for (int k = 0; k < int_0; k++)
			{
				IDrawObject drawObject = list_0[k];
				rectangleF_2 = ((k == 0) ? drawObject.GetBoundingRect() : SteelsCAM.DrawingGeometry.RectangleF.Union(rectangleF_2, drawObject.GetBoundingRect()));
				switch (drawObject.ObjectType)
				{
				case CommonEnums.eShape.Curve:
				{
					CurveTool curveTool3 = (CurveTool)drawObject;
					num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
					break;
				}
				case CommonEnums.eShape.Line:
				{
					LineTool lineTool3 = (LineTool)drawObject;
					num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
					break;
				}
				}
			}
		}
		if (bool_0)
		{
			if (rectangleF_0.IntersectsWith(rectangleF_2) && !rectangleF_0.ContainsIn4Precision(rectangleF_2))
			{
				return false;
			}
			if (rectangleF_0.IntersectsWith(rectangleF_1) && !rectangleF_0.ContainsIn4Precision(rectangleF_1))
			{
				return true;
			}
		}
		else
		{
			if (rectangleF_0.IntersectsWith(rectangleF_2) && rectangleF_0.ContainsIn4Precision(rectangleF_2))
			{
				return false;
			}
			if (rectangleF_0.IntersectsWith(rectangleF_1) && rectangleF_0.ContainsIn4Precision(rectangleF_1))
			{
				return true;
			}
		}
		return num < num2;
	}

	public static CloseShapeTool OffsetCloseShapeQuick(CloseShapeTool closeShapeTool_0, OffsetShape offsetShape_0)
	{
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
			if (drawObject == null)
			{
				return null;
			}
			closeShapeTool_0.CloseShapeParam.DrawingObjects[0] = drawObject;
			return closeShapeTool_0;
		}
		List<IDrawObject> list = smethod_10(offsetShape_0, closeShapeTool_0);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		closeShapeTool_0.CloseShapeParam.DrawingObjects = list;
		return closeShapeTool_0;
	}

	public static void OffsetCloseShape(ref CloseShapeTool closeShapeTool_0, OffsetShape offsetShape_0, bool bool_0)
	{
		double offsetBy = offsetShape_0.OffsetBy;
		bool offsetInside = offsetShape_0.OffsetInside;
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool_0);
			if (drawObject == null)
			{
				closeShapeTool_0 = null;
			}
			else
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0] = drawObject;
			}
		}
		else
		{
			List<IDrawObject> list = Offset(offsetShape_0, closeShapeTool_0, offsetShape_0.CanResolveLoop);
			if (list == null)
			{
				closeShapeTool_0 = null;
			}
			else
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects = list;
			}
		}
	}

	public static List<int> GetIndicesRectangleLineCurveIntersectionOnly(SteelsCAM.DrawingGeometry.RectangleF rectangleF_0, List<IDrawObject> list_0, bool bool_0 = false)
	{
		List<int> list = new List<int>();
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				IShapeParameter shapeParam = list_0[num].ShapeParam;
				if (shapeParam is LineParameter)
				{
					if (RectangleLineIntersectionOnly(rectangleF_0, shapeParam as LineParameter))
					{
						list.Add(num);
					}
				}
				else if (RectangleCurveIntersectionOnly(rectangleF_0, shapeParam as CurveParameter))
				{
					list.Add(num);
				}
				if (bool_0 && list.Count > 0)
				{
					break;
				}
				num++;
				continue;
			}
			return list;
		}
		return list;
	}

	private static bool RectangleCurveIntersectionOnly(SteelsCAM.DrawingGeometry.RectangleF rectanglePara, CurveParameter curve)
	{
		LineParameter line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Left, rectanglePara.Bottom));
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		if (ShapeIntersectionHelperExtended.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Right, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
		if (ShapeIntersectionHelperExtended.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Top), new UnitPoint(rectanglePara.Right, rectanglePara.Top));
		if (ShapeIntersectionHelperExtended.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		line = new LineParameter(new UnitPoint(rectanglePara.Left, rectanglePara.Bottom), new UnitPoint(rectanglePara.Right, rectanglePara.Bottom));
		if (ShapeIntersectionHelperExtended.CurveLineIntersection(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool RectangleLineIntersectionOnly(SteelsCAM.DrawingGeometry.RectangleF rectangle, LineParameter line)
	{
		return RectangleLineIntersectionOnly(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
	}

	public static bool RectangleLineIntersectionOnly(double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		double num = double_5;
		double num2 = double_7;
		if (double_5 > double_7)
		{
			num = double_7;
			num2 = double_5;
		}
		if (num2 > double_3)
		{
			num2 = double_3;
		}
		if (num < double_1)
		{
			num = double_1;
		}
		if (num > num2)
		{
			return false;
		}
		double num3 = double_6;
		double num4 = double_8;
		double num5 = double_7 - double_5;
		if (Math.Abs(num5) > 1E-07)
		{
			double num6 = (double_8 - double_6) / num5;
			double num7 = double_6 - num6 * double_5;
			num3 = num6 * num + num7;
			num4 = num6 * num2 + num7;
		}
		if (num3 > num4)
		{
			double num8 = num4;
			num4 = num3;
			num3 = num8;
		}
		if (num4 > double_4)
		{
			num4 = double_4;
		}
		if (num3 < double_2)
		{
			num3 = double_2;
		}
		return num3.EqualsInPrecision4(num4);
	}

	private static List<IDrawObject> smethod_10(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		bool flag = drawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
		offsetShape_0.CanResolveLoop = true;
		if (flag)
		{
			return smethod_14(offsetShape_0, closeShapeTool_0);
		}
		List<IDrawObject> list_ = smethod_11(drawingObjects);
		List<CloseShapeTool> closeShapes = new CloseShapeHelperV7().GetCloseShapes(list_);
		if (closeShapes.IsNullOrEmpty())
		{
			return null;
		}
		list_ = closeShapes.First().CloseShapeParam.DrawingObjects;
		ArrangeShapesInStartEndFormat(ref list_);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(list_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list_);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list_);
		}
		list_ = smethod_12(list_);
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_)
		{
			list.Add(item.Clone());
		}
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(bool_0: false, list);
		for (int num = 0; num < list_.Count; num++)
		{
			switch (list_[num].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_ = list_[num].ShapeParam as CurveParameter;
				curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_.Radius > 0.0)
				{
					list_[num].ShapeParam = curveParameter_;
					break;
				}
				LineTool lineTool = (LineTool)(list_[num] = ArcHelper.GetTangentLineAtBisectorAngle(list[num] as CurveTool));
				list[num] = lineTool.Clone();
				num--;
				break;
			}
			case CommonEnums.eShape.Line:
				list_[num].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[num].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				break;
			}
		}
		if (list_.Count < 2)
		{
			return null;
		}
		if (list_.Count == 2 && list_[0].ObjectType == CommonEnums.eShape.Line && list_[1].ObjectType == CommonEnums.eShape.Line)
		{
			return null;
		}
		List<IDrawObject> list_2 = smethod_13(eArc3PDirection, offsetShape_0, list_, list);
		if (list_2.IsNullOrEmpty())
		{
			return null;
		}
		ResolveLoops(ref list_2);
		for (int num2 = 0; num2 < list_2.Count; num2++)
		{
			IDrawObject drawObject = list_2[num2];
			if (drawObject.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
				if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.ChangeParameterOrder();
				}
				list_2[num2] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle)
				{
					IsGenerated = curveParameter.IsGenerated,
					IsLastCut = curveParameter.IsLastCut,
					CutEdgeNotCutEdgeInfo = curveParameter.CutEdgeNotCutEdgeInfo.Clone()
				});
			}
		}
		return list_2;
	}

	private static List<IDrawObject> smethod_11(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			default:
				list.Add(drawObject);
				break;
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				UnitPoint unitPoint = polylinePoints[0];
				UnitPoint unitPoint2 = polylinePoints[polylinePoints.Length - 1];
				if (unitPoint == unitPoint2)
				{
					List<UnitPoint> list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list3.Add(unitPoint);
					polylinePoints = list3.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				polylinePoints = DouglasPeucker.DouglasPeuckerReduction(polylinePoints.ToList(), 0.001).ToArray();
				list.AddRange(SplineTool.GetLines(polylinePoints));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter;
				if (!(ArcHelper.GetArcLenght(arcParameter) < 0.01))
				{
					IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction));
					drawObject2.OperationMode = new OperationInfo(drawObject.OperationMode.Mode);
					list.Add(drawObject2);
				}
				break;
			}
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.Ellipse:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				UnitPoint unitPoint = polylinePoints[0];
				UnitPoint unitPoint2 = polylinePoints[polylinePoints.Length - 1];
				if (unitPoint == unitPoint2)
				{
					List<UnitPoint> list2 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list2.Add(unitPoint);
					polylinePoints = list2.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_12(List<IDrawObject> list_0)
	{
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_0, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.IsNullOrEmpty())
		{
			return list_0;
		}
		int num = indicesRectangleLineCurveIntersectionOnly.First();
		if (num == 0)
		{
			return list_0;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		for (int i = 0; i < num; i++)
		{
			list.Add(list_0[0]);
			list_0.RemoveAt(0);
		}
		list_0.AddRange(list);
		return list_0;
	}

	private static List<IDrawObject> smethod_13(CommonEnums.eArc3PDirection eArc3PDirection_0, OffsetShape offsetShape_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		IDrawObject drawObject = null;
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list2 = null;
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				int num2 = (num + 1) % list_0.Count;
				IDrawObject drawObject2 = list_0[num];
				IDrawObject drawObject3 = list_0[num2];
				if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject2.ShapeParam);
					LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject3.ShapeParam);
					LineParameter lineParameter = (LineParameter)list_1[num].ShapeParam;
					list2 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection_0);
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject2.ShapeParam);
					CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject3.ShapeParam);
					LineParameter lineParameter2 = (LineParameter)list_1[num].ShapeParam;
					list2 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection_0);
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject2.ShapeParam);
					LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject3.ShapeParam);
					CurveParameter curveParameter = (CurveParameter)list_1[num].ShapeParam;
					list2 = ((drawObject == null) ? MeetCurveLine(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection_0) : MeetCurveLine(drawObject as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection_0));
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject2.ShapeParam);
					CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject3.ShapeParam);
					CurveParameter curveParameter2 = (CurveParameter)list_1[num].ShapeParam;
					list2 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection_0);
				}
				else if (drawObject2.ObjectType == CommonEnums.eShape.Circle && drawObject3.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list2 == null)
					{
						list2 = new List<IDrawObject>();
					}
					list2.Add(drawObject2);
					list2.Add(drawObject3);
				}
				if (list2.IsNullOrEmpty())
				{
					break;
				}
				if (num > 0)
				{
					UnitPoint[] array = list2[0].ShapeParam.Points;
					if (drawObject2.ObjectType == CommonEnums.eShape.Curve && (drawObject2.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject.ShapeParam.Points[0];
					}
					list2[0].ShapeParam.Points = array;
				}
				if (list2.Count == 2)
				{
					list.Add(list2[0]);
				}
				else if (list2.Count > 2)
				{
					for (int i = 0; i < list2.Count - 1; i++)
					{
						list.Add(list2[i]);
					}
				}
				drawObject = list2.Last();
				if (num2 == 0)
				{
					IDrawObject drawObject4 = list.First();
					UnitPoint[] array2 = drawObject4.ShapeParam.Points;
					if (drawObject4.ObjectType == CommonEnums.eShape.Curve && (drawObject4.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject.ShapeParam.Points[0];
					}
					drawObject4.ShapeParam.Points = array2;
				}
				num++;
				continue;
			}
			return list;
		}
		return null;
	}

	private static List<IDrawObject> Offset(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0, bool bool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		if (drawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop))
		{
			return smethod_14(offsetShape_0, closeShapeTool_0);
		}
		if (drawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop))
		{
			List<IDrawObject> list = new List<IDrawObject>();
			for (int num = 0; num < drawingObjects.Count; num++)
			{
				if (drawingObjects[num].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					IDrawObject drawObject = drawingObjects[num].Clone();
					OperationInfo operationMode = new OperationInfo(drawObject.OperationMode.Mode);
					switch (drawObject.ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
						CurveParameter curveParameter_ = new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.EndAngle, curveParameter.StartAngle);
						drawObject = CurveTool.GetCurve(curveParameter_);
						break;
					}
					case CommonEnums.eShape.Line:
						drawObject.ShapeParam.ChangeParameterOrder();
						break;
					case CommonEnums.eShape.Arc:
					{
						ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter;
						CurveParameter curveParameter_ = new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
						drawObject = CurveTool.GetCurve(curveParameter_);
						break;
					}
					}
					drawObject.OperationMode = operationMode;
					list.Add(drawObject);
				}
				else
				{
					if (list.Count <= 0)
					{
						continue;
					}
					int num2 = num - 1;
					int num3 = num2 - list.Count + 1;
					list.Reverse();
					foreach (IDrawObject item in list)
					{
						drawingObjects[num3] = item;
						num3++;
					}
					list.Clear();
				}
			}
		}
		List<IDrawObject> list2 = new List<IDrawObject>();
		for (int num4 = 0; num4 < drawingObjects.Count; num4++)
		{
			IDrawObject drawObject2 = drawingObjects[num4];
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list4.Add(polylinePoints2[0]);
					polylinePoints2 = list4.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list5 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list5.ToArray();
				list2.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject2;
				if (arcTool.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
				goto default;
			}
			default:
				list2.Add(drawObject2);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.Ellipse:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list3.Add(polylinePoints[0]);
					polylinePoints = list3.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list2.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list2);
		if (closedShapes.Count == 0)
		{
			return null;
		}
		CloseShapeTool closeShapeTool = closedShapes.First();
		list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			IDrawObject drawObject2 = list2[num5];
			if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool2 = (ArcTool)drawObject2;
				if (!(arcTool2.ArcParam.SweepAngle < 0.001))
				{
					drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
					list2[num5] = drawObject2;
				}
			}
		}
		ArrangeShapesInStartEndFormat(ref list2);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list2);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list2);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list2);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list2, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num6 = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list6 = new List<IDrawObject>();
			for (int num7 = 0; num7 < num6; num7++)
			{
				list6.Add(list2[0].Clone());
				list2.RemoveAt(0);
			}
			list2.AddRange(list6);
		}
		List<IDrawObject> list7 = new List<IDrawObject>();
		for (int num8 = 0; num8 < list2.Count; num8++)
		{
			list7.Add(list2[num8].Clone());
		}
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(list2.ToList());
		for (int num9 = 0; num9 < list2.Count; num9++)
		{
			switch (list2[num9].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_2 = (CurveParameter)list2[num9].ShapeParam;
				curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_2.Radius > 0.0)
				{
					list2[num9].ShapeParam = curveParameter_2;
					break;
				}
				LineTool lineTool = (LineTool)(list2[num9] = ArcHelper.GetTangentLineAtBisectorAngle(list7[num9] as CurveTool));
				list7[num9] = lineTool.Clone();
				num9--;
				break;
			}
			case CommonEnums.eShape.Line:
				list2[num9].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list2[num9].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				break;
			}
		}
		if (list2.Count < 2)
		{
			return null;
		}
		if (list2.Count == 2)
		{
			IDrawObject drawObject3 = list2[0];
			IDrawObject drawObject4 = list2[1];
			if (drawObject3.ObjectType == CommonEnums.eShape.Line && drawObject4.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject5 = null;
		List<IDrawObject> list_ = new List<IDrawObject>();
		List<IDrawObject> list8 = null;
		int num10 = 0;
		while (true)
		{
			if (num10 < list2.Count)
			{
				int num11 = (num10 + 1) % list2.Count;
				IDrawObject drawObject6 = list2[num10];
				IDrawObject drawObject7 = list2[num11];
				if (drawObject6.ObjectType == CommonEnums.eShape.Line && drawObject7.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
					LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					LineParameter lineParameter = (LineParameter)list7[num10].ShapeParam;
					list8 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject6.ObjectType == CommonEnums.eShape.Line && drawObject7.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject6.ShapeParam);
					CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					LineParameter lineParameter2 = (LineParameter)list7[num10].ShapeParam;
					list8 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject6.ObjectType == CommonEnums.eShape.Curve && drawObject7.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
					LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					CurveParameter curveParameter2 = (CurveParameter)list7[num10].ShapeParam;
					list8 = ((drawObject5 == null) ? MeetCurveLine(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject5 as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection));
				}
				else if (drawObject6.ObjectType == CommonEnums.eShape.Curve && drawObject7.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject6.ShapeParam);
					CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					CurveParameter curveParameter3 = (CurveParameter)list7[num10].ShapeParam;
					list8 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
				}
				else if (drawObject6.ObjectType == CommonEnums.eShape.Circle && drawObject7.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list8 == null)
					{
						list8 = new List<IDrawObject>();
					}
					list8.Add(drawObject6);
					list8.Add(drawObject7);
				}
				if (list8 == null || list8.Count <= 0)
				{
					break;
				}
				if (num10 > 0)
				{
					UnitPoint[] array = list8[0].ShapeParam.Points;
					if (drawObject6.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject6.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject5.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject5.ShapeParam.Points[0];
					}
					list8[0].ShapeParam.Points = array;
				}
				if (list8.Count == 2)
				{
					list_.Add(list8[0]);
				}
				else if (list8.Count > 2)
				{
					for (int num12 = 0; num12 < list8.Count - 1; num12++)
					{
						list_.Add(list8[num12]);
					}
				}
				drawObject5 = list8.Last();
				if (num11 == 0)
				{
					IDrawObject drawObject8 = list_.First();
					UnitPoint[] array2 = drawObject8.ShapeParam.Points;
					if (drawObject8.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject5.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject5.ShapeParam.Points[0];
					}
					drawObject8.ShapeParam.Points = array2;
				}
				num10++;
				continue;
			}
			if (offsetShape_0.CanResolveLoop)
			{
				ResolveLoops(ref list_);
			}
			for (int num13 = 0; num13 < list_.Count; num13++)
			{
				IDrawObject drawObject9 = list_[num13];
				if (drawObject9.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParameter4 = (CurveParameter)drawObject9.ShapeParam;
					if (curveParameter4.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						curveParameter4.ChangeParameterOrder();
					}
					IDrawObject drawObject10 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
					{
						IsGenerated = curveParameter4.IsGenerated,
						IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
						IsLastCut = curveParameter4.IsLastCut,
						CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
					});
					drawObject10.OperationMode = new OperationInfo(drawObject9.OperationMode.Mode);
					list_[num13] = drawObject10;
				}
			}
			return list_;
		}
		return null;
	}

	private static List<IDrawObject> smethod_14(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		List<List<IDrawObject>> list = new List<List<IDrawObject>>();
		if (list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop))
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int num = 0; num < list_0.Count; num++)
			{
				if (list_0[num].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					IDrawObject drawObject = list_0[num].Clone();
					OperationInfo operationMode = new OperationInfo(drawObject.OperationMode.Mode);
					switch (drawObject.ObjectType)
					{
					case CommonEnums.eShape.Line:
						drawObject.ShapeParam.ChangeParameterOrder();
						break;
					case CommonEnums.eShape.Arc:
					{
						ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter;
						CurveParameter curveParameter_ = new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
						drawObject = CurveTool.GetCurve(curveParameter_);
						break;
					}
					}
					drawObject.OperationMode = operationMode;
					list2.Add(drawObject);
					if (num != list_0.Count - 1)
					{
						continue;
					}
					int num2 = num;
					int num3 = num2 - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item in list2)
					{
						list_0[num3] = item;
						num3++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list3 = list2.Skip(1).Take(3).ToList();
						list3.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						list.Add(list3);
					}
					list2.Clear();
				}
				else
				{
					if (list2.Count <= 0)
					{
						continue;
					}
					int num4 = num - 1;
					int num5 = num4 - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item2 in list2)
					{
						list_0[num5] = item2;
						num5++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						num -= list2.Count + 1;
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list4 = list2.Skip(1).Take(3).ToList();
						list4.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						num -= list4.Count + 1;
						list.Add(list4);
					}
					list2.Clear();
				}
			}
		}
		List<List<IDrawObject>> list5 = new List<List<IDrawObject>>();
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			List<IDrawObject> list6 = list[num6];
			list6.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
			});
			CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6);
			List<IDrawObject> list7 = Offset(offsetShape_0, closeShapeTool_1, offsetShape_0.CanResolveLoop);
			if (list7 == null)
			{
				continue;
			}
			List<IDrawObject> list8 = list7;
			for (int num7 = 0; num7 < list8.Count; num7++)
			{
				IDrawObject drawObject2 = list8[num7];
				if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
				{
					ArcTool arcTool = (ArcTool)drawObject2;
					drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
				}
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
				list8[num7] = drawObject2;
			}
			list5.Add(list8);
		}
		List<IDrawObject> list9 = new List<IDrawObject>();
		for (int num8 = 0; num8 < list_0.Count; num8++)
		{
			IDrawObject drawObject3 = list_0[num8];
			switch (drawObject3.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list11 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list11.Add(polylinePoints2[0]);
					polylinePoints2 = list11.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list12 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list12.ToArray();
				list9.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool2 = (ArcTool)drawObject3;
				if (arcTool2.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
				goto default;
			}
			default:
				list9.Add(drawObject3);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list10 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list10.Add(polylinePoints[0]);
					polylinePoints = list10.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list9.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list9);
		if (closedShapes.Count == 0)
		{
			return null;
		}
		CloseShapeTool closeShapeTool = closedShapes.First();
		list9 = closeShapeTool.CloseShapeParam.DrawingObjects;
		for (int num9 = 0; num9 < list9.Count; num9++)
		{
			IDrawObject drawObject3 = list9[num9];
			if (drawObject3.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool3 = (ArcTool)drawObject3;
				if (!(arcTool3.ArcParam.SweepAngle < 0.001))
				{
					drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.StartPoint, arcTool3.ArcParam.EndPoint, arcTool3.ArcParam.Direction));
					list9[num9] = drawObject3;
				}
			}
		}
		ArrangeShapesInStartEndFormat(ref list9);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list9);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list9);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list9);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list9);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list9, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num10 = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list13 = new List<IDrawObject>();
			for (int num11 = 0; num11 < num10; num11++)
			{
				list13.Add(list9[0].Clone());
				list9.RemoveAt(0);
			}
			list9.AddRange(list13);
		}
		List<IDrawObject> list14 = new List<IDrawObject>();
		for (int num12 = 0; num12 < list9.Count; num12++)
		{
			list14.Add(list9[num12].Clone());
		}
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(list9.ToList());
		for (int num13 = 0; num13 < list9.Count; num13++)
		{
			switch (list9[num13].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_2 = (CurveParameter)list9[num13].ShapeParam;
				curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_2.Radius > 0.0)
				{
					list9[num13].ShapeParam = curveParameter_2;
					break;
				}
				CurveParameter curveParameter = list14[num13].ShapeParam as CurveParameter;
				LineTool lineTool = (LineTool)(list9[num13] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
				list14[num13] = lineTool.Clone();
				num13--;
				break;
			}
			case CommonEnums.eShape.Line:
				list9[num13].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list9[num13].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				break;
			}
		}
		if (list9.Count < 2)
		{
			return null;
		}
		if (list9.Count == 2)
		{
			IDrawObject drawObject4 = list9[0];
			IDrawObject drawObject5 = list9[1];
			if (drawObject4.ObjectType == CommonEnums.eShape.Line && drawObject5.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject6 = null;
		List<IDrawObject> list_1 = new List<IDrawObject>();
		List<IDrawObject> list15 = null;
		int num14 = 0;
		while (true)
		{
			if (num14 < list9.Count)
			{
				int num15 = (num14 + 1) % list9.Count;
				IDrawObject drawObject7 = list9[num14];
				IDrawObject drawObject8 = list9[num15];
				if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					LineParameter lineParameter = (LineParameter)list14[num14].ShapeParam;
					list15 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					LineParameter lineParameter2 = (LineParameter)list14[num14].ShapeParam;
					list15 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					CurveParameter curveParameter2 = (CurveParameter)list14[num14].ShapeParam;
					list15 = ((drawObject6 == null) ? MeetCurveLine(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject6 as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection));
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					CurveParameter curveParameter3 = (CurveParameter)list14[num14].ShapeParam;
					list15 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Circle && drawObject8.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list15 == null)
					{
						list15 = new List<IDrawObject>();
					}
					list15.Add(drawObject7);
					list15.Add(drawObject8);
				}
				if (list15 == null || list15.Count <= 0)
				{
					break;
				}
				if (num14 > 0)
				{
					UnitPoint[] array = list15[0].ShapeParam.Points;
					if (drawObject7.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject6.ShapeParam.Points[0];
					}
					list15[0].ShapeParam.Points = array;
				}
				if (list15.Count == 2)
				{
					list_1.Add(list15[0]);
				}
				else if (list15.Count > 2)
				{
					for (int num16 = 0; num16 < list15.Count - 1; num16++)
					{
						list_1.Add(list15[num16]);
					}
				}
				drawObject6 = list15.Last();
				if (num15 == 0)
				{
					IDrawObject drawObject9 = list_1.First();
					UnitPoint[] array2 = drawObject9.ShapeParam.Points;
					if (drawObject9.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject6.ShapeParam.Points[0];
					}
					drawObject9.ShapeParam.Points = array2;
				}
				num14++;
				continue;
			}
			ResolveLoops(ref list_1);
			for (int num17 = 0; num17 < list_1.Count; num17++)
			{
				IDrawObject drawObject10 = list_1[num17];
				if (drawObject10.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParameter4 = (CurveParameter)drawObject10.ShapeParam;
					if (curveParameter4.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						curveParameter4.ChangeParameterOrder();
					}
					list_1[num17] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
					{
						IsGenerated = curveParameter4.IsGenerated,
						IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
						IsLastCut = curveParameter4.IsLastCut,
						CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
					});
				}
			}
			list5.ForEach((List<IDrawObject> collection) =>
			{
				list_1.AddRange(collection);
			});
			return list_1;
		}
		return null;
	}

	private static CloseShapeTool smethod_15(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		List<List<IDrawObject>> list = new List<List<IDrawObject>>();
		if (list_0.Any((IDrawObject drawObject11) => drawObject11.OperationMode.Mode == CommonEnums.eOperationMode.Loop))
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int num = 0; num < list_0.Count; num++)
			{
				if (list_0[num].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					IDrawObject drawObject = list_0[num].Clone();
					OperationInfo operationMode = new OperationInfo(drawObject.OperationMode.Mode);
					switch (drawObject.ObjectType)
					{
					case CommonEnums.eShape.Line:
						drawObject.ShapeParam.ChangeParameterOrder();
						break;
					case CommonEnums.eShape.Arc:
					{
						ArcParameter arcParameter = drawObject.ShapeParam as ArcParameter;
						CurveParameter curveParameter_ = new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndAngle, arcParameter.StartAngle);
						drawObject = CurveTool.GetCurve(curveParameter_);
						break;
					}
					}
					drawObject.OperationMode = operationMode;
					list2.Add(drawObject);
					if (num != list_0.Count - 1)
					{
						continue;
					}
					int num2 = num;
					int num3 = num2 - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item in list2)
					{
						list_0[num3] = item;
						num3++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject item) =>
						{
							list_0.Remove(item);
						});
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list3 = list2.Skip(1).Take(3).ToList();
						list3.ForEach((IDrawObject item) =>
						{
							list_0.Remove(item);
						});
						list.Add(list3);
					}
					list2.Clear();
				}
				else
				{
					if (list2.Count <= 0)
					{
						continue;
					}
					int num4 = num - 1;
					int num5 = num4 - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item2 in list2)
					{
						list_0[num5] = item2;
						num5++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject item) =>
						{
							list_0.Remove(item);
						});
						num -= list2.Count + 1;
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list4 = list2.Skip(1).Take(3).ToList();
						list4.ForEach((IDrawObject item) =>
						{
							list_0.Remove(item);
						});
						num -= list4.Count + 1;
						list.Add(list4);
					}
					list2.Clear();
				}
			}
		}
		List<List<IDrawObject>> list5 = new List<List<IDrawObject>>();
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			List<IDrawObject> list6 = list[num6];
			list6.ForEach((IDrawObject drawObject11) =>
			{
				drawObject11.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
			});
			CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6);
			List<IDrawObject> list7 = Offset(offsetShape_0, closeShapeTool_1, offsetShape_0.CanResolveLoop);
			if (list7 == null)
			{
				continue;
			}
			List<IDrawObject> list8 = list7;
			for (int num7 = 0; num7 < list8.Count; num7++)
			{
				IDrawObject drawObject2 = list8[num7];
				if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
				{
					ArcTool arcTool = (ArcTool)drawObject2;
					drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
				}
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
				list8[num7] = drawObject2;
			}
			list5.Add(list8);
		}
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int num8 = 0; num8 < list_0.Count; num8++)
		{
			IDrawObject drawObject3 = list_0[num8];
			switch (drawObject3.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list10 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list10.Add(polylinePoints2[0]);
					polylinePoints2 = list10.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list11 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list11.ToArray();
				list_1.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool2 = (ArcTool)drawObject3;
				if (arcTool2.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool2.ArcParam.CenterPoint, arcTool2.ArcParam.Radius, arcTool2.ArcParam.StartPoint, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction));
				goto default;
			}
			default:
				list_1.Add(drawObject3);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list9 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list9.Add(polylinePoints[0]);
					polylinePoints = list9.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		for (int num9 = 0; num9 < list_1.Count; num9++)
		{
			IDrawObject drawObject3 = list_1[num9];
			if (drawObject3.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool3 = (ArcTool)drawObject3;
				if (!(arcTool3.ArcParam.SweepAngle < 0.001))
				{
					drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool3.ArcParam.CenterPoint, arcTool3.ArcParam.Radius, arcTool3.ArcParam.StartPoint, arcTool3.ArcParam.EndPoint, arcTool3.ArcParam.Direction));
					list_1[num9] = drawObject3;
				}
			}
		}
		ArrangeShapesInStartEndFormat(ref list_1);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_1);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list_1);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list_1);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_1, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num10 = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list12 = new List<IDrawObject>();
			for (int num11 = 0; num11 < num10; num11++)
			{
				list12.Add(list_1[0].Clone());
				list_1.RemoveAt(0);
			}
			list_1.AddRange(list12);
		}
		List<IDrawObject> list13 = new List<IDrawObject>();
		for (int num12 = 0; num12 < list_1.Count; num12++)
		{
			list13.Add(list_1[num12].Clone());
		}
		for (int num13 = 0; num13 < list_1.Count; num13++)
		{
			switch (list_1[num13].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_2 = (CurveParameter)list_1[num13].ShapeParam;
				curveParameter_2 = OffsetHelper.OffsetCurve(curveParameter_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_2.Radius > 0.0)
				{
					list_1[num13].ShapeParam = curveParameter_2;
					break;
				}
				CurveParameter curveParameter = list13[num13].ShapeParam as CurveParameter;
				LineTool lineTool = (LineTool)(list_1[num13] = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint)));
				list13[num13] = lineTool.Clone();
				num13--;
				break;
			}
			case CommonEnums.eShape.Line:
				list_1[num13].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_1[num13].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				break;
			}
		}
		if (list_1.Count < 2)
		{
			return null;
		}
		if (list_1.Count == 2)
		{
			IDrawObject drawObject4 = list_1[0];
			IDrawObject drawObject5 = list_1[1];
			if (drawObject4.ObjectType == CommonEnums.eShape.Line && drawObject5.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject6 = null;
		List<IDrawObject> list_2 = new List<IDrawObject>();
		List<IDrawObject> list14 = null;
		int num14 = 0;
		CloseShapeTool closeShapeTool_2;
		while (true)
		{
			if (num14 < list_1.Count)
			{
				int num15 = (num14 + 1) % list_1.Count;
				IDrawObject drawObject7 = list_1[num14];
				IDrawObject drawObject8 = list_1[num15];
				if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					LineParameter lineParameter = (LineParameter)list13[num14].ShapeParam;
					list14 = MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					LineParameter lineParameter2 = (LineParameter)list13[num14].ShapeParam;
					list14 = MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					CurveParameter curveParameter2 = (CurveParameter)list13[num14].ShapeParam;
					list14 = ((drawObject6 == null) ? MeetCurveLine(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject6 as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection));
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					CurveParameter curveParameter3 = (CurveParameter)list13[num14].ShapeParam;
					list14 = MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Circle && drawObject8.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list14 == null)
					{
						list14 = new List<IDrawObject>();
					}
					list14.Add(drawObject7);
					list14.Add(drawObject8);
				}
				if (list14 == null || list14.Count <= 0)
				{
					break;
				}
				if (num14 > 0)
				{
					UnitPoint[] array = list14[0].ShapeParam.Points;
					if (drawObject7.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject6.ShapeParam.Points[0];
					}
					list14[0].ShapeParam.Points = array;
				}
				if (list14.Count == 2)
				{
					list_2.Add(list14[0]);
				}
				else if (list14.Count > 2)
				{
					for (int num16 = 0; num16 < list14.Count - 1; num16++)
					{
						list_2.Add(list14[num16]);
					}
				}
				drawObject6 = list14.Last();
				if (num15 == 0)
				{
					IDrawObject drawObject9 = list_2.First();
					UnitPoint[] array2 = drawObject9.ShapeParam.Points;
					if (drawObject9.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject6.ShapeParam.Points[0];
					}
					drawObject9.ShapeParam.Points = array2;
				}
				num14++;
				continue;
			}
			ResolveLoops(ref list_2);
			for (int num17 = 0; num17 < list_2.Count; num17++)
			{
				IDrawObject drawObject10 = list_2[num17];
				if (drawObject10.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParameter4 = (CurveParameter)drawObject10.ShapeParam;
					if (curveParameter4.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						curveParameter4.ChangeParameterOrder();
					}
					list_2[num17] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle)
					{
						IsGenerated = curveParameter4.IsGenerated,
						IsConvertedToNormal = curveParameter4.IsConvertedToNormal,
						IsLastCut = curveParameter4.IsLastCut,
						CutEdgeNotCutEdgeInfo = curveParameter4.CutEdgeNotCutEdgeInfo.Clone()
					});
				}
			}
			IDrawObject idrawObject_ = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(new UnitPoint(0.0, 0.0), 1.0));
			closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
			closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
			list5.ForEach((List<IDrawObject> collection) =>
			{
				closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(collection);
			});
			closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(list_2);
			return closeShapeTool_2;
		}
		return null;
	}

	public static CloseShapeTool OffsetCloseShapeForMovingPartOnly(double double_1, CloseShapeTool closeShapeTool_0)
	{
		OffsetShape offsetShape = new OffsetShape();
		offsetShape.OffsetBy = double_1;
		offsetShape.OffsetInside = !closeShapeTool_0.IsOuterShape;
		offsetShape.CanResolveLoop = false;
		OffsetShape offsetShape_ = offsetShape;
		CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
		return smethod_15(offsetShape_, closeShapeTool_1);
	}

	public static List<IDrawObject> ConvertShapesToLinesAndCurvesCAD(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject idrawObject_0 in list_0)
		{
			switch (idrawObject_0.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				IDrawObject item = idrawObject_0;
				list.Add(item);
				continue;
			}
			case CommonEnums.eShape.Line:
			{
				IDrawObject item = idrawObject_0;
				list.Add(item);
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				IDrawObject item = idrawObject_0;
				list.Add(item);
				continue;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)idrawObject_0;
				IDrawObject item = ArcHelper.ConvertArcToCurve(arcTool_);
				list.Add(item);
				continue;
			}
			case CommonEnums.eShape.Rectangle:
			{
				UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
				List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
				lines.ForEach((IDrawObject drawObject) =>
				{
					drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
					drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
					drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
					drawObject.OperationMode = idrawObject_0.OperationMode;
					drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
				});
				list.AddRange(lines);
				continue;
			}
			case CommonEnums.eShape.Ellipse:
			{
				IDrawObject item = idrawObject_0;
				list.Add(item);
				continue;
			}
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
				for (int i = 0; i < points.Length - 1; i++)
				{
					IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(points[i], points[i + 1]));
					item.OperationMode = idrawObject_0.OperationMode;
					item.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
					item.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
					item.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
					item.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
					list.Add(item);
				}
				continue;
			}
			case CommonEnums.eShape.Polygon:
			{
				List<UnitPoint> list2 = idrawObject_0.GetPolylinePoints(isAllPoints: true).ToList();
				list2.Add(new UnitPoint(list2[0]));
				List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
				lines2.ForEach((IDrawObject drawObject) =>
				{
					drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
					drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
					drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
					drawObject.OperationMode = idrawObject_0.OperationMode;
					drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
				});
				list.AddRange(lines2);
				continue;
			}
			case CommonEnums.eShape.Arc3:
			{
				Arc3Tool arc3Tool = (Arc3Tool)idrawObject_0;
				ArcTool arc = ArcTool.GetArc(arc3Tool.Arc3Param.GetArcParameter());
				IDrawObject item = ArcHelper.ConvertArcToCurve(arc);
				list.Add(item);
				continue;
			}
			}
			UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
			if (polylinePoints2.Length > 0)
			{
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list3 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list3.Add(polylinePoints2[0]);
					polylinePoints2 = list3.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
				lines3.ForEach((IDrawObject drawObject) =>
				{
					drawObject.ShapeParam.IsGenerated = idrawObject_0.ShapeParam.IsGenerated;
					drawObject.ShapeParam.IsConvertedToNormal = idrawObject_0.ShapeParam.IsConvertedToNormal;
					drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
					drawObject.OperationMode = idrawObject_0.OperationMode;
					drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
				});
				list.AddRange(lines3);
			}
		}
		return list;
	}

	public static List<IDrawObject> ConvertShapesToLinesAndCurves(List<IDrawObject> list_0)
	{
		return ConvertShapesToLineCurveCirclEllipseOnly(list_0);
	}

	public static List<IDrawObject> ConvertShapesToLineCurveCirclEllipseOnly(List<IDrawObject> list_0, bool bool_0 = true, bool bool_1 = false)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject idrawObject_0 in list_0)
		{
			switch (idrawObject_0.ObjectType)
			{
			case CommonEnums.eShape.Arc3:
			{
				ArcTool arc = ArcTool.GetArc((idrawObject_0.ShapeParam as Arc3Parameter).GetArcParameter());
				IDrawObject iDrawForCAM = (bool_1 ? ArcHelper.ConvertArcToCurve(arc, bool_0: true) : ArcHelper.ConvertArcToCurve(arc));
				list.Add(iDrawForCAM);
				continue;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)idrawObject_0;
				IDrawObject iDrawForCAM = (bool_1 ? ArcHelper.ConvertArcToCurve(arcTool_, bool_0: true) : ArcHelper.ConvertArcToCurve(arcTool_));
				list.Add(iDrawForCAM);
				continue;
			}
			case CommonEnums.eShape.Rectangle:
			{
				UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
				List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
				lines.ForEach((IDrawObject drawObject) =>
				{
					drawObject.SetProperties(idrawObject_0);
				});
				list.AddRange(lines);
				continue;
			}
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] points = ((PolyLineTool)idrawObject_0).PolyLineParam.Points;
				for (int num = 0; num < points.Length - 1; num++)
				{
					IDrawObject iDrawForCAM = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(points[num], points[num + 1]));
					iDrawForCAM.SetProperties(idrawObject_0);
					list.Add(iDrawForCAM);
				}
				continue;
			}
			case CommonEnums.eShape.Polygon:
			{
				List<UnitPoint> list2 = idrawObject_0.GetPolylinePoints(isAllPoints: true).ToList();
				list2.Add(new UnitPoint(list2[0]));
				List<IDrawObject> lines2 = PolyLineTool.GetLines(list2);
				lines2.ForEach((IDrawObject drawObject) =>
				{
					drawObject.SetProperties(idrawObject_0);
				});
				list.AddRange(lines2);
				continue;
			}
			case CommonEnums.eShape.JoinTool:
			{
				List<IDrawObject> drawingObjects = (idrawObject_0 as JoinTool).JointToolParameter.DrawingObjects;
				list.AddRange(ConvertShapesToLineCurveCirclEllipseOnly(drawingObjects, bool_0, bool_1));
				continue;
			}
			case CommonEnums.eShape.Point:
			{
				IDrawObject iDrawForCAM = (idrawObject_0 as PointTool).GetIDrawForCAM();
				list.Add(iDrawForCAM);
				continue;
			}
			case CommonEnums.eShape.Line:
			case CommonEnums.eShape.Circle:
			case CommonEnums.eShape.Curve:
				list.Add(idrawObject_0);
				continue;
			}
			if (idrawObject_0 is EllipseTool)
			{
				EllipseTool ellipseTool = idrawObject_0 as EllipseTool;
				if (ellipseTool.EllipseParam.IsFullEllipse && !bool_0)
				{
					IDrawObject iDrawForCAM = idrawObject_0;
					list.Add(iDrawForCAM);
					continue;
				}
			}
			UnitPoint[] polylinePoints2 = idrawObject_0.GetPolylinePoints(isAllPoints: true);
			if (polylinePoints2.Length > 0)
			{
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list3 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list3.Add(polylinePoints2[0]);
					polylinePoints2 = list3.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<IDrawObject> lines3 = PolyLineTool.GetLines(polylinePoints2);
				lines3.ForEach((IDrawObject drawObject) =>
				{
					drawObject.SetProperties(idrawObject_0);
				});
				list.AddRange(lines3);
			}
		}
		return list;
	}

	public static List<IDrawObject> ConvertShapesToLinesAndCurves(List<IDrawObject> list_0, bool bool_0)
	{
		if (!bool_0)
		{
			return ConvertShapesToLinesAndCurves(list_0);
		}
		return ConvertShapesToLineCurveCirclEllipseOnly(list_0, bool_0: true, bool_0);
	}

	public static CommonEnums.eArc3PDirection GetDirection(IDrawObject idrawObject_0)
	{
		UnitPoint[] array = idrawObject_0.GetPolylinePoints(isAllPoints: true);
		if (array.First().IsEqual(array.Last()))
		{
			array = array.Take(array.Length - 1).ToArray();
		}
		CommonEnums.eRotationDirection direction = HitUtil.GetDirection(array);
		if (direction != CommonEnums.eRotationDirection.CW)
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		return CommonEnums.eArc3PDirection.kCW;
	}

	public static CommonEnums.eArc3PDirection GetDirection(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		UnitPoint[] array = GetShapePoints(list_0).ToArray();
		if (array.First().IsEqual(array.Last()))
		{
			array = array.Take(array.Length - 1).ToArray();
		}
		CommonEnums.eRotationDirection direction = HitUtil.GetDirection(array);
		if (direction != CommonEnums.eRotationDirection.CW)
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		return CommonEnums.eArc3PDirection.kCW;
	}

	public static CommonEnums.eArc3PDirection GetDirection(List<IDrawObject> list_0, List<CommonEnums.eOperationMode> list_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list = ((list_1 == null || list_1.Count <= 0) ? list_0 : list_0.Where((IDrawObject idrawObject_0) => list_1.Any((CommonEnums.eOperationMode eOperationMode_0) => idrawObject_0.OperationMode.Mode != eOperationMode_0)).ToList());
		UnitPoint[] unitPoint_ = GetShapePoints(list).ToArray();
		CommonEnums.eRotationDirection direction = HitUtil.GetDirection(unitPoint_);
		if (direction != CommonEnums.eRotationDirection.CW)
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		return CommonEnums.eArc3PDirection.kCW;
	}

	public static CommonEnums.eArc3PDirection GetShapeDirection(List<IDrawObject> list_0, List<CommonEnums.eOperationMode> list_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list = ((list_1 == null || list_1.Count <= 0) ? list_0 : list_0.Where((IDrawObject idrawObject_0) => list_1.Any((CommonEnums.eOperationMode eOperationMode_0) => idrawObject_0.OperationMode.Mode != eOperationMode_0)).ToList());
		UnitPoint[] unitPoint_ = GetShapePointsForDirection(list).ToArray();
		CommonEnums.eRotationDirection direction = HitUtil.GetDirection(unitPoint_);
		if (direction != CommonEnums.eRotationDirection.CW)
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		return CommonEnums.eArc3PDirection.kCW;
	}

	public static IEnumerable<UnitPoint> GetShapePointsForDirection(List<IDrawObject> list_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (UnitPoint[] item in list_0.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolyLinePointsForDirection()))
		{
			if (list.Count > 0)
			{
				list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
			}
			else
			{
				list.AddRange(item);
			}
		}
		return list;
	}

	public static CommonEnums.eArc3PDirection GetDirection(IEnumerable<UnitPoint> ienumerable_0)
	{
		CommonEnums.eRotationDirection direction = HitUtil.GetDirection(ienumerable_0.ToArray());
		if (direction != CommonEnums.eRotationDirection.CW)
		{
			return CommonEnums.eArc3PDirection.kCCW;
		}
		return CommonEnums.eArc3PDirection.kCW;
	}

	public static IEnumerable<UnitPoint> GetShapePoints(List<IDrawObject> list_0)
	{
		return GetShapePoints(list_0, bool_0: true);
	}

	public static IEnumerable<UnitPoint> GetShapePoints(List<IDrawObject> list_0, bool bool_0 = false)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (UnitPoint[] item in list_0.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(bool_0)))
		{
			if (list.Count > 0)
			{
				list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
			}
			else
			{
				list.AddRange(item);
			}
		}
		return list;
	}

	public static void ReverseShapes(ref List<IDrawObject> list_0)
	{
		list_0.Reverse();
		for (int i = 0; i < list_0.Count; i++)
		{
			list_0[i].ShapeParam.ChangeParameterOrder();
		}
	}

	public static double GetShapeAngle(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
	{
		double num = 0.0;
		switch (idrawObject_0.ObjectType)
		{
		default:
		{
			LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
			num = LineHelper.LineAngleR(lineParameter.StartPoint, unitPoint_0, 0.0);
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParameter = (CircleParameter)idrawObject_0.ShapeParam;
			num = LineHelper.LineAngleR(circleParameter.CenterPoint, unitPoint_0, 0.0);
			break;
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			num = LineHelper.LineAngleR(curveParameter.CenterPoint, unitPoint_0, 0.0);
			break;
		}
		}
		return ConversionHelper.RadiansToDegrees(num);
	}

	public static double GetShapeAngle(IDrawObject idrawObject_0)
	{
		double num = 0.0;
		switch (idrawObject_0.ObjectType)
		{
		default:
		{
			LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
			num = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0);
			goto case CommonEnums.eShape.Circle;
		}
		case CommonEnums.eShape.Circle:
			return ConversionHelper.RadiansToDegrees(num);
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
			return curveParameter.EndAngle - 90.0;
		}
		}
	}

	public static void ConnectShapes(ref List<IDrawObject> list_0)
	{
		ArrangeShapesInStartEndFormat(ref list_0);
	}

	public static List<IDrawObject> ConvertCurveToArc(List<IDrawObject> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Curve)
			{
				list_0[i] = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
			}
		}
		return list_0;
	}

	public static void ConvertCurveToArc(List<IDrawObject> list_0, bool bool_0)
	{
		if (!bool_0)
		{
			ConvertCurveToArc(list_0);
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Curve)
			{
				string id = drawObject.Id;
				list_0[i] = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
				list_0[i].Id = id;
			}
		}
	}

	public static List<IDrawObject> ConvertArcToCurve(List<IDrawObject> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Arc)
			{
				list_0[i] = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
			}
		}
		return list_0;
	}

	public static void ConvertArcToCurve(List<IDrawObject> list_0, bool bool_0)
	{
		if (!bool_0)
		{
			ConvertArcToCurve(list_0);
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Arc)
			{
				string id = drawObject.Id;
				list_0[i] = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
				list_0[i].Id = id;
			}
		}
	}

	public static PathGeometry GetShapePathGeometry(CAMShapeTool camshapeTool_0)
	{
		PathGeometry pathGeometry_0 = new PathGeometry();
		pathGeometry_0.AddGeometry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry);
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			pathGeometry_0.AddGeometry(closeShapeTool_0.CloseShapeGeometry);
		});
		camshapeTool_0.CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			PathFigure iDrawPathFigure = GetIDrawPathFigure(idrawObject_0);
			iDrawPathFigure.IsClosed = false;
			iDrawPathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(iDrawPathFigure);
		});
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		});
		return pathGeometry_0;
	}

	public static PathGeometry GetShapePathGeometry_Backup_21May2014(CAMShapeTool camshapeTool_0)
	{
		PathGeometry pathGeometry_0 = new PathGeometry();
		pathGeometry_0.Figures.Add(GetCloseShapePathFigure(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer));
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			pathGeometry_0.Figures.Add(GetCloseShapePathFigure(closeShapeTool_0));
		});
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_0.Figures.Add(closeShapePathFigure);
		});
		return pathGeometry_0;
	}

	public static PathGeometry GetShapePathGeometry(CAMShapeTool camshapeTool_0, ref PathGeometry pathGeometry_0, ref PathGeometry pathGeometry_1)
	{
		PathGeometry pathGeometry_2 = new PathGeometry();
		PathGeometry pathGeometry_3 = new PathGeometry();
		PathGeometry pathGeometry_4 = new PathGeometry();
		pathGeometry_2.Figures.Add(GetCloseShapePathFigure(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer));
		camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			pathGeometry_2.Figures.Add(GetCloseShapePathFigure(closeShapeTool_0));
		});
		camshapeTool_0.CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_3.Figures.Add(closeShapePathFigure);
		});
		camshapeTool_0.CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			PathFigure closeShapePathFigure = GetCloseShapePathFigure(closeShapeTool_0);
			closeShapePathFigure.IsClosed = false;
			closeShapePathFigure.IsFilled = false;
			pathGeometry_4.Figures.Add(closeShapePathFigure);
		});
		pathGeometry_0 = pathGeometry_3;
		pathGeometry_1 = pathGeometry_4;
		return pathGeometry_2;
	}

	public static PathFigure GetCloseShapePathFigure(CloseShapeTool closeShapeTool_0)
	{
		UnitPoint[] polylinePoints = closeShapeTool_0.GetPolylinePoints(isAllPoints: true);
		List<System.Windows.Point> list = polylinePoints.Select((UnitPoint unitPoint_0) => new System.Windows.Point(unitPoint_0.Point.X, unitPoint_0.Point.Y)).ToList();
		PolyLineSegment value = new PolyLineSegment(list, isStroked: true);
		PathFigure pathFigure = new PathFigure();
		pathFigure.StartPoint = list[0];
		PathFigure pathFigure2 = pathFigure;
		pathFigure2.Segments.Add(value);
		return pathFigure2;
	}

	public static PathFigure GetIDrawPathFigure(IDrawObject idrawObject_0)
	{
		UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
		List<System.Windows.Point> list = polylinePoints.Select((UnitPoint unitPoint_0) => new System.Windows.Point(unitPoint_0.Point.X, unitPoint_0.Point.Y)).ToList();
		PolyLineSegment value = new PolyLineSegment(list, isStroked: true);
		PathFigure pathFigure = new PathFigure();
		pathFigure.StartPoint = list[0];
		PathFigure pathFigure2 = pathFigure;
		pathFigure2.Segments.Add(value);
		return pathFigure2;
	}

	public static PathGeometry GetCloseShapePathGeometry(CloseShapeTool closeShapeTool_0)
	{
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(GetCloseShapePathFigure(closeShapeTool_0));
		return pathGeometry;
	}

	private static PathFigure smethod_16(CloseShapeTool closeShapeTool_0, ref PathFigureCollection pathFigureCollection_0)
	{
		PathFigure pathFigure = new PathFigure();
		int num = 0;
		new CombinedGeometry();
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			switch (drawingObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = drawingObject as LineTool;
				PathFigure pathFigure2 = new PathFigure();
				pathFigure2.StartPoint = new System.Windows.Point(lineTool.LineParam.StartPoint.Point.X, lineTool.LineParam.StartPoint.Point.Y);
				PathFigure pathFigure3 = pathFigure2;
				LineSegment value3 = new LineSegment(new System.Windows.Point(lineTool.LineParam.EndPoint.Point.X, lineTool.LineParam.EndPoint.Point.Y), isStroked: true);
				pathFigure3.Segments.Add(value3);
				pathFigureCollection_0.Add(pathFigure3);
				pathFigure.Segments.Add(value3);
				if (num == 0)
				{
					pathFigure.StartPoint = new System.Windows.Point(lineTool.LineParam.StartPoint.Point.X, lineTool.LineParam.StartPoint.Point.Y);
					num = 1;
				}
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam = (drawingObject as ArcTool).ArcParam;
				System.Windows.Point point_ = new System.Windows.Point(arcParam.StartPoint.Point.X, arcParam.StartPoint.Point.Y);
				System.Windows.Point point_2 = new System.Windows.Point(arcParam.EndPoint.Point.X, arcParam.EndPoint.Point.Y);
				_ = arcParam.Direction;
				PathFigure value = smethod_17(point_, point_2, arcParam.Radius, arcParam.Direction, arcParam.SweepAngle);
				pathFigureCollection_0.Add(value);
				ArcSegment value2 = smethod_18(point_, point_2, arcParam.Radius, arcParam.Direction, arcParam.SweepAngle);
				pathFigure.Segments.Add(value2);
				if (num == 0)
				{
					pathFigure.StartPoint = new System.Windows.Point(arcParam.EndPoint.Point.X, arcParam.EndPoint.Point.Y);
					num = 1;
				}
				break;
			}
			}
		}
		pathFigure.IsClosed = true;
		return pathFigure;
	}

	private static PathFigure smethod_17(System.Windows.Point point_0, System.Windows.Point point_1, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_2)
	{
		PathFigure pathFigure = new PathFigure();
		SweepDirection sweepDirection = ((eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		pathFigure.StartPoint = new System.Windows.Point(point_1.X, point_1.Y);
		bool isLargeArc = double_2 > 180.0;
		pathFigure.Segments.Add(new ArcSegment(new System.Windows.Point(point_0.X, point_0.Y), new System.Windows.Size(double_1, double_1), 0.0, isLargeArc, sweepDirection, isStroked: true));
		return pathFigure;
	}

	private static ArcSegment smethod_18(System.Windows.Point point_0, System.Windows.Point point_1, double double_1, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_2)
	{
		SweepDirection sweepDirection = ((eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		bool isLargeArc = double_2 > 180.0;
		return new ArcSegment(new System.Windows.Point(point_0.X, point_0.Y), new System.Windows.Size(double_1, double_1), 0.0, isLargeArc, sweepDirection, isStroked: true);
	}

	private static PathFigure smethod_19(double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0)
	{
		PathFigure pathFigure = new PathFigure();
		double num = double_4 * (Math.PI / 180.0);
		double num2 = double_5 * (Math.PI / 180.0);
		double x = double_1 + double_3 * Math.Cos(num);
		double y = double_2 + double_3 * Math.Sin(num);
		pathFigure.StartPoint = new System.Windows.Point(x, y);
		x = double_1 + double_3 * Math.Cos(num2);
		y = double_2 + double_3 * Math.Sin(num2);
		SweepDirection sweepDirection = SweepDirection.Counterclockwise;
		if (bool_0)
		{
			sweepDirection = SweepDirection.Clockwise;
		}
		pathFigure.Segments.Add(new ArcSegment(new System.Windows.Point(x, y), new System.Windows.Size(double_3, double_3), 0.0, isLargeArc: false, sweepDirection, isStroked: true));
		return pathFigure;
	}

	private static GeometryGroup smethod_20(CloseShapeTool closeShapeTool_0)
	{
		GeometryGroup geometryGroup = new GeometryGroup();
		geometryGroup.FillRule = FillRule.Nonzero;
		GeometryGroup geometryGroup2 = geometryGroup;
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			switch (drawingObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParam = (drawingObject as LineTool).LineParam;
				LineGeometry value3 = new LineGeometry(new System.Windows.Point(lineParam.StartPoint.Point.X, lineParam.StartPoint.Point.Y), new System.Windows.Point(lineParam.EndPoint.Point.X, lineParam.EndPoint.Point.Y));
				geometryGroup2.Children.Add(value3);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParam = (drawingObject as CircleTool).CircleParam;
				EllipseGeometry value2 = new EllipseGeometry(new System.Windows.Point(circleParam.CenterPoint.Point.X, circleParam.CenterPoint.Point.Y), circleParam.Radius, circleParam.Radius);
				geometryGroup2.Children.Add(value2);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam = (drawingObject as ArcTool).ArcParam;
				System.Windows.Point point_ = new System.Windows.Point(arcParam.StartPoint.Point.X, arcParam.StartPoint.Point.Y);
				System.Windows.Point point_2 = new System.Windows.Point(arcParam.EndPoint.Point.X, arcParam.EndPoint.Point.Y);
				ArcSegment value = smethod_18(point_, point_2, arcParam.Radius, arcParam.Direction, arcParam.SweepAngle);
				PathFigure pathFigure = new PathFigure();
				pathFigure.Segments.Add(value);
				pathFigure.StartPoint = new System.Windows.Point(arcParam.EndPoint.Point.X, arcParam.EndPoint.Point.Y);
				PathGeometry pathGeometry = new PathGeometry();
				pathGeometry.Figures.Add(pathFigure);
				geometryGroup2.Children.Add(pathGeometry);
				break;
			}
			}
		}
		return geometryGroup2;
	}

	public static StreamGeometry CreatePathFigureUsingStreamGeometry(CloseShapeTool closeShapeTool_0)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		StreamGeometryContext streamGeometryContext = streamGeometry.Open();
		UnitPoint unitPoint = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0];
		streamGeometryContext.BeginFigure(new System.Windows.Point(unitPoint.Point.X, unitPoint.Point.Y), isFilled: true, isClosed: true);
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			switch (drawingObject.ObjectType)
			{
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParam = (drawingObject as LineTool).LineParam;
				streamGeometryContext.LineTo(new System.Windows.Point(lineParam.EndPoint.Point.X, lineParam.EndPoint.Point.Y), isStroked: true, isSmoothJoin: true);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParam = (drawingObject as CircleTool).CircleParam;
				System.Windows.Point point2 = new System.Windows.Point(circleParam.CenterPoint.Point.X + circleParam.Radius, circleParam.CenterPoint.Point.Y);
				streamGeometryContext.ArcTo(size: new System.Windows.Size(circleParam.Radius, circleParam.Radius), point: point2, rotationAngle: 360.0, isLargeArc: true, sweepDirection: SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: true);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam = (drawingObject as ArcTool).ArcParam;
				System.Windows.Point point = new System.Windows.Point(arcParam.StartPoint.Point.X, arcParam.StartPoint.Point.Y);
				new System.Windows.Point(arcParam.EndPoint.Point.X, arcParam.EndPoint.Point.Y);
				SweepDirection sweepDirection = ((arcParam.Direction == CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
				bool isLargeArc = arcParam.SweepAngle > 180.0;
				streamGeometryContext.ArcTo(point, new System.Windows.Size(arcParam.Radius, arcParam.Radius), arcParam.SweepAngle, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: true);
				break;
			}
			}
		}
		streamGeometry.Freeze();
		return streamGeometry;
	}

	public static string CreateRandomColor()
	{
		System.Windows.Media.Color color_;
		do
		{
			color_ = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString($"#{random_0.Next(16777216):X6}");
		}
		while (!smethod_21(color_));
		return color_.ToString();
	}

	private static bool smethod_21(System.Windows.Media.Color color_0)
	{
		if (color_0.Equals(Display.ColorFromEnum(CommonEnums.eDrawingColorType.BackgroundColor)))
		{
			return true;
		}
		Array values = Enum.GetValues(typeof(CommonEnums.eDrawingColorType));
		foreach (CommonEnums.eDrawingColorType item in values)
		{
			System.Windows.Media.Color color = Display.ColorFromEnum(item);
			if (color_0.Equals(color))
			{
				return false;
			}
		}
		return true;
	}

	public static string ConvertColotToHexString(System.Drawing.Color color_0)
	{
		return "#" + color_0.A.ToString("X2") + color_0.R.ToString("X2") + color_0.G.ToString("X2") + color_0.B.ToString("X2");
	}

	public static void GetCAMShapeGeometry(ref CAMShapeTool camshapeTool_0)
	{
		Geometry cAMShapeGeometry = GetCAMShapeGeometry(camshapeTool_0, out var geometry_, out var geometry_2, out var geometry_3);
		camshapeTool_0.CloseShapesGeometry = cAMShapeGeometry;
		camshapeTool_0.MarkingShapesGeometry = geometry_;
		camshapeTool_0.OpenShapesGeometry = geometry_2;
		camshapeTool_0.CommonCutObjectsGeometry = geometry_3;
	}

	public static Geometry GetCAMShapeGeometry(CAMShapeTool camshapeTool_0, out Geometry geometry_0, out Geometry geometry_1, out Geometry geometry_2)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		geometry_0 = new StreamGeometry();
		geometry_1 = new StreamGeometry();
		geometry_2 = new StreamGeometry();
		try
		{
			using (StreamGeometryContext streamGeometryContext_ = streamGeometry.Open())
			{
				if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					smethod_22(streamGeometryContext_, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
					foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
					{
						smethod_22(streamGeometryContext_, closedShapeInnerObject);
					}
				}
			}
			using (StreamGeometryContext streamGeometryContext_2 = (geometry_0 as StreamGeometry).Open())
			{
				if (camshapeTool_0.CAMShapeParam.MarkingShapes != null)
				{
					foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
					{
						smethod_25(streamGeometryContext_2, markingShape.CloseShapeParam.DrawingObjects, bool_0: false, bool_1: false);
					}
				}
			}
			using (StreamGeometryContext streamGeometryContext_3 = (geometry_1 as StreamGeometry).Open())
			{
				if (camshapeTool_0.CAMShapeParam.OpenShapes != null)
				{
					foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
					{
						smethod_25(streamGeometryContext_3, openShape.CloseShapeParam.DrawingObjects, bool_0: false, bool_1: false);
					}
				}
			}
			StreamGeometryContext streamGeometryContext_4 = (geometry_2 as StreamGeometry).Open();
			try
			{
				if (camshapeTool_0.CAMShapeParam.CommonCutObjects != null && camshapeTool_0.CAMShapeParam.CommonCutObjects.Count > 0)
				{
					camshapeTool_0.CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
					{
						smethod_25(streamGeometryContext_4, new List<IDrawObject> { idrawObject_0 }, bool_0: false, bool_1: false);
					});
				}
			}
			finally
			{
				if (streamGeometryContext_4 != null)
				{
					((IDisposable)streamGeometryContext_4).Dispose();
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return streamGeometry;
	}

	private static void smethod_22(StreamGeometryContext streamGeometryContext_0, CloseShapeTool closeShapeTool_0)
	{
		bool bool_ = true;
		List<IDrawObject> list = null;
		if (closeShapeTool_0.LeadPoint != null && closeShapeTool_0.LeadPoint.DrawObjects != null && closeShapeTool_0.LeadPoint.DrawObjects.Count > 0)
		{
			LeadPoint leadPoint = closeShapeTool_0.LeadPoint;
			if (leadPoint is LastCutCloseShapeLeadPoint)
			{
				bool_ = false;
				if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
				{
					list = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
				}
				if (list != null && list.Count != 0)
				{
					smethod_25(streamGeometryContext_0, list.CloneWithSameId(), bool_0: true, bool_);
					return;
				}
				list = closeShapeTool_0.LeadPoint.DrawObjects;
			}
			else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
			{
				bool_ = false;
				if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } cutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					list = cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
				}
				if (list != null && list.Count != 0)
				{
					smethod_25(streamGeometryContext_0, list.CloneWithSameId(), bool_0: true, bool_);
					return;
				}
				list = closeShapeTool_0.LeadPoint.DrawObjects;
			}
			else
			{
				if (leadPoint is MicroJointCloseShapeLeadPoint)
				{
					bool_ = true;
					MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_ = leadPoint as MicroJointCloseShapeLeadPoint;
					List<List<IDrawObject>> list2 = MicroJointHelper.smethod_9(microJointCloseShapeLeadPoint_, closeShapeTool_0, bool_0: true);
					if (list2 != null && list2.Count > 0)
					{
						List<IDrawObject> list_0 = new List<IDrawObject>();
						list2.ForEach((List<IDrawObject> collection) =>
						{
							list_0.AddRange(collection);
						});
						smethod_25(streamGeometryContext_0, list_0, bool_0: true, bool_);
					}
					return;
				}
				if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					bool_ = false;
					List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints;
					if (autoOrderedCommonCutLeadPoints.Count > 0)
					{
						LoopHelper.GetLoops(closeShapeTool_0);
						List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
						smethod_25(streamGeometryContext_0, list_1, bool_0: true, bool_1: true);
					}
					return;
				}
				list = closeShapeTool_0.LeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
			}
		}
		else
		{
			list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		}
		if (list != null)
		{
			smethod_25(streamGeometryContext_0, list, bool_0: true, bool_);
		}
	}

	public static Geometry GetTextMarkingGeometry(List<CloseShapeTool> list_0, out Geometry geometry_0)
	{
		new StreamGeometry();
		geometry_0 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext_ = (geometry_0 as StreamGeometry).Open())
		{
			if (list_0 != null)
			{
				foreach (CloseShapeTool item in list_0)
				{
					smethod_25(streamGeometryContext_, item.CloseShapeParam.DrawingObjects, bool_0: false, bool_1: false);
				}
			}
		}
		return geometry_0;
	}

	private static void smethod_23(List<IDrawObject> list_0, List<IDrawObject> list_1, StreamGeometryContext streamGeometryContext_0, bool bool_0)
	{
		if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = -1;
		bool flag = true;
		List<IDrawObject> list = new List<IDrawObject>();
		while (flag)
		{
			IDrawObject idrawObject_0 = list_0[num];
			if (!list_1.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId))
			{
				int num3 = list_0.IndexOf(list.LastOrDefault());
				if (num3 < 0)
				{
					list.Add(idrawObject_0);
					if (num2 < 0)
					{
						num2 = num;
					}
				}
				else
				{
					int nextIndex = GetNextIndex(num3, list_0.Count);
					if (nextIndex == num)
					{
						list.Add(idrawObject_0);
					}
					else
					{
						smethod_25(streamGeometryContext_0, list, bool_0: true, bool_0);
						list.Clear();
						list.Add(idrawObject_0);
					}
				}
			}
			num = GetNextIndex(num, list_0.Count);
			if ((num2 < 0 && num == 0) || (num2 != -1 && num2 == num))
			{
				flag = false;
			}
		}
		smethod_25(streamGeometryContext_0, list, bool_0: true, bool_0);
	}

	internal static List<IDrawObject> smethod_24(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (leadPoint_0 is BevelCloseShapeLeadPoint)
		{
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
			foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
			{
				if (bevelLeadPoint != null)
				{
					list.AddRange(bevelLeadPoint.DrawObjects);
				}
			}
		}
		else if (leadPoint_0 is LastCutCloseShapeLeadPoint)
		{
			LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
			foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
			{
				if (lastCutEdgeLeadPoint != null && lastCutEdgeLeadPoint.Type == bevelCuttingType_0)
				{
					list.AddRange(lastCutEdgeLeadPoint.DrawObjects);
				}
			}
		}
		else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
			{
				if (cutEdgeNotCutEdgeLeadPoint != null && cutEdgeNotCutEdgeLeadPoint.Type == bevelCuttingType_0)
				{
					list.AddRange(cutEdgeNotCutEdgeLeadPoint.DrawObjects);
				}
			}
		}
		else
		{
			list.AddRange(leadPoint_0.DrawObjects);
		}
		return list;
	}

	public static void DrawLastCutObjects(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsLastCut);
			if (drawObject != null)
			{
				DrawIDrawObject(drawObject, CommonEnums.eDrawingColorType.LastCutEdge);
			}
		}
	}

	public static void DrawIDrawObject(IDrawObject idrawObject_0, CommonEnums.eDrawingColorType eDrawingColorType_0)
	{
		if (idrawObject_0 == null)
		{
			return;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			dynamic lineParam = (idrawObject_0 as CurveTool).CurveParam;
			Display.DrawArc(lineParam.StartPoint.DrawingPoint, lineParam.EndPoint.DrawingPoint, lineParam.Radius, lineParam.Direction, lineParam.SweepAngle, eDrawingColorType_0);
			break;
		}
		case CommonEnums.eShape.Line:
		{
			dynamic lineParam = (idrawObject_0 as LineTool).LineParam;
			Display.DrawLine(lineParam.StartPoint.DrawingPoint, lineParam.EndPoint.DrawingPoint, eDrawingColorType_0);
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			dynamic lineParam = (idrawObject_0 as CircleTool).CircleParam;
			Display.DrawCircle(lineParam.CenterPoint.DrawingPoint, lineParam.Radius, eDrawingColorType_0);
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			dynamic lineParam = (idrawObject_0 as ArcTool).ArcParam;
			Display.DrawArc(lineParam.StartPoint.DrawingPoint, lineParam.EndPoint.DrawingPoint, lineParam.Radius, lineParam.Direction, lineParam.SweepAngle, eDrawingColorType_0);
			break;
		}
		case CommonEnums.eShape.Ellipse:
		{
			dynamic lineParam = (idrawObject_0 as EllipseTool).EllipseParam;
			Display.DrawEllipse(lineParam.XRadius, lineParam.YRadius, lineParam.CenterPoint.DrawingPoint.X, lineParam.CenterPoint.DrawingPoint.Y, lineParam.Angle, eDrawingColorType_0);
			break;
		}
		case CommonEnums.eShape.PolyLine:
		{
			PolyLineParameter polyLineParam = (idrawObject_0 as PolyLineTool).PolyLineParam;
			IEnumerable<System.Windows.Point> ienumerable_ = polyLineParam.PolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint);
			Display.DrawPolyLine(ienumerable_, eDrawingColorType_0);
			break;
		}
		}
	}

	public static Geometry GetCloseShapeGeometry(CloseShapeParameter closeShapeParameter)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		try
		{
			using StreamGeometryContext streamGeometryContext_ = streamGeometry.Open();
			if (closeShapeParameter != null)
			{
				smethod_25(streamGeometryContext_, closeShapeParameter.DrawingObjects, bool_0: true, bool_1: true);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return streamGeometry;
	}

	public static Geometry GetShapesGeometry(List<IDrawObject> list_0, bool bool_0 = false)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		try
		{
			using StreamGeometryContext streamGeometryContext_ = streamGeometry.Open();
			if (list_0 != null)
			{
				smethod_25(streamGeometryContext_, list_0, bool_0: true, bool_0);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return streamGeometry;
	}

	private static void smethod_25(StreamGeometryContext streamGeometryContext_0, List<IDrawObject> list_0, bool bool_0, bool bool_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<IDrawObject> list_1 = ConvertShapesToLinesAndCurvesToDraw(list_0);
		ConnectShapes(ref list_1);
		int num = 0;
		IDrawObject drawObject;
		while (true)
		{
			if (num >= list_1.Count)
			{
				return;
			}
			drawObject = list_1[num];
			if (num == 0)
			{
				if (drawObject is CircleTool)
				{
					break;
				}
				streamGeometryContext_0.BeginFigure(smethod_26(drawObject).DrawingPoint, bool_0, bool_1);
			}
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam = (drawObject as CurveTool).CurveParam;
				CurveParameter curveParameter = curveParam.CloneParameter() as CurveParameter;
				if (curveParam.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.SwapDirection();
				}
				SweepDirection sweepDirection = ((curveParam.Direction != CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
				bool isLargeArc = Math.Abs(curveParam.SweepAngle) > 180.0;
				streamGeometryContext_0.ArcTo(curveParameter.EndPoint.DrawingPoint, new System.Windows.Size(curveParameter.Radius, curveParameter.Radius), 0.0, isLargeArc, sweepDirection, isStroked: true, isSmoothJoin: true);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParam = (drawObject as LineTool).LineParam;
				streamGeometryContext_0.LineTo(lineParam.EndPoint.DrawingPoint, isStroked: true, isSmoothJoin: true);
				break;
			}
			default:
				throw new NotImplementedException();
			}
			num++;
		}
		CircleParameter circleParam = (drawObject as CircleTool).CircleParam;
		smethod_27(streamGeometryContext_0, new EllipseGeometry(circleParam.CenterPoint.DrawingPoint, circleParam.Radius, circleParam.Radius));
	}

	private static UnitPoint smethod_26(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType switch
		{
			CommonEnums.eShape.Curve => (idrawObject_0 as CurveTool).CurveParam.StartPoint, 
			CommonEnums.eShape.Line => (idrawObject_0 as LineTool).LineParam.StartPoint, 
			_ => throw new NotImplementedException(), 
		};
	}

	private static void smethod_27(StreamGeometryContext streamGeometryContext_0, Geometry geometry_0)
	{
		PathGeometry pathGeometry = (geometry_0 as PathGeometry) ?? PathGeometry.CreateFromGeometry(geometry_0);
		foreach (PathFigure figure in pathGeometry.Figures)
		{
			smethod_28(streamGeometryContext_0, figure);
		}
	}

	private static void smethod_28(StreamGeometryContext streamGeometryContext_0, PathFigure pathFigure_0)
	{
		streamGeometryContext_0.BeginFigure(pathFigure_0.StartPoint, pathFigure_0.IsFilled, pathFigure_0.IsClosed);
		foreach (PathSegment segment in pathFigure_0.Segments)
		{
			if (segment is LineSegment lineSegment)
			{
				streamGeometryContext_0.LineTo(lineSegment.Point, lineSegment.IsStroked, lineSegment.IsSmoothJoin);
			}
			else if (segment is BezierSegment bezierSegment)
			{
				streamGeometryContext_0.BezierTo(bezierSegment.Point1, bezierSegment.Point2, bezierSegment.Point3, bezierSegment.IsStroked, bezierSegment.IsSmoothJoin);
			}
			else if (segment is QuadraticBezierSegment quadraticBezierSegment)
			{
				streamGeometryContext_0.QuadraticBezierTo(quadraticBezierSegment.Point1, quadraticBezierSegment.Point2, quadraticBezierSegment.IsStroked, quadraticBezierSegment.IsSmoothJoin);
			}
			else if (segment is PolyLineSegment polyLineSegment)
			{
				streamGeometryContext_0.PolyLineTo(polyLineSegment.Points, polyLineSegment.IsStroked, polyLineSegment.IsSmoothJoin);
			}
			else if (segment is PolyBezierSegment polyBezierSegment)
			{
				streamGeometryContext_0.PolyBezierTo(polyBezierSegment.Points, polyBezierSegment.IsStroked, polyBezierSegment.IsSmoothJoin);
			}
			else if (segment is PolyQuadraticBezierSegment polyQuadraticBezierSegment)
			{
				streamGeometryContext_0.PolyQuadraticBezierTo(polyQuadraticBezierSegment.Points, polyQuadraticBezierSegment.IsStroked, polyQuadraticBezierSegment.IsSmoothJoin);
			}
			else if (segment is ArcSegment arcSegment)
			{
				streamGeometryContext_0.ArcTo(arcSegment.Point, arcSegment.Size, arcSegment.RotationAngle, arcSegment.IsLargeArc, arcSegment.SweepDirection, arcSegment.IsStroked, arcSegment.IsSmoothJoin);
			}
		}
	}

	public static List<IDrawObject> ConvertShapesToLinesAndCurvesToDraw(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			switch (item.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				list.Add(item);
				continue;
			case CommonEnums.eShape.Line:
				list.Add(item);
				continue;
			case CommonEnums.eShape.Circle:
				list.Add(item);
				continue;
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)item;
				list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction)
				{
					IsGenerated = arcTool.ArcParam.IsGenerated,
					IsConvertedToNormal = arcTool.ArcParam.IsConvertedToNormal,
					IsLastCut = arcTool.ArcParam.IsLastCut,
					CutEdgeNotCutEdgeInfo = arcTool.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
				}));
				continue;
			}
			case CommonEnums.eShape.Rectangle:
			{
				UnitPoint[] polylinePoints = item.GetPolylinePoints(isAllPoints: true);
				list.AddRange(PolyLineTool.GetLines(polylinePoints, bool_0: true));
				continue;
			}
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] array = ((PolyLineTool)item).PolyLineParam.Points;
				if (array.Length != 0)
				{
					if (array[0] == array[array.Length - 1])
					{
						List<UnitPoint> list3 = array.Take(array.Length - 1).Distinct().ToList();
						list3.Add(array[0]);
						array = list3.ToArray();
					}
					list.AddRange(PolyLineTool.GetLines(array));
				}
				continue;
			}
			case CommonEnums.eShape.Polygon:
			{
				List<UnitPoint> list2 = item.GetPolylinePoints(isAllPoints: true).ToList();
				list2.Add(new UnitPoint(list2[0]));
				list.AddRange(PolyLineTool.GetLines(list2));
				continue;
			}
			}
			UnitPoint[] polylinePoints2 = item.GetPolylinePoints(isAllPoints: true);
			if (polylinePoints2.Length != 0)
			{
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list4.Add(polylinePoints2[0]);
					polylinePoints2 = list4.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				list.AddRange(PolyLineTool.GetLines(polylinePoints2));
			}
		}
		return list;
	}

	public static List<PathFigure> GetDiscontinousPathFigures(List<IDrawObject> list_0, bool bool_0, bool bool_1)
	{
		List<PathFigure> list = new List<PathFigure>();
		List<IDrawObject> list2 = ConvertShapesToLinesAndCurvesToDraw(list_0);
		for (int i = 0; i < list2.Count; i++)
		{
			IDrawObject drawObject = list2[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam = (drawObject as CurveTool).CurveParam;
				CurveParameter curveParameter = curveParam.CloneParameter() as CurveParameter;
				if (curveParam.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.SwapDirection();
				}
				SweepDirection sweepDirection = ((curveParam.Direction != CommonEnums.eArc3PDirection.kCCW) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
				bool isLargeArc = Math.Abs(curveParam.SweepAngle) > 180.0;
				ArcSegment item3 = new ArcSegment(curveParameter.EndPoint.DrawingPoint, new System.Windows.Size(curveParameter.Radius, curveParameter.Radius), 0.0, isLargeArc, sweepDirection, isStroked: true);
				PathFigure item4 = new PathFigure(curveParameter.StartPoint.DrawingPoint, new List<PathSegment> { item3 }, bool_1);
				list.Add(item4);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParam = (drawObject as LineTool).LineParam;
				LineSegment item = new LineSegment(lineParam.EndPoint.DrawingPoint, isStroked: true);
				PathFigure item2 = new PathFigure(lineParam.StartPoint.DrawingPoint, new List<PathSegment> { item }, bool_1);
				list.Add(item2);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParam = (drawObject as CircleTool).CircleParam;
				System.Windows.Point drawingPoint = circleParam.CenterPoint.DrawingPoint;
				EllipseGeometry geometry = new EllipseGeometry(drawingPoint, circleParam.Radius, circleParam.Radius);
				list.AddRange(PathGeometry.CreateFromGeometry(geometry).Figures);
				break;
			}
			default:
				throw new NotImplementedException();
			}
		}
		return list;
	}

	public static Geometry GetToolPathGeometry(List<LeadPoint> list_0, ToolPathType toolPathType_0, out Geometry geometry_0, out Geometry geometry_1, out Geometry geometry_2)
	{
		PathGeometry result = new PathGeometry();
		geometry_0 = new PathGeometry();
		geometry_1 = new PathGeometry();
		geometry_2 = new PathGeometry();
		try
		{
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<IDrawObject> list3 = new List<IDrawObject>();
			if (list_0.Count <= 1)
			{
				return result;
			}
			List<IDrawObject> list4 = new List<IDrawObject>();
			if (toolPathType_0 != ToolPathType.Side)
			{
				UnitPoint leadOutPoint = list_0[0].LeadOutPoint;
				UnitPoint empty = UnitPoint.Empty;
				for (int i = 1; i < list_0.Count; i++)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = list_0[i] as BevelCloseShapeLeadPoint;
					for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
					{
						empty = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadInPoint;
						list4.Add(LineTool.GetLine(new LineParameter(leadOutPoint, empty)));
						BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source = bevelLeadPoint.GetBevelLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list5 = bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs().ToList();
						list4.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list5 != null && list5.Count > 0)
						{
							list3.AddRange(from tuple_0 in list5
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
								select tuple_0.Item1);
						}
						leadOutPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadOutPoint;
					}
				}
			}
			else
			{
				for (int num = 1; num < list_0.Count; num++)
				{
					UnitPoint leadOutPoint2 = list_0[num - 1].LeadOutPoint;
					UnitPoint leadInPoint = list_0[num].LeadInPoint;
					list4.Add(LineTool.GetLine(new LineParameter(leadOutPoint2, leadInPoint)));
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list6 = list_0[num].GetLeadPointIDrawObjs().ToList();
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list7 = list_0[num].GetLeadPointPiercingIDrawObjs().ToList();
					list6 = list_0[num].GetLeadPointIDrawObjs().ToList();
					list4.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
						select tuple_0.Item1);
					list.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
						select tuple_0.Item1);
					list2.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
						select tuple_0.Item1);
					if (list7 != null && list7.Count > 0)
					{
						list3.AddRange(from tuple_0 in list7
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
							select tuple_0.Item1);
					}
				}
			}
			result = new PathGeometry(GetDiscontinousPathFigures(list4, bool_0: false, bool_1: false));
			if (list.Count > 0)
			{
				geometry_0 = new PathGeometry(GetDiscontinousPathFigures(list, bool_0: false, bool_1: false));
			}
			if (list2.Count > 0)
			{
				geometry_1 = new PathGeometry(GetDiscontinousPathFigures(list2, bool_0: false, bool_1: false));
			}
			if (list3.Count > 0)
			{
				geometry_2 = new PathGeometry(GetDiscontinousPathFigures(list3, bool_0: false, bool_1: false));
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return result;
	}

	public static Geometry GetToolPathGeometryOld(List<LeadPoint> list_0, bool bool_0, bool bool_1, bool bool_2, out Geometry geometry_0, out Geometry geometry_1, out Geometry geometry_2)
	{
		PathGeometry result = new PathGeometry();
		geometry_0 = new PathGeometry();
		geometry_1 = new PathGeometry();
		geometry_2 = new PathGeometry();
		try
		{
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<IDrawObject> list3 = new List<IDrawObject>();
			if (list_0.Count <= 1)
			{
				return result;
			}
			List<IDrawObject> list4 = new List<IDrawObject>();
			List<LeadPoint> list5 = smethod_29(list_0, bool_0, bool_1, bool_2);
			for (int i = 1; i < list5.Count; i++)
			{
				LeadPoint leadPoint = list5[i];
				LeadPoint leadPoint_ = list5[i - 1];
				UnitPoint leadOutPoint = GetLeadOutPoint(leadPoint_);
				UnitPoint p = smethod_30(leadPoint);
				if (leadPoint.Type == BevelCuttingType.Side)
				{
					list4.Add(LineTool.GetLine(new LineParameter(leadOutPoint, p)));
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list6 = leadPoint.GetLeadPointIDrawObjs().ToList();
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list7 = leadPoint.GetLeadPointPiercingIDrawObjs().ToList();
					list6 = leadPoint.GetLeadPointIDrawObjs().ToList();
					list4.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
						select tuple_0.Item1);
					list.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
						select tuple_0.Item1);
					list2.AddRange(from tuple_0 in list6
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
						select tuple_0.Item1);
					if (list7 != null && list7.Count > 0)
					{
						list3.AddRange(from tuple_0 in list7
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
							select tuple_0.Item1);
					}
					continue;
				}
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
				for (int num = 0; num < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; num++)
				{
					if (num > 0)
					{
						p = bevelCloseShapeLeadPoint.BevelLeadPoints[num].LeadInPoint;
					}
					list4.Add(LineTool.GetLine(new LineParameter(leadOutPoint, p)));
					BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[num];
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source = bevelLeadPoint.GetBevelLeadPointIDrawObjs().ToList();
					List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list8 = bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs().ToList();
					list4.AddRange(from tuple_0 in source
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
						select tuple_0.Item1);
					list.AddRange(from tuple_0 in source
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
						select tuple_0.Item1);
					list2.AddRange(from tuple_0 in source
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
						select tuple_0.Item1);
					if (list8 != null && list8.Count > 0)
					{
						list3.AddRange(from tuple_0 in list8
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
							select tuple_0.Item1);
					}
					leadOutPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[num].LeadOutPoint;
				}
			}
			result = new PathGeometry(GetDiscontinousPathFigures(list4, bool_0: false, bool_1: false));
			if (list.Count > 0)
			{
				geometry_0 = new PathGeometry(GetDiscontinousPathFigures(list, bool_0: false, bool_1: false));
			}
			if (list2.Count > 0)
			{
				geometry_1 = new PathGeometry(GetDiscontinousPathFigures(list2, bool_0: false, bool_1: false));
			}
			if (list3.Count > 0)
			{
				geometry_2 = new PathGeometry(GetDiscontinousPathFigures(list3, bool_0: false, bool_1: false))
				{
					FillRule = FillRule.Nonzero
				};
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return result;
	}

	public static ToolPathGeometries GetToolPathGeometry(List<LeadPoint> list_0, bool bool_0, bool bool_1, bool bool_2)
	{
		ToolPathGeometries toolPathGeometries = new ToolPathGeometries();
		try
		{
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<IDrawObject> list3 = new List<IDrawObject>();
			List<IDrawObject> list4 = new List<IDrawObject>();
			List<IDrawObject> list5 = new List<IDrawObject>();
			if (list_0.Count <= 1)
			{
				return toolPathGeometries;
			}
			List<IDrawObject> list6 = new List<IDrawObject>();
			List<LeadPoint> list7 = smethod_29(list_0, bool_0, bool_1, bool_2);
			for (int i = 1; i < list7.Count; i++)
			{
				LeadPoint leadPoint = list7[i];
				LeadPoint leadPoint2 = list7[i - 1];
				UnitPoint empty = UnitPoint.Empty;
				UnitPoint empty2 = UnitPoint.Empty;
				if (leadPoint2 is LastCutCloseShapeLeadPoint)
				{
					empty = smethod_32(leadPoint2 as LastCutCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else if (leadPoint2 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					empty = smethod_34(leadPoint2 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else
				{
					empty = ((!(leadPoint2 is AutoOrderedCommonCutCloseShapeLeadPoint)) ? GetLeadOutPoint(leadPoint2) : smethod_36(leadPoint2 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0));
				}
				if (leadPoint is LastCutCloseShapeLeadPoint)
				{
					empty2 = smethod_31(leadPoint as LastCutCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					empty2 = smethod_33(leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else
				{
					empty2 = ((!(leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)) ? smethod_30(leadPoint) : smethod_35(leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0));
				}
				if (leadPoint is BevelCloseShapeLeadPoint)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
					for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
					{
						if (j > 0)
						{
							empty2 = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadInPoint;
						}
						list6.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source = bevelLeadPoint.GetBevelLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list8 = bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs().ToList();
						list6.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list8 != null && list8.Count > 0)
						{
							if (!bevelLeadPoint.IsBevelPiercing)
							{
								list3.AddRange(from tuple_0 in list8
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list4.AddRange(from tuple_0 in list8
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list5.AddRange(from tuple_0 in list8
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
					for (int num = 0; num < lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count; num++)
					{
						LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num];
						if ((lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool_0) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool_1) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool_2))
						{
							continue;
						}
						if (num > 0)
						{
							empty2 = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadInPoint;
						}
						list6.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source2 = lastCutEdgeLeadPoint.GetLastCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list9 = lastCutEdgeLeadPoint.GetLastcutEdgeLeadPointPiercingIDrawObjs().ToList();
						list6.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list9 != null && list9.Count > 0)
						{
							if (!lastCutEdgeLeadPoint.IsBevelPiercing)
							{
								list3.AddRange(from tuple_0 in list9
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list4.AddRange(from tuple_0 in list9
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list5.AddRange(from tuple_0 in list9
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
					for (int num2 = 0; num2 < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; num2++)
					{
						CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2];
						if ((cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool_0) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool_1) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool_2))
						{
							continue;
						}
						if (num2 > 0)
						{
							empty2 = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadInPoint;
						}
						list6.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source3 = cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list10 = cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs().ToList();
						list6.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list10 != null && list10.Count > 0)
						{
							if (!cutEdgeNotCutEdgeLeadPoint.IsBevelPiercing)
							{
								list3.AddRange(from tuple_0 in list10
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list4.AddRange(from tuple_0 in list10
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list5.AddRange(from tuple_0 in list10
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
					for (int num3 = 0; num3 < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num3++)
					{
						AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3];
						if (autoOrderedCommonCutLeadPoint.Type == BevelCuttingType.Side && !bool_0)
						{
							continue;
						}
						if (num3 > 0)
						{
							empty2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadInPoint;
						}
						list6.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source4 = autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list11 = autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs().ToList();
						list6.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list11 != null && list11.Count > 0)
						{
							if (!autoOrderedCommonCutLeadPoint.IsBevelPiercing)
							{
								list3.AddRange(from tuple_0 in list11
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list4.AddRange(from tuple_0 in list11
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list5.AddRange(from tuple_0 in list11
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadOutPoint;
					}
					continue;
				}
				list6.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
				List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source5 = leadPoint.GetLeadPointIDrawObjs().ToList();
				List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list12 = leadPoint.GetLeadPointPiercingIDrawObjs().ToList();
				list6.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
					select tuple_0.Item1);
				list.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
					select tuple_0.Item1);
				list2.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
					select tuple_0.Item1);
				if (list12 == null || list12.Count <= 0)
				{
					continue;
				}
				if (!leadPoint.IsBevelPiercing)
				{
					list3.AddRange(from tuple_0 in list12
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
						select tuple_0.Item1);
				}
				else
				{
					list4.AddRange(from tuple_0 in list12
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
						select tuple_0.Item1);
				}
				list5.AddRange(from tuple_0 in list12
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
					select tuple_0.Item1);
			}
			toolPathGeometries.ToolPathGeometry = new PathGeometry(GetDiscontinousPathFigures(list6, bool_0: false, bool_1: false));
			if (list.Count > 0)
			{
				toolPathGeometries.LeadInGeometry = new PathGeometry(GetDiscontinousPathFigures(list, bool_0: false, bool_1: false));
			}
			if (list2.Count > 0)
			{
				toolPathGeometries.LeadOutGeometry = new PathGeometry(GetDiscontinousPathFigures(list2, bool_0: false, bool_1: false));
			}
			if (list3.Count > 0)
			{
				toolPathGeometries.PiercingHoleGeometry = new PathGeometry(GetDiscontinousPathFigures(list3, bool_0: false, bool_1: false))
				{
					FillRule = FillRule.Nonzero
				};
			}
			if (list4.Count > 0)
			{
				toolPathGeometries.BevelPiercingHoleGeometry = new PathGeometry(GetDiscontinousPathFigures(list4, bool_0: false, bool_1: false))
				{
					FillRule = FillRule.Nonzero
				};
			}
			if (list5.Count > 0)
			{
				toolPathGeometries.ZeroLeadInPiercingHoleGeometry = new PathGeometry(GetDiscontinousPathFigures(list5, bool_0: false, bool_1: false))
				{
					FillRule = FillRule.Nonzero
				};
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return toolPathGeometries;
	}

	public static ToolPathGeometryDrawingObjects GetToolPathGeometryDrawingObjects(List<LeadPoint> list_0, bool bool_0, bool bool_1, bool bool_2)
	{
		ToolPathGeometryDrawingObjects toolPathGeometryDrawingObjects = new ToolPathGeometryDrawingObjects();
		try
		{
			if (list_0.Count <= 1)
			{
				return toolPathGeometryDrawingObjects;
			}
			List<IDrawObject> list = new List<IDrawObject>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			List<IDrawObject> list3 = new List<IDrawObject>();
			List<IDrawObject> list4 = new List<IDrawObject>();
			List<IDrawObject> list5 = new List<IDrawObject>();
			List<IDrawObject> list6 = new List<IDrawObject>();
			List<LeadPoint> list7 = smethod_29(list_0, bool_0, bool_1, bool_2);
			for (int i = 1; i < list7.Count; i++)
			{
				LeadPoint leadPoint = list7[i];
				LeadPoint leadPoint2 = list7[i - 1];
				UnitPoint empty = UnitPoint.Empty;
				UnitPoint empty2 = UnitPoint.Empty;
				if (leadPoint2 is LastCutCloseShapeLeadPoint)
				{
					empty = smethod_32(leadPoint2 as LastCutCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else if (leadPoint2 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					empty = smethod_34(leadPoint2 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else
				{
					empty = ((!(leadPoint2 is AutoOrderedCommonCutCloseShapeLeadPoint)) ? GetLeadOutPoint(leadPoint2) : smethod_36(leadPoint2 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0));
				}
				if (leadPoint is LastCutCloseShapeLeadPoint)
				{
					empty2 = smethod_31(leadPoint as LastCutCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					empty2 = smethod_33(leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0, bool_1, bool_2);
				}
				else
				{
					empty2 = ((!(leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)) ? smethod_30(leadPoint) : smethod_35(leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0));
				}
				if (leadPoint is BevelCloseShapeLeadPoint)
				{
					BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
					for (int j = 0; j < bevelCloseShapeLeadPoint.BevelLeadPoints.Count; j++)
					{
						if (j > 0)
						{
							empty2 = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadInPoint;
						}
						list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[j];
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source = bevelLeadPoint.GetBevelLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list8 = bevelLeadPoint.GetBevelLeadPointPiercingIDrawObjs().ToList();
						list.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list3.AddRange(from tuple_0 in source
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list8 != null && list8.Count > 0)
						{
							if (!bevelLeadPoint.IsBevelPiercing)
							{
								list4.AddRange(from tuple_0 in list8
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list5.AddRange(from tuple_0 in list8
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list6.AddRange(from tuple_0 in list8
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = bevelCloseShapeLeadPoint.BevelLeadPoints[j].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is LastCutCloseShapeLeadPoint)
				{
					LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
					for (int num = 0; num < lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count; num++)
					{
						LastCutEdgeLeadPoint lastCutEdgeLeadPoint = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num];
						if ((lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool_0) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool_1) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool_2))
						{
							continue;
						}
						if (num > 0)
						{
							empty2 = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadInPoint;
						}
						list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source2 = lastCutEdgeLeadPoint.GetLastCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list9 = lastCutEdgeLeadPoint.GetLastcutEdgeLeadPointPiercingIDrawObjs().ToList();
						list.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list3.AddRange(from tuple_0 in source2
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list9 != null && list9.Count > 0)
						{
							if (!lastCutEdgeLeadPoint.IsBevelPiercing)
							{
								list4.AddRange(from tuple_0 in list9
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list5.AddRange(from tuple_0 in list9
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list6.AddRange(from tuple_0 in list9
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints[num].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
				{
					CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
					for (int num2 = 0; num2 < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; num2++)
					{
						CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2];
						if ((cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool_0) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool_1) || (cutEdgeNotCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool_2))
						{
							continue;
						}
						if (num2 > 0)
						{
							empty2 = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadInPoint;
						}
						list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source3 = cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list10 = cutEdgeNotCutEdgeLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs().ToList();
						list.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list3.AddRange(from tuple_0 in source3
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list10 != null && list10.Count > 0)
						{
							if (!cutEdgeNotCutEdgeLeadPoint.IsBevelPiercing)
							{
								list4.AddRange(from tuple_0 in list10
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list5.AddRange(from tuple_0 in list10
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list6.AddRange(from tuple_0 in list10
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2].LeadOutPoint;
					}
					continue;
				}
				if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
					for (int num3 = 0; num3 < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num3++)
					{
						AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3];
						if (autoOrderedCommonCutLeadPoint.Type == BevelCuttingType.Side && !bool_0)
						{
							continue;
						}
						if (num3 > 0)
						{
							empty2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadInPoint;
						}
						list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source4 = autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointIDrawObjs().ToList();
						List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list11 = autoOrderedCommonCutLeadPoint.GetCutEdgeNotCutEdgeLeadPointPiercingIDrawObjs().ToList();
						list.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
							select tuple_0.Item1);
						list2.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
							select tuple_0.Item1);
						list3.AddRange(from tuple_0 in source4
							where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
							select tuple_0.Item1);
						if (list11 != null && list11.Count > 0)
						{
							if (!autoOrderedCommonCutLeadPoint.IsBevelPiercing)
							{
								list4.AddRange(from tuple_0 in list11
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							else
							{
								list5.AddRange(from tuple_0 in list11
									where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
									select tuple_0.Item1);
							}
							list6.AddRange(from tuple_0 in list11
								where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
								select tuple_0.Item1);
						}
						empty = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num3].LeadOutPoint;
					}
					continue;
				}
				list.Add(LineTool.GetLine(new LineParameter(empty, empty2)));
				List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> source5 = leadPoint.GetLeadPointIDrawObjs().ToList();
				List<Tuple<IDrawObject, CommonEnums.eDrawingColorType>> list12 = leadPoint.GetLeadPointPiercingIDrawObjs().ToList();
				list.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor
					select tuple_0.Item1);
				list2.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor
					select tuple_0.Item1);
				list3.AddRange(from tuple_0 in source5
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor
					select tuple_0.Item1);
				if (list12 == null || list12.Count <= 0)
				{
					continue;
				}
				if (!leadPoint.IsBevelPiercing)
				{
					list4.AddRange(from tuple_0 in list12
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
						select tuple_0.Item1);
				}
				else
				{
					list5.AddRange(from tuple_0 in list12
						where tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor
						select tuple_0.Item1);
				}
				list6.AddRange(from tuple_0 in list12
					where tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor
					select tuple_0.Item1);
			}
			toolPathGeometryDrawingObjects.ToolPathGeometry = list;
			toolPathGeometryDrawingObjects.LeadInDrawObjects = list2;
			toolPathGeometryDrawingObjects.LeadOutDrawObjects = list3;
			toolPathGeometryDrawingObjects.PiercingHoleDrawObjects = list4;
			toolPathGeometryDrawingObjects.BevelPiercingHoleDrawObjects = list5;
			toolPathGeometryDrawingObjects.ZeroLeadInPiercingHoleDrawObjects = list6;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return toolPathGeometryDrawingObjects;
	}

	public static void GetLeadInOutPointPair(LeadPoint leadPoint_0, out UnitPoint unitPoint_0, out UnitPoint unitPoint_1)
	{
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		if (leadPoint_0 is LastCutCloseShapeLeadPoint)
		{
			empty = smethod_32(leadPoint_0 as LastCutCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true);
		}
		else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			empty = smethod_34(leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true);
		}
		else
		{
			empty = ((!(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)) ? GetLeadOutPoint(leadPoint_0) : smethod_36(leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0: true));
		}
		if (leadPoint_0 is LastCutCloseShapeLeadPoint)
		{
			empty2 = smethod_31(leadPoint_0 as LastCutCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true);
		}
		else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			empty2 = smethod_33(leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint, bool_0: true, bool_1: true, bool_2: true);
		}
		else
		{
			empty2 = ((!(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)) ? smethod_30(leadPoint_0) : smethod_35(leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint, bool_0: true));
		}
		unitPoint_0 = empty;
		unitPoint_1 = empty2;
	}

	private static List<LeadPoint> smethod_29(List<LeadPoint> list_0, bool bool_0, bool bool_1, bool bool_2)
	{
		List<LeadPoint> list = new List<LeadPoint>();
		if (list_0 != null && list_0.Count != 0)
		{
			list.Add(list_0.First());
			for (int i = 1; i < list_0.Count; i++)
			{
				LeadPoint leadPoint = list_0[i];
				if (leadPoint is LastCutCloseShapeLeadPoint)
				{
					list.Add(leadPoint);
				}
				else if ((leadPoint.Type != BevelCuttingType.Side || bool_0) && (leadPoint.Type != BevelCuttingType.Top || bool_1) && (leadPoint.Type != BevelCuttingType.Bottom || bool_2))
				{
					list.Add(leadPoint);
				}
			}
			return list;
		}
		return list;
	}

	private static UnitPoint smethod_30(LeadPoint leadPoint_0)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (leadPoint_0 is BevelCloseShapeLeadPoint)
		{
			if (!(leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint))
			{
				return empty;
			}
			if (bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
			{
				return bevelCloseShapeLeadPoint.BevelLeadPoints.First().LeadInPoint;
			}
			return empty;
		}
		if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
		{
			if (!(leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint))
			{
				return empty;
			}
			if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
			{
				return microJointCloseShapeLeadPoint.MicroJointLeadPoints.First().LeadInPoint;
			}
			return empty;
		}
		return leadPoint_0.LeadInPoint;
	}

	public static UnitPoint GetLeadOutPoint(LeadPoint leadPoint_0)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (leadPoint_0 is BevelCloseShapeLeadPoint)
		{
			if (!(leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint))
			{
				return empty;
			}
			if (bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
			{
				return bevelCloseShapeLeadPoint.BevelLeadPoints.Last().LeadOutPoint;
			}
			return empty;
		}
		if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
		{
			if (!(leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint))
			{
				return empty;
			}
			if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
			{
				return microJointCloseShapeLeadPoint.MicroJointLeadPoints.Last().LeadOutPoint;
			}
			return empty;
		}
		return leadPoint_0.LeadOutPoint;
	}

	private static UnitPoint smethod_31(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (lastCutCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
			{
				if ((lastCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
				{
					list.Add(lastCutEdgeLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.First().LeadInPoint;
			}
			return lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.First().LeadInPoint;
		}
		return empty;
	}

	private static UnitPoint smethod_32(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (lastCutCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints)
			{
				if ((lastCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (lastCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
				{
					list.Add(lastCutEdgeLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.Last().LeadOutPoint;
			}
			return lastCutCloseShapeLeadPoint_0.LastCutEdgeLeadPoints.Last().LeadOutPoint;
		}
		return empty;
	}

	private static UnitPoint smethod_33(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints)
			{
				if ((cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
				{
					list.Add(cutEdgeNotCutEdgeLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.First().LeadInPoint;
			}
			return cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.First().LeadInPoint;
		}
		return empty;
	}

	private static UnitPoint smethod_34(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0, bool bool_0, bool bool_1, bool bool_2)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints)
			{
				if ((cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Side || bool_0) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Top || bool_1) && (cutEdgeNotCutEdgeLeadPoint.Type != BevelCuttingType.Bottom || bool_2))
				{
					list.Add(cutEdgeNotCutEdgeLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.Last().LeadOutPoint;
			}
			return cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints.Last().LeadOutPoint;
		}
		return empty;
	}

	private static UnitPoint smethod_35(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, bool bool_0)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
			{
				if (autoOrderedCommonCutLeadPoint.Type != BevelCuttingType.Side || bool_0)
				{
					list.Add(autoOrderedCommonCutLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.First().LeadInPoint;
			}
			return autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.First().LeadInPoint;
		}
		return empty;
	}

	private static UnitPoint smethod_36(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, bool bool_0)
	{
		UnitPoint empty = UnitPoint.Empty;
		if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
		{
			return empty;
		}
		if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
		{
			List<LeadPoint> list = new List<LeadPoint>();
			foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
			{
				if (autoOrderedCommonCutLeadPoint.Type != BevelCuttingType.Side || bool_0)
				{
					list.Add(autoOrderedCommonCutLeadPoint);
				}
			}
			if (list != null && list.Count != 0)
			{
				return list.Last().LeadOutPoint;
			}
			return autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Last().LeadOutPoint;
		}
		return empty;
	}

	public static void BevelOffsetCloseShape(BevelCuttingType bevelCuttingType_0, ref CloseShapeTool closeShapeTool_0, OffsetShape offsetShape_0, bool bool_0, bool bool_1)
	{
		_ = offsetShape_0.OffsetBy;
		bool offsetInside = offsetShape_0.OffsetInside;
		_ = closeShapeTool_0.IsOuterShape;
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle)
		{
			IBevel bevel = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
			if (bevel == null)
			{
				closeShapeTool_0 = null;
				return;
			}
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				if (!bevel.OffsetTopBevel)
				{
					if (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject != null)
					{
						closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
						closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
					}
					return;
				}
				break;
			case BevelCuttingType.Bottom:
				if (!bevel.OffsetBottomBevel)
				{
					if (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject != null)
					{
						closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
						closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
					}
					return;
				}
				break;
			}
			Configuration configuration = Configuration.GetConfiguration();
			double cuttingSpeed = 0.0;
			double kerf = bevel.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, configuration.BevelSetting.CuttingAmperage, configuration.BevelSetting.WorkDistance, configuration, out cuttingSpeed);
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(kerf, offsetInside, closeShapeTool_0);
			if (drawObject == null)
			{
				closeShapeTool_0 = null;
				return;
			}
			bevel.FeedRate = cuttingSpeed;
			switch (bevelCuttingType_0)
			{
			case BevelCuttingType.Top:
				bevel.TopOffsetValue = kerf;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = drawObject;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel.OffsetTopBevel = false;
				closeShapeTool_0.IsTopBevelDirty = true;
				break;
			case BevelCuttingType.Bottom:
				bevel.BottomOffsetValue = kerf;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = drawObject;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel.OffsetBottomBevel = false;
				closeShapeTool_0.IsBottomBevelDirty = true;
				break;
			}
			return;
		}
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Arc || closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Curve))
		{
			IDrawObject drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0];
			bool flag = false;
			if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
			{
				flag = ArcHelper.IsArcBecomeCircle(drawObject2 as ArcTool);
			}
			else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				flag = ArcHelper.IsCurveBecomeCircle(drawObject2 as CurveTool);
			}
			if (flag)
			{
				IBevel bevel2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
				if (bevel2 == null)
				{
					closeShapeTool_0 = null;
					return;
				}
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					if (!bevel2.OffsetTopBevel)
					{
						if (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject != null)
						{
							closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
							closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
						}
						return;
					}
					break;
				case BevelCuttingType.Bottom:
					if (!bevel2.OffsetBottomBevel)
					{
						if (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject != null)
						{
							closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
							closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
						}
						return;
					}
					break;
				}
				Configuration configuration2 = Configuration.GetConfiguration();
				double cuttingSpeed2 = 0.0;
				double kerf2 = bevel2.GetKerf(bevelCuttingType_0, configuration2.CuttingOffset, configuration2.BevelSetting.CuttingAmperage, configuration2.BevelSetting.WorkDistance, configuration2, out cuttingSpeed2);
				IDrawObject drawObject3 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(kerf2, offsetInside, closeShapeTool_0);
				if (drawObject3 == null)
				{
					closeShapeTool_0 = null;
					return;
				}
				bevel2.FeedRate = cuttingSpeed2;
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					bevel2.TopOffsetValue = kerf2;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject = drawObject3;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.TopBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel.OffsetTopBevel = false;
					closeShapeTool_0.IsTopBevelDirty = true;
					break;
				case BevelCuttingType.Bottom:
					bevel2.BottomOffsetValue = kerf2;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject = drawObject3;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].BevelObjects.BottomBevelObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
					closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel.OffsetBottomBevel = false;
					closeShapeTool_0.IsBottomBevelDirty = true;
					break;
				}
				return;
			}
		}
		bool bool_2 = false;
		bool bool_3 = false;
		if (bool_0)
		{
			bool_1 = false;
		}
		if (bool_1)
		{
			bool_1 = !GeneratedCurveAddRemoveHelper.smethod_30(bevelCuttingType_0, closeShapeTool_0.IsOuterShape);
		}
		List<IDrawObject> list = null;
		list = smethod_37(bevelCuttingType_0, offsetShape_0, closeShapeTool_0, bool_0, ref bool_2, ref bool_3, bool_1);
		if (list == null)
		{
			closeShapeTool_0 = null;
			return;
		}
		closeShapeTool_0.CloseShapeParam.DrawingObjects = list;
		closeShapeTool_0.IsTopBevelDirty = bool_2;
		closeShapeTool_0.IsBottomBevelDirty = bool_3;
	}

	private static List<IDrawObject> smethod_37(BevelCuttingType bevelCuttingType_0, OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
	{
		bool flag = false;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		new Dictionary<IDrawObject, List<IDrawObject>>();
		IDrawObject drawObject = null;
		IDrawObject drawObject2 = null;
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_ = RemoveVerySmallObjects(list_);
		List<IDrawObject> list_2 = new List<IDrawObject>();
		for (int i = 0; i < list_.Count; i++)
		{
			string id = list_[i].Id;
			string id2 = list_[i].Id;
			IDrawObject drawObject3 = list_[i];
			switch (drawObject3.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list3 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list3.Add(polylinePoints2[0]);
					polylinePoints2 = list3.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list4 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list4.ToArray();
				list_2.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject3;
				if (arcTool.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
				AssignExistingObjectId(drawObject3, curveTool);
				drawObject3 = curveTool;
				id2 = drawObject3.Id;
				goto default;
			}
			default:
				list_2.Add(drawObject3);
				dictionary.Add(id, id2);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list2 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list2.Add(polylinePoints[0]);
					polylinePoints = list2.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_2.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		ArrangeShapesInStartEndFormat(ref list_2);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_2);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection direction = GetDirection(ienumerable_);
		bool flag2 = !closeShapeTool_0.IsOuterShape;
		if (bevelCuttingType_0 == BevelCuttingType.Top)
		{
			flag2 = closeShapeTool_0.IsOuterShape;
		}
		if (flag2)
		{
			direction = CommonEnums.eArc3PDirection.kCCW;
			list_2 = ArrangeShapesInContinuousOrder(list_2, CommonEnums.eArc3PDirection.kCCW);
		}
		else
		{
			direction = CommonEnums.eArc3PDirection.kCW;
			list_2 = ArrangeShapesInContinuousOrder(list_2, CommonEnums.eArc3PDirection.kCW);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_2, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list5 = new List<IDrawObject>();
			for (int j = 0; j < num; j++)
			{
				IDrawObject drawObject4 = list_2[0].Clone();
				AssignExistingObjectId(list_2[0], drawObject4);
				list5.Add(drawObject4);
				list_2.RemoveAt(0);
			}
			list_2.AddRange(list5);
		}
		List<IDrawObject> list6 = new List<IDrawObject>();
		list6.AddRange(list_2.CloneWithSameId());
		bool isOuterShape = closeShapeTool_0.IsOuterShape;
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_2.ToList());
		closeShapeTool.IsOuterShape = isOuterShape;
		Configuration configuration = Configuration.GetConfiguration();
		double cuttingAmperage = configuration.BevelSetting.CuttingAmperage;
		double workDistance = configuration.BevelSetting.WorkDistance;
		double cuttingSpeed = 0.0;
		List<int> list7 = new List<int>();
		bool flag3 = false;
		int num2 = 0;
		List<IDrawObject> list_3;
		while (true)
		{
			if (num2 < list_2.Count)
			{
				if (list_2[num2].ShapeParam.IsGeneratedOrReplacementObjectOrConvertedToNormal())
				{
					list7.Add(num2);
				}
				double num3 = 0.0;
				IBevel bevel = list_2[num2].ShapeParam.Bevel;
				if (bevel != null)
				{
					switch (bevelCuttingType_0)
					{
					case BevelCuttingType.Top:
						if (!bevel.OffsetTopBevel)
						{
							if (list_2[num2].BevelObjects.TopBevelObject != null)
							{
								IDrawObject drawObject6 = list_2[num2].BevelObjects.TopBevelObject;
								if (drawObject6.ObjectType == CommonEnums.eShape.Arc)
								{
									CurveTool curveTool6 = ArcHelper.ConvertArcToCurve(drawObject6 as ArcTool);
									drawObject6 = curveTool6;
									if (list_2[num2].ObjectType == CommonEnums.eShape.Curve)
									{
										CurveTool curveTool7 = list_2[num2] as CurveTool;
										if (curveTool7.CurveParam.Direction != (drawObject6 as CurveTool).CurveParam.Direction)
										{
											(drawObject6 as CurveTool).CurveParam.ChangeParameterOrder();
										}
									}
								}
								else if (drawObject6.ObjectType == CommonEnums.eShape.Line)
								{
									LineTool lineTool3 = drawObject6 as LineTool;
									LineTool lineTool4 = null;
									if (list_2[num2].ObjectType == CommonEnums.eShape.Line)
									{
										lineTool4 = list_2[num2] as LineTool;
									}
									else if (list_2[num2].ObjectType == CommonEnums.eShape.Curve)
									{
										CurveTool curveTool8 = list_2[num2] as CurveTool;
										lineTool4 = LineTool.GetLine(new LineParameter(curveTool8.CurveParam.StartPoint, curveTool8.CurveParam.EndPoint));
										CurveTool curveTool9 = list6[num2] as CurveTool;
										LineTool line2 = LineTool.GetLine(new LineParameter(curveTool9.CurveParam.StartPoint, curveTool9.CurveParam.EndPoint));
										AssignExistingObjectId(list6[num2], line2);
										list6[num2] = line2;
									}
									if (lineTool4 != null && !lineTool3.LineParam.Angle.Round().Equals(lineTool4.LineParam.Angle.Round()))
									{
										(drawObject6 as LineTool).LineParam.ChangeParameterOrder();
									}
								}
								drawObject6.ShapeParam.IsConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
								drawObject6.ShapeParam.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
								drawObject6.ShapeParam.IsLastCut = list_2[num2].ShapeParam.IsLastCut;
								AssignExistingObjectId(list_2[num2], drawObject6);
								list_2[num2] = drawObject6;
								list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
							}
							goto IL_0d63;
						}
						if (bevel.TopAngle == 0.0 || bevel.TopHeight == 0.0)
						{
							list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
							if (list_2[num2].BevelObjects != null && list_2[num2].BevelObjects.TopBevelObject != null)
							{
								list_2[num2].BevelObjects.TopBevelObject = null;
								list_2[num2].BevelObjects.TopBevelAttachedObjects = null;
								flag = true;
							}
							goto IL_0d63;
						}
						break;
					case BevelCuttingType.Bottom:
						if (!bevel.OffsetBottomBevel)
						{
							if (list_2[num2].BevelObjects.BottomBevelObject != null)
							{
								IDrawObject drawObject5 = list_2[num2].BevelObjects.BottomBevelObject;
								if (drawObject5.ObjectType == CommonEnums.eShape.Arc)
								{
									CurveTool curveTool2 = ArcHelper.ConvertArcToCurve(drawObject5 as ArcTool);
									drawObject5 = curveTool2;
									if (list_2[num2].ObjectType == CommonEnums.eShape.Curve)
									{
										CurveTool curveTool3 = list_2[num2] as CurveTool;
										if (curveTool3.CurveParam.Direction != (drawObject5 as CurveTool).CurveParam.Direction)
										{
											(drawObject5 as CurveTool).CurveParam.ChangeParameterOrder();
										}
									}
								}
								else if (drawObject5.ObjectType == CommonEnums.eShape.Line)
								{
									LineTool lineTool = drawObject5 as LineTool;
									LineTool lineTool2 = null;
									if (list_2[num2].ObjectType == CommonEnums.eShape.Line)
									{
										lineTool2 = list_2[num2] as LineTool;
									}
									else if (list_2[num2].ObjectType == CommonEnums.eShape.Curve)
									{
										CurveTool curveTool4 = list_2[num2] as CurveTool;
										lineTool2 = LineTool.GetLine(new LineParameter(curveTool4.CurveParam.StartPoint, curveTool4.CurveParam.EndPoint));
										CurveTool curveTool5 = list6[num2] as CurveTool;
										LineTool line = LineTool.GetLine(new LineParameter(curveTool5.CurveParam.StartPoint, curveTool5.CurveParam.EndPoint));
										AssignExistingObjectId(list6[num2], line);
										list6[num2] = line;
									}
									if (lineTool2 != null && !lineTool.LineParam.Angle.Round().Equals(lineTool2.LineParam.Angle.Round()))
									{
										(drawObject5 as LineTool).LineParam.ChangeParameterOrder();
									}
								}
								drawObject5.ShapeParam.IsConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
								drawObject5.ShapeParam.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
								drawObject5.ShapeParam.IsLastCut = list_2[num2].ShapeParam.IsLastCut;
								drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo = list_2[num2].ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
								AssignExistingObjectId(list_2[num2], drawObject5);
								list_2[num2] = drawObject5;
								list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
							}
							goto IL_0d63;
						}
						if (bevel.BottomAngle == 0.0 || bevel.BottomHeight == 0.0)
						{
							list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Normal;
							if (list_2[num2].BevelObjects != null && list_2[num2].BevelObjects.BottomBevelObject != null)
							{
								list_2[num2].BevelObjects.BottomBevelObject = null;
								list_2[num2].BevelObjects.BottomBevelAttachedObjects = null;
								flag = true;
							}
							goto IL_0d63;
						}
						break;
					}
					double calculatedOffset = 0.0;
					num3 = bevel.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out calculatedOffset);
					bevel.FeedRate = cuttingSpeed;
					switch (bevelCuttingType_0)
					{
					case BevelCuttingType.Top:
						bevel.TopOffsetValue = num3;
						break;
					case BevelCuttingType.Bottom:
						bevel.BottomOffsetValue = num3;
						break;
					}
					if (!(calculatedOffset > 0.0))
					{
						break;
					}
					flag = true;
					bool isConvertedToNormal = list_2[num2].ShapeParam.IsConvertedToNormal;
					bool isReplacementObject = list_2[num2].ShapeParam.IsReplacementObject;
					bool isLastCut = list_2[num2].ShapeParam.IsLastCut;
					bool offsetInside = offsetShape_0.OffsetInside;
					if (num3 < 0.0)
					{
						num3 = 0.0 - num3;
						if (!flag3)
						{
							flag3 = true;
							offsetShape_0.OffsetInside = !offsetInside;
						}
					}
					switch (list_2[num2].ObjectType)
					{
					case CommonEnums.eShape.Curve:
					{
						CurveParameter curveParameter_ = (CurveParameter)list_2[num2].ShapeParam;
						curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, num3, offsetShape_0.OffsetInside, closeShapeTool, direction);
						curveParameter_.IsGenerated = list_2[num2].ShapeParam.IsGenerated;
						if (curveParameter_.Radius > 0.0)
						{
							list_2[num2].ShapeParam = curveParameter_;
							list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
							list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
							list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
							list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
							list_2[num2].ShapeParam.IsLastCut = isLastCut;
							break;
						}
						_ = list6[num2].ShapeParam;
						LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle(list6[num2] as CurveTool);
						tangentLineAtBisectorAngle.FamilyId = list6[num2].FamilyId;
						AssignExistingObjectId(list6[num2], tangentLineAtBisectorAngle);
						list_2[num2] = tangentLineAtBisectorAngle;
						IDrawObject drawObject7 = tangentLineAtBisectorAngle.Clone();
						AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject7);
						list6[num2] = drawObject7;
						list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
						list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
						list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
						list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
						list_2[num2].ShapeParam.IsLastCut = isLastCut;
						if (list7.Contains(num2))
						{
							list7.Remove(num2);
						}
						num2--;
						break;
					}
					case CommonEnums.eShape.Line:
						list_2[num2].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_2[num2].ShapeParam, num3, offsetShape_0.OffsetInside, closeShapeTool);
						list_2[num2].BevelOperationMode = CommonEnums.BevelOperationMode.Bevel;
						list_2[num2].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
						list_2[num2].ShapeParam.IsConvertedToNormal = isConvertedToNormal;
						list_2[num2].ShapeParam.IsReplacementObject = isReplacementObject;
						list_2[num2].ShapeParam.IsLastCut = isLastCut;
						list_2[num2] = OneBlastingHelper.smethod_15(list_2[num2], list6);
						break;
					}
				}
				goto IL_0d63;
			}
			if ((bevelCuttingType_0 == BevelCuttingType.Top && closeShapeTool_0.IsOuterShape) || (bevelCuttingType_0 == BevelCuttingType.Bottom && !closeShapeTool_0.IsOuterShape))
			{
				list7.Reverse();
				foreach (int item in list7)
				{
					list_2.RemoveAt(item);
					list6.RemoveAt(item);
				}
			}
			if (list_2.Count < 2)
			{
				return null;
			}
			if (list_2.Count == 2)
			{
				IDrawObject drawObject8 = list_2[0];
				IDrawObject drawObject9 = list_2[1];
				if (drawObject8.ObjectType == CommonEnums.eShape.Line && drawObject9.ObjectType == CommonEnums.eShape.Line)
				{
					return null;
				}
			}
			list_2.RemoveAll((IDrawObject drawObject26) => drawObject26 == null);
			list_3 = new List<IDrawObject>();
			if (list_2.Count == 1)
			{
				list_3.AddRange(list_2);
				if (list_3 != null && list_3.Count != 0)
				{
					IDrawObject drawObject10 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject26) => drawObject26.Id == list_3.First().Id).FirstOrDefault();
					if (drawObject10 != null)
					{
						OrderShape(drawObject10, list_3.First());
					}
					for (int num4 = 0; num4 < list_3.Count; num4++)
					{
						IDrawObject drawObject11 = list_3[num4];
						if (drawObject11.ObjectType == CommonEnums.eShape.Curve)
						{
							CurveParameter curveParameter = (CurveParameter)drawObject11.ShapeParam;
							if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
							{
								curveParameter.ChangeParameterOrder();
							}
							ArcTool arcTool2 = ArcHelper.ConvertCurveToArc(drawObject11 as CurveTool);
							AssignExistingObjectId(drawObject11, arcTool2);
							list_3[num4] = arcTool2;
						}
					}
					if (flag)
					{
						switch (bevelCuttingType_0)
						{
						case BevelCuttingType.Top:
							closeShapeTool_0.IsTopBevelDirty = true;
							bool_1 = true;
							break;
						case BevelCuttingType.Bottom:
							closeShapeTool_0.IsBottomBevelDirty = true;
							bool_2 = true;
							break;
						}
					}
					using (List<IDrawObject>.Enumerator enumerator2 = list_3.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Func<KeyValuePair<string, string>, bool> func = null;
							IDrawObject idrawObject_0 = enumerator2.Current;
							func = (KeyValuePair<string, string> keyValuePair) => keyValuePair.Value == idrawObject_0.Id;
							KeyValuePair<string, string> keyValuePair_0 = dictionary.Where(func).FirstOrDefault();
							if (keyValuePair_0.Key == null)
							{
								continue;
							}
							IDrawObject drawObject12 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject26) => drawObject26.Id == keyValuePair_0.Key).FirstOrDefault();
							if (drawObject12 == null)
							{
								continue;
							}
							switch (bevelCuttingType_0)
							{
							case BevelCuttingType.Top:
								if (flag && drawObject12.ShapeParam.Bevel != null)
								{
									drawObject12.ShapeParam.Bevel.OffsetTopBevel = false;
								}
								drawObject12.BevelObjects.TopBevelObject = idrawObject_0;
								break;
							case BevelCuttingType.Bottom:
								if (flag && drawObject12.ShapeParam.Bevel != null)
								{
									drawObject12.ShapeParam.Bevel.OffsetBottomBevel = false;
								}
								drawObject12.BevelObjects.BottomBevelObject = idrawObject_0;
								break;
							}
						}
					}
					return closeShapeTool_0.CloseShapeParam.DrawingObjects;
				}
				return null;
			}
			if (bool_0 && flag)
			{
				IDrawObject drawObject13 = null;
				List<IDrawObject> list8 = null;
				bool bool_4 = !closeShapeTool_0.IsOuterShape;
				IDrawObject drawObject14 = list6.Where((IDrawObject drawObject26) => drawObject26.ShapeParam.Bevel != null).FirstOrDefault();
				if (drawObject14 == null)
				{
					return null;
				}
				IBevel bevel2 = drawObject14.ShapeParam.Bevel;
				double calculatedOffset2 = 0.0;
				double kerf = bevel2.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out calculatedOffset2);
				for (int num5 = 0; num5 < list_2.Count; num5++)
				{
					int num6 = (num5 + 1) % list_2.Count;
					IDrawObject drawObject15 = list_2[num5];
					IDrawObject drawObject16 = list_2[num6];
					if (calculatedOffset2 <= 0.0)
					{
						continue;
					}
					if (drawObject15.ObjectType == CommonEnums.eShape.Line && drawObject16.ObjectType == CommonEnums.eShape.Line)
					{
						LineTool lineTool5 = drawObject15.Clone() as LineTool;
						AssignExistingObjectId(drawObject15, lineTool5);
						LineTool lineTool6 = drawObject16.Clone() as LineTool;
						AssignExistingObjectId(drawObject16, lineTool6);
						LineParameter lineParameter = (LineParameter)list6[num5].ShapeParam;
						list8 = MeetBevelLines(lineTool5, lineTool6, kerf, bool_4, lineParameter.EndPoint, direction);
					}
					else if (drawObject15.ObjectType == CommonEnums.eShape.Line && drawObject16.ObjectType == CommonEnums.eShape.Curve)
					{
						LineTool lineTool7 = drawObject15.Clone() as LineTool;
						AssignExistingObjectId(drawObject15, lineTool7);
						CurveTool curveTool10 = drawObject16.Clone() as CurveTool;
						AssignExistingObjectId(drawObject16, curveTool10);
						LineParameter lineParameter2 = (LineParameter)list6[num5].ShapeParam;
						list8 = MeetBevelLineCurve(lineTool7, curveTool10, kerf, bool_4, lineParameter2.EndPoint, direction);
					}
					else if (drawObject15.ObjectType == CommonEnums.eShape.Curve && drawObject16.ObjectType == CommonEnums.eShape.Line)
					{
						CurveTool curveTool11 = drawObject15.Clone() as CurveTool;
						AssignExistingObjectId(drawObject15, curveTool11);
						LineTool lineTool8 = drawObject16.Clone() as LineTool;
						AssignExistingObjectId(drawObject16, lineTool8);
						CurveParameter curveParameter2 = (CurveParameter)list6[num5].ShapeParam;
						list8 = ((drawObject13 == null) ? MeetBevelCurveLine(curveTool11, lineTool8, kerf, bool_4, curveParameter2.EndPoint, direction) : MeetBevelCurveLine(drawObject13 as CurveTool, lineTool8, kerf, bool_4, curveParameter2.EndPoint, direction));
					}
					else if (drawObject15.ObjectType == CommonEnums.eShape.Curve && drawObject16.ObjectType == CommonEnums.eShape.Curve)
					{
						CurveTool curveTool12 = drawObject15.Clone() as CurveTool;
						AssignExistingObjectId(drawObject15, curveTool12);
						CurveTool curveTool13 = drawObject16.Clone() as CurveTool;
						AssignExistingObjectId(drawObject16, curveTool13);
						CurveParameter curveParameter3 = (CurveParameter)list6[num5].ShapeParam;
						list8 = MeetBevelCurveCurve(curveTool12, curveTool13, kerf, bool_4, curveParameter3.EndPoint, direction);
					}
					else if (drawObject15.ObjectType == CommonEnums.eShape.Circle && drawObject16.ObjectType == CommonEnums.eShape.Circle)
					{
						if (list8 == null)
						{
							list8 = new List<IDrawObject>();
						}
						list8.Add(drawObject15);
						list8.Add(drawObject16);
					}
					if (!list8.IsNullOrEmpty())
					{
						for (int num7 = 0; num7 < list8.Count; num7++)
						{
							IDrawObject drawObject17 = list8[num7];
							if (drawObject17.ShapeParam.Bevel == null)
							{
								drawObject17.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
							}
						}
						if (num5 > 0)
						{
							UnitPoint[] array = list8[0].ShapeParam.Points;
							if (drawObject15.ObjectType == CommonEnums.eShape.Curve && (drawObject15.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
							{
								array = new UnitPoint[3]
								{
									drawObject13.ShapeParam.Points[2],
									array[1],
									array[0]
								};
							}
							else
							{
								ref UnitPoint reference = ref array[0];
								reference = drawObject13.ShapeParam.Points[0];
							}
							list8[0].ShapeParam.Points = array;
						}
						if (list8.Count == 2)
						{
							list_3.Add(list8[0]);
						}
						else if (list8.Count > 2)
						{
							for (int num8 = 0; num8 < list8.Count - 1; num8++)
							{
								list_3.Add(list8[num8]);
							}
						}
						drawObject13 = list8.Last();
						if (num6 == 0)
						{
							IDrawObject drawObject18 = list_3.First();
							UnitPoint[] array2 = drawObject18.ShapeParam.Points;
							if (drawObject18.ObjectType == CommonEnums.eShape.Curve && (drawObject18.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
							{
								array2 = new UnitPoint[3]
								{
									drawObject13.ShapeParam.Points[2],
									array2[1],
									array2[0]
								};
							}
							else
							{
								ref UnitPoint reference2 = ref array2[0];
								reference2 = drawObject13.ShapeParam.Points[0];
							}
							drawObject18.ShapeParam.Points = array2;
						}
						continue;
					}
					return null;
				}
				ResolveLoops(ref list_3);
				if (list_3 != null && list_3.Count > 0)
				{
					bevel2 = null;
					drawObject14 = list_3.Where((IDrawObject drawObject26) => drawObject26.ShapeParam.Bevel != null).FirstOrDefault();
					if (drawObject14 != null)
					{
						bevel2 = drawObject14.ShapeParam.Bevel;
					}
					foreach (IDrawObject item2 in list_3)
					{
						if (item2.ShapeParam.Bevel == null)
						{
							item2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
						}
					}
				}
			}
			else
			{
				bool flag4 = false;
				if (bool_3)
				{
					IDrawObject drawObject19 = null;
					List<IDrawObject> list9 = null;
					bool bool_5 = !closeShapeTool_0.IsOuterShape;
					for (int num9 = 0; num9 < list_2.Count; num9++)
					{
						int num10 = (num9 + 1) % list_2.Count;
						IDrawObject drawObject20 = list_2[num9];
						IDrawObject drawObject21 = list_2[num10];
						if (drawObject20.ShapeParam.HasBevel(bevelCuttingType_0) && drawObject21.ShapeParam.HasBevel(bevelCuttingType_0))
						{
							if (!BevelShapeHelper.smethod_12(bevelCuttingType_0, drawObject20, drawObject21))
							{
								drawObject19 = null;
								list_3.Add(drawObject20);
								continue;
							}
							IBevel bevel3 = drawObject20.ShapeParam.Bevel;
							double calculatedOffset3 = 0.0;
							double kerf2 = bevel3.GetKerf(bevelCuttingType_0, configuration.CuttingOffset, cuttingAmperage, workDistance, configuration, out cuttingSpeed, out calculatedOffset3);
							if (calculatedOffset3 <= 0.0)
							{
								drawObject19 = null;
								list_3.Add(drawObject20);
								continue;
							}
							if (drawObject20.ObjectType == CommonEnums.eShape.Line && drawObject21.ObjectType == CommonEnums.eShape.Line)
							{
								LineTool lineTool9 = drawObject20.Clone() as LineTool;
								AssignExistingObjectId(drawObject20, lineTool9);
								LineTool lineTool10 = drawObject21.Clone() as LineTool;
								AssignExistingObjectId(drawObject21, lineTool10);
								LineParameter lineParameter3 = (LineParameter)list6[num9].ShapeParam;
								list9 = MeetBevelLines(lineTool9, lineTool10, kerf2, bool_5, lineParameter3.EndPoint, direction);
							}
							else if (drawObject20.ObjectType == CommonEnums.eShape.Line && drawObject21.ObjectType == CommonEnums.eShape.Curve)
							{
								LineTool lineTool11 = drawObject20.Clone() as LineTool;
								AssignExistingObjectId(drawObject20, lineTool11);
								CurveTool curveTool14 = drawObject21.Clone() as CurveTool;
								AssignExistingObjectId(drawObject21, curveTool14);
								LineParameter lineParameter4 = (LineParameter)list6[num9].ShapeParam;
								list9 = MeetBevelLineCurve(lineTool11, curveTool14, kerf2, bool_5, lineParameter4.EndPoint, direction);
							}
							else if (drawObject20.ObjectType == CommonEnums.eShape.Curve && drawObject21.ObjectType == CommonEnums.eShape.Line)
							{
								CurveTool curveTool15 = drawObject20.Clone() as CurveTool;
								AssignExistingObjectId(drawObject20, curveTool15);
								LineTool lineTool12 = drawObject21.Clone() as LineTool;
								AssignExistingObjectId(drawObject21, lineTool12);
								CurveParameter curveParameter4 = (CurveParameter)list6[num9].ShapeParam;
								list9 = ((drawObject19 == null) ? MeetBevelCurveLine(curveTool15, lineTool12, kerf2, bool_5, curveParameter4.EndPoint, direction) : MeetBevelCurveLine(drawObject19 as CurveTool, lineTool12, kerf2, bool_5, curveParameter4.EndPoint, direction));
							}
							else if (drawObject20.ObjectType == CommonEnums.eShape.Curve && drawObject21.ObjectType == CommonEnums.eShape.Curve)
							{
								CurveTool curveTool16 = drawObject20.Clone() as CurveTool;
								AssignExistingObjectId(drawObject20, curveTool16);
								CurveTool curveTool17 = drawObject21.Clone() as CurveTool;
								AssignExistingObjectId(drawObject21, curveTool17);
								CurveParameter curveParameter5 = (CurveParameter)list6[num9].ShapeParam;
								list9 = MeetBevelCurveCurve(curveTool16, curveTool17, kerf2, bool_5, curveParameter5.EndPoint, direction);
							}
							else if (drawObject20.ObjectType == CommonEnums.eShape.Circle && drawObject21.ObjectType == CommonEnums.eShape.Circle)
							{
								if (list9 == null)
								{
									list9 = new List<IDrawObject>();
								}
								list9.Add(drawObject20);
								list9.Add(drawObject21);
							}
							if (list9.IsNullOrEmpty())
							{
								drawObject19 = null;
								list_3.Add(drawObject20);
								continue;
							}
							flag4 = true;
							list_3.Remove(drawObject20);
							for (int num11 = 0; num11 < list9.Count; num11++)
							{
								IDrawObject drawObject22 = list9[num11];
								if (drawObject22.ShapeParam.Bevel == null)
								{
									drawObject22.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel3);
								}
							}
							if (num9 > 0 && drawObject19 != null)
							{
								UnitPoint[] array3 = list9[0].ShapeParam.Points;
								if (drawObject20.ObjectType == CommonEnums.eShape.Curve && (drawObject20.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
								{
									array3 = new UnitPoint[3]
									{
										drawObject19.ShapeParam.Points[2],
										array3[1],
										array3[0]
									};
								}
								else
								{
									ref UnitPoint reference3 = ref array3[0];
									reference3 = drawObject19.ShapeParam.Points[0];
								}
								list9[0].ShapeParam.Points = array3;
							}
							if (list9.Count == 2)
							{
								list_3.Add(list9[0]);
							}
							else if (list9.Count > 2)
							{
								for (int num12 = 0; num12 < list9.Count - 1; num12++)
								{
									list_3.Add(list9[num12]);
								}
							}
							drawObject19 = list9.Last();
							if (num10 == 0)
							{
								IDrawObject drawObject23 = list_3.First();
								UnitPoint[] array4 = drawObject23.ShapeParam.Points;
								if (drawObject23.ObjectType == CommonEnums.eShape.Curve && (drawObject23.ShapeParam as CurveParameter).Direction == CommonEnums.eArc3PDirection.kCW)
								{
									array4 = new UnitPoint[3]
									{
										drawObject19.ShapeParam.Points[2],
										array4[1],
										array4[0]
									};
								}
								else
								{
									ref UnitPoint reference4 = ref array4[0];
									reference4 = drawObject19.ShapeParam.Points[0];
								}
								drawObject23.ShapeParam.Points = array4;
							}
						}
						else
						{
							drawObject19 = null;
							list_3.Add(drawObject20);
						}
					}
				}
				else
				{
					list_3.AddRange(list_2);
				}
				list_3.RemoveAll((IDrawObject drawObject26) => drawObject26.BevelOperationMode == CommonEnums.BevelOperationMode.Normal);
				if (flag4)
				{
					ResolveLoops(ref list_3);
				}
			}
			if (list_3.IsNullOrEmpty())
			{
				return null;
			}
			shapePoints = GetShapePoints(list_3);
			ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			direction = GetDirection(ienumerable_);
			if (!closeShapeTool_0.IsOuterShape)
			{
				list_3 = ArrangeShapesInContinuousOrder(list_3, CommonEnums.eArc3PDirection.kCCW, bool_0: true);
			}
			else
			{
				list_3 = ArrangeShapesInContinuousOrder(list_3, CommonEnums.eArc3PDirection.kCW, bool_0: true);
			}
			for (int num13 = 0; num13 < list_3.Count; num13++)
			{
				IDrawObject drawObject24 = list_3[num13];
				if (drawObject24.ObjectType == CommonEnums.eShape.Curve)
				{
					ArcTool arcTool3 = ArcHelper.ConvertCurveToArc(drawObject24 as CurveTool);
					AssignExistingObjectId(drawObject24, arcTool3);
					list_3[num13] = arcTool3;
				}
			}
			if (flag)
			{
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					closeShapeTool_0.IsTopBevelDirty = true;
					bool_1 = true;
					break;
				case BevelCuttingType.Bottom:
					closeShapeTool_0.IsBottomBevelDirty = true;
					bool_2 = true;
					break;
				}
			}
			foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				if (drawingObject.BevelObjects != null)
				{
					switch (bevelCuttingType_0)
					{
					case BevelCuttingType.Top:
						drawingObject.BevelObjects.TopBevelObject = null;
						drawingObject.BevelObjects.TopBevelAttachedObjects = null;
						break;
					case BevelCuttingType.Bottom:
						drawingObject.BevelObjects.BottomBevelObject = null;
						drawingObject.BevelObjects.BottomBevelAttachedObjects = null;
						break;
					}
				}
			}
			drawObject = null;
			drawObject2 = null;
			list = new List<IDrawObject>();
			for (int num14 = 0; num14 < list_3.Count; num14++)
			{
				IDrawObject idrawObject_1 = list_3[num14];
				if (idrawObject_1 == null)
				{
					continue;
				}
				if (idrawObject_1.ShapeParam.IsGeneratedObject())
				{
					list.Add(idrawObject_1);
				}
				KeyValuePair<string, string> keyValuePair_1 = dictionary.Where((KeyValuePair<string, string> keyValuePair) => keyValuePair.Value == idrawObject_1.Id).FirstOrDefault();
				if (keyValuePair_1.Key == null)
				{
					if (!list.Exists((IDrawObject drawObject26) => drawObject26 == idrawObject_1))
					{
						list.Add(idrawObject_1);
					}
					continue;
				}
				IDrawObject drawObject25 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject26) => drawObject26.Id == keyValuePair_1.Key).FirstOrDefault();
				if (drawObject25 == null)
				{
					continue;
				}
				if (drawObject == null)
				{
					drawObject = drawObject25;
				}
				if (drawObject2 == null && drawObject != drawObject25)
				{
					drawObject2 = drawObject25;
					if (list.Count > 0)
					{
						switch (bevelCuttingType_0)
						{
						case BevelCuttingType.Top:
							if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
							{
								drawObject.BevelObjects.TopBevelAttachedObjects = new List<IDrawObject>();
							}
							drawObject.BevelObjects.TopBevelAttachedObjects.AddRange(list.ToList());
							if (drawObject2.BevelObjects.TopBevelAttachedObjects == null)
							{
								drawObject2.BevelObjects.TopBevelAttachedObjects = new List<IDrawObject>();
							}
							drawObject2.BevelObjects.TopBevelAttachedObjects.AddRange(list.ToList());
							break;
						case BevelCuttingType.Bottom:
							if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
							{
								drawObject.BevelObjects.BottomBevelAttachedObjects = new List<IDrawObject>();
							}
							drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange(list.ToList());
							if (drawObject2.BevelObjects.BottomBevelAttachedObjects == null)
							{
								drawObject2.BevelObjects.BottomBevelAttachedObjects = new List<IDrawObject>();
							}
							drawObject2.BevelObjects.BottomBevelAttachedObjects.AddRange(list.ToList());
							break;
						}
					}
					drawObject = drawObject2;
					drawObject2 = null;
					list.Clear();
				}
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					if (flag && drawObject25.ShapeParam.Bevel != null)
					{
						drawObject25.ShapeParam.Bevel.OffsetTopBevel = false;
					}
					drawObject25.BevelObjects.TopBevelObject = idrawObject_1;
					break;
				case BevelCuttingType.Bottom:
					if (flag && drawObject25.ShapeParam.Bevel != null)
					{
						drawObject25.ShapeParam.Bevel.OffsetBottomBevel = false;
					}
					drawObject25.BevelObjects.BottomBevelObject = idrawObject_1;
					break;
				}
			}
			if (list.Count > 0)
			{
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					if (drawObject != null)
					{
						if (drawObject.BevelObjects.TopBevelAttachedObjects == null)
						{
							drawObject.BevelObjects.TopBevelAttachedObjects = new List<IDrawObject>();
						}
						drawObject.BevelObjects.TopBevelAttachedObjects.AddRange(list.ToList());
					}
					if (drawObject2 != null)
					{
						if (drawObject2.BevelObjects.TopBevelAttachedObjects == null)
						{
							drawObject2.BevelObjects.TopBevelAttachedObjects = new List<IDrawObject>();
						}
						drawObject2.BevelObjects.TopBevelAttachedObjects.AddRange(list.ToList());
					}
					break;
				case BevelCuttingType.Bottom:
					if (drawObject != null)
					{
						if (drawObject.BevelObjects.BottomBevelAttachedObjects == null)
						{
							drawObject.BevelObjects.BottomBevelAttachedObjects = new List<IDrawObject>();
						}
						drawObject.BevelObjects.BottomBevelAttachedObjects.AddRange(list.ToList());
					}
					if (drawObject2 != null)
					{
						if (drawObject2.BevelObjects.BottomBevelAttachedObjects == null)
						{
							drawObject2.BevelObjects.BottomBevelAttachedObjects = new List<IDrawObject>();
						}
						drawObject2.BevelObjects.BottomBevelAttachedObjects.AddRange(list.ToList());
					}
					break;
				}
			}
			return closeShapeTool_0.CloseShapeParam.DrawingObjects;
			IL_0d63:
			num2++;
		}
		return null;
	}

	public static List<IDrawObject> MeetBevelLines(LineTool lineTool_0, LineTool lineTool_1, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.MeetTolerance))
		{
			lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
			list.Add(lineTool_0);
			list.Add(lineTool_1);
			return list;
		}
		UnitPoint unitPoint_1 = UnitPoint.Empty;
		if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_1, bool_0: true, bool_1: true))
		{
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
			bool flag2 = LineHelper.IsPointInLine(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
			if (flag && flag2)
			{
				lineTool_0.LineParam.EndPoint = unitPoint_1;
				lineTool_1.LineParam.StartPoint = unitPoint_1;
				_ = lineTool_0.BevelOperationMode;
				if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					lineTool_0.LineParam.Bevel = null;
					lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				_ = lineTool_1.BevelOperationMode;
				if (lineTool_1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					lineTool_1.LineParam.Bevel = null;
					lineTool_1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				list.Add(lineTool_0);
				list.Add(lineTool_1);
			}
			else if (flag)
			{
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				drawObject.ShapeParam.Bevel = null;
				drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject);
				list.Add(lineTool_1);
			}
			else if (flag2)
			{
				IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				drawObject2.ShapeParam.Bevel = null;
				drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject2);
				list.Add(lineTool_1);
			}
			else
			{
				UnitPoint unitPoint = FindOffsetCenterPoint(lineTool_0, lineTool_1, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter = new CurveParameter(lineTool_0.LineParam.EndPoint, unitPoint, lineTool_1.LineParam.StartPoint);
				curveParameter.IsGenerated = true;
				CurveParameter curveParameter2 = curveParameter;
				if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
				{
					IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
					drawObject3.ShapeParam.Bevel = null;
					drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(lineTool_0);
					list.Add(drawObject3);
					list.Add(lineTool_1);
				}
				else
				{
					IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
					drawObject4.ShapeParam.IsGenerated = true;
					drawObject4.ShapeParam.Bevel = null;
					drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(lineTool_0);
					list.Add(drawObject4);
					list.Add(lineTool_1);
				}
			}
		}
		else
		{
			UnitPoint unitPoint2 = FindOffsetCenterPoint(lineTool_0, lineTool_1, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter3 = new CurveParameter(lineTool_0.LineParam.EndPoint, unitPoint2, lineTool_1.LineParam.StartPoint);
			curveParameter3.IsGenerated = true;
			CurveParameter curveParameter4 = curveParameter3;
			if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
			{
				IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
				drawObject5.ShapeParam.Bevel = null;
				drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject5);
				list.Add(lineTool_1);
			}
			else
			{
				IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
				drawObject6.ShapeParam.IsGenerated = true;
				drawObject6.ShapeParam.Bevel = null;
				drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject6);
				list.Add(lineTool_1);
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetBevelLineCurve(LineTool lineTool_0, CurveTool curveTool_0, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
		{
			lineTool_0.LineParam.EndPoint = curveTool_0.CurveParam.StartPoint;
			list.Add(lineTool_0);
			list.Add(curveTool_0);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
		if (num == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
			UnitPoint unitPoint = FindOffsetCenterPoint(lineTool_0, lineSegmentFragmentFromCurve, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(lineTool_0.LineParam.EndPoint, unitPoint, curveTool_0.CurveParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
			{
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				drawObject.ShapeParam.Bevel = null;
				drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject);
				list.Add(curveTool_0);
			}
			else
			{
				IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
				drawObject2.ShapeParam.Bevel = null;
				drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				drawObject2.ShapeParam.IsGenerated = true;
				list.Add(lineTool_0);
				list.Add(drawObject2);
				list.Add(curveTool_0);
			}
		}
		else
		{
			UnitPoint unitPoint2 = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_1 = new UnitPoint(double_4, double_5);
			if (num == 2)
			{
				unitPoint2 = SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_0: true);
			}
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
			bool flag2;
			if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
			{
				lineTool_0.LineParam.EndPoint = unitPoint2;
				curveTool_0.CurveParam.StartPoint = unitPoint2;
				if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					lineTool_0.ShapeParam.Bevel = null;
					lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					curveTool_0.ShapeParam.Bevel = null;
					curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				list.Add(lineTool_0);
				list.Add(curveTool_0);
			}
			else if (flag2)
			{
				IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
				drawObject3.ShapeParam.Bevel = null;
				drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				drawObject3.ShapeParam.IsGenerated = true;
				list.Add(lineTool_0);
				list.Add(drawObject3);
				list.Add(curveTool_0);
			}
			else if (flag)
			{
				IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
				drawObject4.ShapeParam.IsGenerated = true;
				drawObject4.ShapeParam.Bevel = null;
				drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(lineTool_0);
				list.Add(drawObject4);
				list.Add(curveTool_0);
			}
			else
			{
				LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
				UnitPoint unitPoint3 = FindOffsetCenterPoint(lineTool_0, lineSegmentFragmentFromCurve2, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(lineTool_0.LineParam.EndPoint, unitPoint3, curveTool_0.CurveParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
				{
					IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					drawObject5.ShapeParam.Bevel = null;
					drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(lineTool_0);
					list.Add(drawObject5);
					list.Add(curveTool_0);
				}
				else
				{
					IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
					drawObject6.ShapeParam.Bevel = null;
					drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					drawObject6.ShapeParam.IsGenerated = true;
					list.Add(lineTool_0);
					list.Add(drawObject6);
					list.Add(curveTool_0);
				}
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetBevelCurveLine(CurveTool curveTool_0, LineTool lineTool_0, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.MeetTolerance))
		{
			curveTool_0.CurveParam.EndPoint = lineTool_0.LineParam.StartPoint;
			list.Add(curveTool_0);
			list.Add(lineTool_0);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_2, ref double_3, ref double_4, ref double_5);
		if (num == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
			UnitPoint unitPoint = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineTool_0, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(curveTool_0.CurveParam.EndPoint, unitPoint, lineTool_0.LineParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
			{
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				drawObject.ShapeParam.Bevel = null;
				drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject);
				list.Add(lineTool_0);
			}
			else
			{
				IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineTool_0.LineParam.StartPoint));
				drawObject2.ShapeParam.Bevel = null;
				drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject2);
				list.Add(lineTool_0);
			}
		}
		else
		{
			UnitPoint unitPoint2 = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_1 = new UnitPoint(double_4, double_5);
			if (num == 2)
			{
				unitPoint2 = SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_0: false);
			}
			bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
			bool flag2;
			if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
			{
				lineTool_0.LineParam.StartPoint = unitPoint2;
				curveTool_0.CurveParam.EndPoint = unitPoint2;
				if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					lineTool_0.ShapeParam.Bevel = null;
					lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
				{
					curveTool_0.ShapeParam.Bevel = null;
					curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				}
				list.Add(curveTool_0);
				list.Add(lineTool_0);
			}
			else if (flag2)
			{
				IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
				drawObject3.ShapeParam.Bevel = null;
				drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject3);
				list.Add(lineTool_0);
			}
			else if (flag)
			{
				IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
				drawObject4.ShapeParam.Bevel = null;
				drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject4);
				list.Add(lineTool_0);
			}
			else
			{
				LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
				UnitPoint unitPoint3 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve2, lineTool_0, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(curveTool_0.CurveParam.EndPoint, unitPoint3, lineTool_0.LineParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
				{
					IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					drawObject5.ShapeParam.Bevel = null;
					drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(curveTool_0);
					list.Add(drawObject5);
					list.Add(lineTool_0);
				}
				else
				{
					IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
					drawObject6.ShapeParam.Bevel = null;
					drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(curveTool_0);
					list.Add(drawObject6);
					list.Add(lineTool_0);
				}
			}
		}
		return list;
	}

	public static List<IDrawObject> MeetBevelCurveCurve(CurveTool curveTool_0, CurveTool curveTool_1, double double_1, bool bool_0, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
		{
			curveTool_0.CurveParam.EndPoint = curveTool_1.CurveParam.StartPoint;
			list.Add(curveTool_0);
			list.Add(curveTool_1);
			return list;
		}
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		if (CircleHelper.CircleCirlceIntersection(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, curveTool_1.CurveParam.CenterPoint.X, curveTool_1.CurveParam.CenterPoint.Y, curveTool_1.CurveParam.Radius, ref double_2, ref double_3, ref double_4, ref double_5) == 0)
		{
			LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
			LineTool lineSegmentFragmentFromCurve2 = GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
			UnitPoint unitPoint = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
			CurveParameter curveParameter = new CurveParameter(curveTool_0.CurveParam.EndPoint, unitPoint, curveTool_1.CurveParam.StartPoint);
			curveParameter.IsGenerated = true;
			CurveParameter curveParameter2 = curveParameter;
			if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
			{
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
				drawObject.ShapeParam.Bevel = null;
				drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject);
				list.Add(curveTool_1);
			}
			else
			{
				IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, lineSegmentFragmentFromCurve2.LineParam.StartPoint));
				drawObject2.ShapeParam.Bevel = null;
				drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject2);
				list.Add(curveTool_1);
			}
		}
		else
		{
			UnitPoint unitPoint_1 = new UnitPoint(double_2, double_3);
			UnitPoint unitPoint_2 = new UnitPoint(double_4, double_5);
			unitPoint_1 = SelectArcAndArcIntersectionPoint(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
			if (curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
			{
				curveTool_0.CurveParam.EndPoint = unitPoint_1;
			}
			if (curveTool_1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
			{
				curveTool_1.CurveParam.StartPoint = unitPoint_1;
			}
			bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
			bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
			if (flag && flag2)
			{
				ArcHelper.ConnectCurvesToIntersectPoint(curveTool_0.CurveParam, curveTool_1.CurveParam, unitPoint_1);
				list.Add(curveTool_0);
				list.Add(curveTool_1);
			}
			else if (!flag && !flag2)
			{
				LineTool lineSegmentFragmentFromCurve3 = GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
				LineTool lineSegmentFragmentFromCurve4 = GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
				UnitPoint unitPoint2 = FindOffsetCenterPoint(lineSegmentFragmentFromCurve3, lineSegmentFragmentFromCurve4, double_1, bool_0, unitPoint_0, eArc3PDirection_0);
				CurveParameter curveParameter3 = new CurveParameter(curveTool_0.CurveParam.EndPoint, unitPoint2, curveTool_1.CurveParam.StartPoint);
				curveParameter3.IsGenerated = true;
				CurveParameter curveParameter4 = curveParameter3;
				if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
				{
					IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
					drawObject3.ShapeParam.Bevel = null;
					drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(curveTool_0);
					list.Add(drawObject3);
					list.Add(curveTool_1);
				}
				else
				{
					IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineSegmentFragmentFromCurve3.LineParam.EndPoint, lineSegmentFragmentFromCurve4.LineParam.StartPoint));
					drawObject4.ShapeParam.Bevel = null;
					drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
					list.Add(curveTool_0);
					list.Add(drawObject4);
					list.Add(curveTool_1);
				}
			}
			else
			{
				IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
				drawObject5.ShapeParam.Bevel = null;
				drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
				list.Add(curveTool_0);
				list.Add(drawObject5);
				list.Add(curveTool_1);
			}
		}
		return list;
	}

	public static void ReverseOffsetCloseShape(ref CloseShapeTool closeShapeTool_0, OffsetShape offsetShape_0, bool bool_0 = false)
	{
		double offsetBy = offsetShape_0.OffsetBy;
		bool offsetInside = offsetShape_0.OffsetInside;
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.eShape.Rectangle)
		{
			IBevel bevel = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool_0);
			if (drawObject == null)
			{
				closeShapeTool_0 = null;
				return;
			}
			AssignExistingObjectId(closeShapeTool_0.CloseShapeParam.DrawingObjects[0], drawObject);
			AssignExistingBevelObjects(closeShapeTool_0.CloseShapeParam.DrawingObjects[0], drawObject);
			closeShapeTool_0.CloseShapeParam.DrawingObjects[0] = drawObject;
			closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
			return;
		}
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && (closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Arc || closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Curve))
		{
			IDrawObject drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0];
			bool flag = false;
			if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
			{
				flag = ArcHelper.IsArcBecomeCircle(drawObject2 as ArcTool);
			}
			else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
			{
				flag = ArcHelper.IsCurveBecomeCircle(drawObject2 as CurveTool);
			}
			if (flag)
			{
				IBevel bevel2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel;
				IDrawObject drawObject3 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShapeTool_0);
				if (drawObject3 == null)
				{
					closeShapeTool_0 = null;
					return;
				}
				AssignExistingObjectId(closeShapeTool_0.CloseShapeParam.DrawingObjects[0], drawObject3);
				AssignExistingBevelObjects(closeShapeTool_0.CloseShapeParam.DrawingObjects[0], drawObject3);
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0] = drawObject3;
				closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel2);
				return;
			}
		}
		List<IDrawObject> list = (bool_0 ? smethod_39(offsetShape_0, closeShapeTool_0) : smethod_38(offsetShape_0, closeShapeTool_0));
		if (list == null)
		{
			closeShapeTool_0 = null;
		}
		else
		{
			closeShapeTool_0.CloseShapeParam.DrawingObjects = list;
		}
	}

	private static List<IDrawObject> smethod_38(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		list_ = RemoveVerySmallObjects(list_);
		List<IDrawObject> list_2 = new List<IDrawObject>();
		for (int i = 0; i < list_.Count; i++)
		{
			IDrawObject drawObject = list_[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list2 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list2.Add(polylinePoints2[0]);
					polylinePoints2 = list2.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list3 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list3.ToArray();
				list_2.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject;
				if (arcTool.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
				AssignExistingObjectId(drawObject, curveTool);
				drawObject = curveTool;
				goto default;
			}
			default:
				list_2.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_2.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		ArrangeShapesInStartEndFormat(ref list_2);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_2);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list_2);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list_2);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_2);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_2, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list4 = new List<IDrawObject>();
			for (int j = 0; j < num; j++)
			{
				IDrawObject drawObject2 = list_2[0].Clone();
				AssignExistingObjectId(list_2[0], drawObject2);
				list4.Add(drawObject2);
				list_2.RemoveAt(0);
			}
			list_2.AddRange(list4);
		}
		List<IDrawObject> list5 = new List<IDrawObject>();
		list5.AddRange(list_2.CloneWithSameId());
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(list_2.ToList());
		for (int k = 0; k < list_2.Count; k++)
		{
			IBevel bevel = list_2[k].ShapeParam.Bevel;
			switch (list_2[k].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_ = (CurveParameter)list_2[k].ShapeParam;
				curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_.Radius > 0.0)
				{
					list_2[k].ShapeParam = curveParameter_;
					list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
					break;
				}
				_ = list5[k].ShapeParam;
				LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle(list5[k] as CurveTool);
				AssignExistingObjectId(list_2[k], tangentLineAtBisectorAngle);
				list_2[k] = tangentLineAtBisectorAngle;
				IDrawObject drawObject3 = tangentLineAtBisectorAngle.Clone();
				AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject3);
				drawObject3.ShapeParam.IsGenerated = true;
				list5[k] = drawObject3;
				list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				k--;
				break;
			}
			case CommonEnums.eShape.Line:
				list_2[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_2[k].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				list_2[k].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				break;
			}
		}
		if (list_2.Count < 2)
		{
			return null;
		}
		if (list_2.Count == 2)
		{
			IDrawObject drawObject4 = list_2[0];
			IDrawObject drawObject5 = list_2[1];
			if (drawObject4.ObjectType == CommonEnums.eShape.Line && drawObject5.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject6 = null;
		List<IDrawObject> list_3 = new List<IDrawObject>();
		List<IDrawObject> list6 = null;
		int num2 = 0;
		while (true)
		{
			if (num2 < list_2.Count)
			{
				int num3 = (num2 + 1) % list_2.Count;
				IDrawObject drawObject7 = list_2[num2];
				IDrawObject drawObject8 = list_2[num3];
				if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					AssignExistingObjectId(drawObject7, lineTool);
					AssignExistingBevelObjects(drawObject7, lineTool);
					LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, lineTool2);
					AssignExistingBevelObjects(drawObject8, lineTool2);
					LineParameter lineParameter = (LineParameter)list5[num2].ShapeParam;
					list6 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Line && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject7.ShapeParam);
					AssignExistingObjectId(drawObject7, lineTool3);
					AssignExistingBevelObjects(drawObject7, lineTool3);
					CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, curveTool2);
					AssignExistingBevelObjects(drawObject8, curveTool2);
					LineParameter lineParameter2 = (LineParameter)list5[num2].ShapeParam;
					list6 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					AssignExistingObjectId(drawObject7, curveTool3);
					AssignExistingBevelObjects(drawObject7, curveTool3);
					LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, lineTool4);
					AssignExistingBevelObjects(drawObject8, lineTool4);
					CurveParameter curveParameter = (CurveParameter)list5[num2].ShapeParam;
					list6 = ((drawObject6 == null) ? MeetCurveLine(curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject6 as CurveTool, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection));
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Curve && drawObject8.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject7.ShapeParam);
					AssignExistingObjectId(drawObject7, curveTool4);
					AssignExistingBevelObjects(drawObject7, curveTool4);
					CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, curveTool5);
					AssignExistingBevelObjects(drawObject8, curveTool5);
					CurveParameter curveParameter2 = (CurveParameter)list5[num2].ShapeParam;
					list6 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject7.ObjectType == CommonEnums.eShape.Circle && drawObject8.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list6 == null)
					{
						list6 = new List<IDrawObject>();
					}
					list6.Add(drawObject7);
					list6.Add(drawObject8);
				}
				if (list6 == null || list6.Count <= 0)
				{
					break;
				}
				if (num2 > 0)
				{
					UnitPoint[] array = list6[0].ShapeParam.Points;
					if (drawObject7.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject7.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject6.ShapeParam.Points[0];
					}
					list6[0].ShapeParam.Points = array;
				}
				if (list6.Count == 2)
				{
					list_3.Add(list6[0]);
				}
				else if (list6.Count > 2)
				{
					for (int l = 0; l < list6.Count - 1; l++)
					{
						list_3.Add(list6[l]);
					}
				}
				drawObject6 = list6.Last();
				if (num3 == 0)
				{
					IDrawObject drawObject9 = list_3.First();
					UnitPoint[] array2 = drawObject9.ShapeParam.Points;
					if (drawObject9.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject6.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject6.ShapeParam.Points[0];
					}
					drawObject9.ShapeParam.Points = array2;
				}
				num2++;
				continue;
			}
			ResolveLoops(ref list_3);
			if (offsetShape_0.CanResolveLoop)
			{
				ReverseShapes(ref list_3);
			}
			for (int m = 0; m < list_3.Count; m++)
			{
				IDrawObject drawObject10 = list_3[m];
				if (drawObject10.ObjectType == CommonEnums.eShape.Curve)
				{
					ArcTool arcTool2 = ArcHelper.ConvertCurveToArc(drawObject10 as CurveTool);
					AssignExistingObjectId(drawObject10, arcTool2);
					list_3[m] = arcTool2;
				}
			}
			return list_3;
		}
		return null;
	}

	private static List<IDrawObject> smethod_39(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		bool flag = LoopHelper.HasLoops(closeShapeTool_0);
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		if (flag)
		{
			return smethod_40(offsetShape_0, closeShapeTool_0);
		}
		if (flag)
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					IDrawObject drawObject = list[i].Clone();
					OperationInfo operationMode = new OperationInfo(drawObject.OperationMode.Mode);
					switch (drawObject.ObjectType)
					{
					case CommonEnums.eShape.Curve:
						drawObject = drawObject.CloneDrawingObjectWithSameId();
						break;
					case CommonEnums.eShape.Line:
						drawObject.ShapeParam.ChangeParameterOrder();
						break;
					case CommonEnums.eShape.Arc:
						drawObject = ArcHelper.ConvertArcToCurve(drawObject as ArcTool, bool_0: true);
						break;
					}
					drawObject.OperationMode = operationMode;
					list2.Add(drawObject);
				}
				else
				{
					if (list2.Count <= 0)
					{
						continue;
					}
					int num = i - 1;
					int num2 = num - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item in list2)
					{
						list[num2] = item;
						num2++;
					}
					list2.Clear();
				}
			}
		}
		List<IDrawObject> list_ = new List<IDrawObject>();
		for (int j = 0; j < list.Count; j++)
		{
			IDrawObject drawObject2 = list[j];
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject2.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list4.Add(polylinePoints2[0]);
					polylinePoints2 = list4.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list5 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list5.ToArray();
				list_.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject2;
				if (arcTool.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
				AssignExistingObjectId(drawObject2, curveTool);
				drawObject2 = curveTool;
				goto default;
			}
			default:
				list_.Add(drawObject2);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list3.Add(polylinePoints[0]);
					polylinePoints = list3.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		ArrangeShapesInStartEndFormat(ref list_);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list_);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list_);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num3 = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list6 = new List<IDrawObject>();
			for (int k = 0; k < num3; k++)
			{
				IDrawObject drawObject3 = list_[0].Clone();
				AssignExistingObjectId(list_[0], drawObject3);
				list6.Add(drawObject3);
				list_.RemoveAt(0);
			}
			list_.AddRange(list6);
		}
		List<IDrawObject> list7 = new List<IDrawObject>();
		list7.AddRange(list_.CloneWithSameId());
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(list_.ToList());
		for (int l = 0; l < list_.Count; l++)
		{
			IBevel bevel = list_[l].ShapeParam.Bevel;
			switch (list_[l].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_ = (CurveParameter)list_[l].ShapeParam;
				curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_.Radius > 0.0)
				{
					list_[l].ShapeParam = curveParameter_;
					list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
					break;
				}
				_ = list7[l].ShapeParam;
				LineTool tangentLineAtBisectorAngle = ArcHelper.GetTangentLineAtBisectorAngle(list7[l] as CurveTool);
				AssignExistingObjectId(list_[l], tangentLineAtBisectorAngle);
				list_[l] = tangentLineAtBisectorAngle;
				IDrawObject drawObject4 = tangentLineAtBisectorAngle.Clone();
				AssignExistingObjectId(tangentLineAtBisectorAngle, drawObject4);
				drawObject4.ShapeParam.IsGenerated = true;
				list7[l] = drawObject4;
				list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				l--;
				break;
			}
			case CommonEnums.eShape.Line:
				list_[l].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_[l].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				list_[l].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				break;
			}
		}
		if (list_.Count < 2)
		{
			return null;
		}
		if (list_.Count == 2)
		{
			IDrawObject drawObject5 = list_[0];
			IDrawObject drawObject6 = list_[1];
			if (drawObject5.ObjectType == CommonEnums.eShape.Line && drawObject6.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject7 = null;
		List<IDrawObject> list_2 = new List<IDrawObject>();
		List<IDrawObject> list8 = null;
		int num4 = 0;
		while (true)
		{
			if (num4 < list_.Count)
			{
				int num5 = (num4 + 1) % list_.Count;
				IDrawObject drawObject8 = list_[num4];
				IDrawObject drawObject9 = list_[num5];
				if (drawObject8.ObjectType == CommonEnums.eShape.Line && drawObject9.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, lineTool);
					AssignExistingBevelObjects(drawObject8, lineTool);
					LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, lineTool2);
					AssignExistingBevelObjects(drawObject9, lineTool2);
					LineParameter lineParameter = (LineParameter)list7[num4].ShapeParam;
					list8 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject8.ObjectType == CommonEnums.eShape.Line && drawObject9.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, lineTool3);
					AssignExistingBevelObjects(drawObject8, lineTool3);
					CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, curveTool2);
					AssignExistingBevelObjects(drawObject9, curveTool2);
					LineParameter lineParameter2 = (LineParameter)list7[num4].ShapeParam;
					list8 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject8.ObjectType == CommonEnums.eShape.Curve && drawObject9.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, curveTool3);
					AssignExistingBevelObjects(drawObject8, curveTool3);
					LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, lineTool4);
					AssignExistingBevelObjects(drawObject9, lineTool4);
					CurveParameter curveParameter = (CurveParameter)list7[num4].ShapeParam;
					list8 = ((drawObject7 == null) ? MeetCurveLine(curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject7 as CurveTool, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter.EndPoint, eArc3PDirection));
				}
				else if (drawObject8.ObjectType == CommonEnums.eShape.Curve && drawObject9.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject8.ShapeParam);
					AssignExistingObjectId(drawObject8, curveTool4);
					AssignExistingBevelObjects(drawObject8, curveTool4);
					CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, curveTool5);
					AssignExistingBevelObjects(drawObject9, curveTool5);
					CurveParameter curveParameter2 = (CurveParameter)list7[num4].ShapeParam;
					list8 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject8.ObjectType == CommonEnums.eShape.Circle && drawObject9.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list8 == null)
					{
						list8 = new List<IDrawObject>();
					}
					list8.Add(drawObject8);
					list8.Add(drawObject9);
				}
				if (list8 == null || list8.Count <= 0)
				{
					break;
				}
				if (num4 > 0)
				{
					UnitPoint[] array = list8[0].ShapeParam.Points;
					if (drawObject8.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject8.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject7.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject7.ShapeParam.Points[0];
					}
					list8[0].ShapeParam.Points = array;
				}
				if (list8.Count == 2)
				{
					list_2.Add(list8[0]);
				}
				else if (list8.Count > 2)
				{
					for (int m = 0; m < list8.Count - 1; m++)
					{
						list_2.Add(list8[m]);
					}
				}
				drawObject7 = list8.Last();
				if (num5 == 0)
				{
					IDrawObject drawObject10 = list_2.First();
					UnitPoint[] array2 = drawObject10.ShapeParam.Points;
					if (drawObject10.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject10.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject7.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject7.ShapeParam.Points[0];
					}
					drawObject10.ShapeParam.Points = array2;
				}
				num4++;
				continue;
			}
			if (offsetShape_0.CanResolveLoop)
			{
				ResolveLoops(ref list_2);
			}
			ReverseShapes(ref list_2);
			for (int n = 0; n < list_2.Count; n++)
			{
				IDrawObject drawObject11 = list_2[n];
				if (drawObject11.ObjectType == CommonEnums.eShape.Curve)
				{
					ArcTool arcTool2 = ArcHelper.ConvertCurveToArc(drawObject11 as CurveTool);
					AssignExistingObjectId(drawObject11, arcTool2);
					list_2[n] = arcTool2;
				}
			}
			return list_2;
		}
		return null;
	}

	private static List<IDrawObject> smethod_40(OffsetShape offsetShape_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		bool flag = LoopHelper.HasLoops(list_0);
		List<List<IDrawObject>> list = new List<List<IDrawObject>>();
		if (flag)
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int i = 0; i < list_0.Count; i++)
			{
				if (list_0[i].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					IDrawObject drawObject = list_0[i].CloneDrawingObjectWithSameId();
					OperationInfo operationMode = new OperationInfo(drawObject.OperationMode.Mode);
					switch (drawObject.ObjectType)
					{
					case CommonEnums.eShape.Line:
						drawObject.ShapeParam.ChangeParameterOrder();
						break;
					case CommonEnums.eShape.Arc:
						drawObject = ArcHelper.ConvertArcToCurve(drawObject as ArcTool, bool_0: true);
						break;
					}
					drawObject.OperationMode = operationMode;
					list2.Add(drawObject);
					if (i != list_0.Count - 1)
					{
						continue;
					}
					int num = i;
					int num2 = num - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item in list2)
					{
						list_0[num2] = item;
						num2++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list3 = list2.Skip(1).Take(3).ToList();
						list3.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						list.Add(list3);
					}
					list2.Clear();
				}
				else
				{
					if (list2.Count <= 0)
					{
						continue;
					}
					int num3 = i - 1;
					int num4 = num3 - list2.Count + 1;
					list2.Reverse();
					foreach (IDrawObject item2 in list2)
					{
						list_0[num4] = item2;
						num4++;
					}
					if (list2.Count == 3)
					{
						list2.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						i -= list2.Count + 1;
						list.Add(list2.ToList());
					}
					else
					{
						List<IDrawObject> list4 = list2.Skip(1).Take(3).ToList();
						list4.ForEach((IDrawObject idrawObject_0) =>
						{
							list_0.Remove(idrawObject_0);
						});
						i -= list4.Count + 1;
						list.Add(list4);
					}
					list2.Clear();
				}
			}
		}
		List<List<IDrawObject>> list5 = new List<List<IDrawObject>>();
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			List<IDrawObject> list6 = list[num5];
			list6.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
			});
			CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list6);
			List<IDrawObject> list7 = smethod_39(offsetShape_0, closeShapeTool_1);
			if (list7 == null)
			{
				continue;
			}
			List<IDrawObject> list8 = list7;
			for (int num6 = 0; num6 < list8.Count; num6++)
			{
				IDrawObject drawObject2 = list8[num6];
				if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
				{
					ArcTool arcTool_ = (ArcTool)drawObject2;
					drawObject2 = ArcHelper.ConvertArcToCurve(arcTool_, bool_0: true);
				}
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
				list8[num6] = drawObject2;
			}
			list5.Add(list8);
		}
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int num7 = 0; num7 < list_0.Count; num7++)
		{
			IDrawObject drawObject3 = list_0[num7];
			switch (drawObject3.ObjectType)
			{
			case CommonEnums.eShape.Spline:
			{
				UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints2[0] == polylinePoints2[polylinePoints2.Length - 1])
				{
					List<UnitPoint> list10 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
					list10.Add(polylinePoints2[0]);
					polylinePoints2 = list10.ToArray();
				}
				else
				{
					polylinePoints2 = polylinePoints2.Distinct().ToArray();
				}
				List<UnitPoint> list11 = DouglasPeucker.DouglasPeuckerReduction(polylinePoints2.ToList(), 0.001);
				polylinePoints2 = list11.ToArray();
				list_1.AddRange(SplineTool.GetLines(polylinePoints2));
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject3;
				if (arcTool.ArcParam.SweepAngle < 0.001)
				{
					break;
				}
				CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool);
				AssignExistingObjectId(drawObject3, curveTool);
				drawObject3 = curveTool;
				goto default;
			}
			default:
				list_1.Add(drawObject3);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject3.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list9 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list9.Add(polylinePoints[0]);
					polylinePoints = list9.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		ArrangeShapesInStartEndFormat(ref list_1);
		IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_1);
		IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
		CommonEnums.eArc3PDirection eArc3PDirection = GetDirection(ienumerable_);
		list_1 = ArrangeShapesInContinuousOrder(list_1, eArc3PDirection, bool_0: true);
		if (offsetShape_0.OffsetInside)
		{
			if (eArc3PDirection == CommonEnums.eArc3PDirection.kCW)
			{
				eArc3PDirection = CommonEnums.eArc3PDirection.kCCW;
				ReverseShapes(ref list_1);
			}
		}
		else if (eArc3PDirection == CommonEnums.eArc3PDirection.kCCW)
		{
			eArc3PDirection = CommonEnums.eArc3PDirection.kCW;
			ReverseShapes(ref list_1);
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
		List<int> indicesRectangleLineCurveIntersectionOnly = GetIndicesRectangleLineCurveIntersectionOnly(boundingRectangle, list_1, bool_0: true);
		if (indicesRectangleLineCurveIntersectionOnly.Count > 0 && indicesRectangleLineCurveIntersectionOnly.First() != 0)
		{
			int num8 = indicesRectangleLineCurveIntersectionOnly.First();
			List<IDrawObject> list12 = new List<IDrawObject>();
			for (int num9 = 0; num9 < num8; num9++)
			{
				IDrawObject drawObject4 = list_1[0].Clone();
				AssignExistingObjectId(list_1[0], drawObject4);
				list12.Add(drawObject4);
				list_1.RemoveAt(0);
			}
			list_1.AddRange(list12);
		}
		List<IDrawObject> list13 = new List<IDrawObject>();
		list13.AddRange(list_1.CloneWithSameId());
		closeShapeTool_0 = CloseShapeTool.CreateCloseShapeFromShapes(list_1.ToList());
		for (int num10 = 0; num10 < list_1.Count; num10++)
		{
			IBevel bevel = list_1[num10].ShapeParam.Bevel;
			switch (list_1[num10].ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter_ = (CurveParameter)list_1[num10].ShapeParam;
				curveParameter_ = OffsetHelper.OffsetCurve(curveParameter_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0, eArc3PDirection);
				if (curveParameter_.Radius > 0.0)
				{
					list_1[num10].ShapeParam = curveParameter_;
					list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
					break;
				}
				CurveParameter curveParameter = list13[num10].ShapeParam as CurveParameter;
				LineTool line = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint));
				AssignExistingObjectId(list_1[num10], line);
				list_1[num10] = line;
				IDrawObject drawObject5 = line.Clone();
				AssignExistingObjectId(line, drawObject5);
				drawObject5.ShapeParam.IsGenerated = true;
				list13[num10] = drawObject5;
				list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				num10--;
				break;
			}
			case CommonEnums.eShape.Line:
				list_1[num10].ShapeParam = OffsetHelper.OffsetLine((LineParameter)list_1[num10].ShapeParam, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, closeShapeTool_0);
				list_1[num10].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
				break;
			}
		}
		if (list_1.Count < 2)
		{
			return null;
		}
		if (list_1.Count == 2)
		{
			IDrawObject drawObject6 = list_1[0];
			IDrawObject drawObject7 = list_1[1];
			if (drawObject6.ObjectType == CommonEnums.eShape.Line && drawObject7.ObjectType == CommonEnums.eShape.Line)
			{
				return null;
			}
		}
		IDrawObject drawObject8 = null;
		List<IDrawObject> list_2 = new List<IDrawObject>();
		List<IDrawObject> list14 = null;
		int num11 = 0;
		while (true)
		{
			if (num11 < list_1.Count)
			{
				int num12 = (num11 + 1) % list_1.Count;
				IDrawObject drawObject9 = list_1[num11];
				IDrawObject drawObject10 = list_1[num12];
				if (drawObject9.ObjectType == CommonEnums.eShape.Line && drawObject10.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, lineTool);
					AssignExistingBevelObjects(drawObject9, lineTool);
					LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject10.ShapeParam);
					AssignExistingObjectId(drawObject10, lineTool2);
					AssignExistingBevelObjects(drawObject10, lineTool2);
					LineParameter lineParameter = (LineParameter)list13[num11].ShapeParam;
					list14 = MeetLines(lineTool, lineTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
				}
				else if (drawObject9.ObjectType == CommonEnums.eShape.Line && drawObject10.ObjectType == CommonEnums.eShape.Curve)
				{
					LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, lineTool3);
					AssignExistingBevelObjects(drawObject9, lineTool3);
					CurveTool curveTool2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject10.ShapeParam);
					AssignExistingObjectId(drawObject10, curveTool2);
					AssignExistingBevelObjects(drawObject10, curveTool2);
					LineParameter lineParameter2 = (LineParameter)list13[num11].ShapeParam;
					list14 = MeetLineCurve(lineTool3, curveTool2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, lineParameter2.EndPoint, eArc3PDirection);
				}
				else if (drawObject9.ObjectType == CommonEnums.eShape.Curve && drawObject10.ObjectType == CommonEnums.eShape.Line)
				{
					CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, curveTool3);
					AssignExistingBevelObjects(drawObject9, curveTool3);
					LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, drawObject10.ShapeParam);
					AssignExistingObjectId(drawObject10, lineTool4);
					AssignExistingBevelObjects(drawObject10, lineTool4);
					CurveParameter curveParameter2 = (CurveParameter)list13[num11].ShapeParam;
					list14 = ((drawObject8 == null) ? MeetCurveLine(curveTool3, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection) : MeetCurveLine(drawObject8 as CurveTool, lineTool4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter2.EndPoint, eArc3PDirection));
				}
				else if (drawObject9.ObjectType == CommonEnums.eShape.Curve && drawObject10.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveTool curveTool4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject9.ShapeParam);
					AssignExistingObjectId(drawObject9, curveTool4);
					AssignExistingBevelObjects(drawObject9, curveTool4);
					CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, drawObject10.ShapeParam);
					AssignExistingObjectId(drawObject10, curveTool5);
					AssignExistingBevelObjects(drawObject10, curveTool5);
					CurveParameter curveParameter3 = (CurveParameter)list13[num11].ShapeParam;
					list14 = MeetCurveCurve(curveTool4, curveTool5, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, curveParameter3.EndPoint, eArc3PDirection);
				}
				else if (drawObject9.ObjectType == CommonEnums.eShape.Circle && drawObject10.ObjectType == CommonEnums.eShape.Circle)
				{
					if (list14 == null)
					{
						list14 = new List<IDrawObject>();
					}
					list14.Add(drawObject9);
					list14.Add(drawObject10);
				}
				if (list14 == null || list14.Count <= 0)
				{
					break;
				}
				if (num11 > 0)
				{
					UnitPoint[] array = list14[0].ShapeParam.Points;
					if (drawObject9.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject9.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array = new UnitPoint[3]
						{
							drawObject8.ShapeParam.Points[2],
							array[1],
							array[0]
						};
					}
					else
					{
						ref UnitPoint reference = ref array[0];
						reference = drawObject8.ShapeParam.Points[0];
					}
					list14[0].ShapeParam.Points = array;
				}
				if (list14.Count == 2)
				{
					list_2.Add(list14[0]);
				}
				else if (list14.Count > 2)
				{
					for (int num13 = 0; num13 < list14.Count - 1; num13++)
					{
						list_2.Add(list14[num13]);
					}
				}
				drawObject8 = list14.Last();
				if (num12 == 0)
				{
					IDrawObject drawObject11 = list_2.First();
					UnitPoint[] array2 = drawObject11.ShapeParam.Points;
					if (drawObject11.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject11.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
					{
						array2 = new UnitPoint[3]
						{
							drawObject8.ShapeParam.Points[2],
							array2[1],
							array2[0]
						};
					}
					else
					{
						ref UnitPoint reference2 = ref array2[0];
						reference2 = drawObject8.ShapeParam.Points[0];
					}
					drawObject11.ShapeParam.Points = array2;
				}
				num11++;
				continue;
			}
			ResolveLoops(ref list_2);
			ReverseShapes(ref list_2);
			for (int num14 = 0; num14 < list_2.Count; num14++)
			{
				IDrawObject drawObject12 = list_2[num14];
				if (drawObject12.ObjectType == CommonEnums.eShape.Curve)
				{
					ArcTool arcTool2 = ArcHelper.ConvertCurveToArc(drawObject12 as CurveTool);
					AssignExistingObjectId(drawObject12, arcTool2);
					list_2[num14] = arcTool2;
				}
			}
			list5.ForEach((List<IDrawObject> collection) =>
			{
				list_2.AddRange(collection);
			});
			return list_2;
		}
		return null;
	}

	private static void smethod_41(List<PointOfShape> list_0, IDrawObject idrawObject_0)
	{
		PointOfShape pointOfShape = new PointOfShape();
		pointOfShape.DrawObject = idrawObject_0;
		pointOfShape.PointOfObject = GetStartPoint(idrawObject_0);
		pointOfShape.WhichPoint = CommonEnums.eShapePoints.Start;
		PointOfShape item = pointOfShape;
		list_0.Add(item);
		PointOfShape pointOfShape2 = new PointOfShape();
		pointOfShape2.DrawObject = idrawObject_0;
		pointOfShape2.PointOfObject = GetEndPoint(idrawObject_0);
		pointOfShape2.WhichPoint = CommonEnums.eShapePoints.End;
		PointOfShape item2 = pointOfShape2;
		list_0.Add(item2);
	}

	public static UnitPoint GetStartPoint(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return UnitPoint.Empty;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			return (idrawObject_0.ShapeParam as CurveParameter).StartPoint;
		case CommonEnums.eShape.Arc3:
			return (idrawObject_0.ShapeParam as Arc3Parameter).P1;
		case CommonEnums.eShape.Line:
			return (idrawObject_0.ShapeParam as LineParameter).StartPoint;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
			return (idrawObject_0.ShapeParam as ArcParameter).StartPoint;
		default:
			if (idrawObject_0.ShapeParam.Points.IsNullOrEmpty())
			{
				return UnitPoint.Empty;
			}
			return idrawObject_0.ShapeParam.Points.First();
		case CommonEnums.eShape.Ellipse:
			return (idrawObject_0.ShapeParam as EllipseParameter).GetRotatedStartPoint();
		}
	}

	public static UnitPoint GetEndPoint(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return UnitPoint.Empty;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			return (idrawObject_0.ShapeParam as CurveParameter).EndPoint;
		case CommonEnums.eShape.Arc3:
			return (idrawObject_0.ShapeParam as Arc3Parameter).P3;
		case CommonEnums.eShape.Line:
			return (idrawObject_0.ShapeParam as LineParameter).EndPoint;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
			return (idrawObject_0.ShapeParam as ArcParameter).EndPoint;
		default:
			if (idrawObject_0.ShapeParam.Points.IsNullOrEmpty())
			{
				return UnitPoint.Empty;
			}
			return idrawObject_0.ShapeParam.Points.Last();
		case CommonEnums.eShape.Ellipse:
			return (idrawObject_0.ShapeParam as EllipseParameter).GetRotatedEndPoint();
		}
	}

	public static StartPointEndPointPair GetStartPointEndPointPair(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return null;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Arc3:
		{
			Arc3Parameter arc3Parameter = idrawObject_0.ShapeParam as Arc3Parameter;
			StartPointEndPointPair startPointEndPointPair5 = new StartPointEndPointPair();
			startPointEndPointPair5.StartPoint = arc3Parameter.P1;
			startPointEndPointPair5.EndPoint = arc3Parameter.P3;
			return startPointEndPointPair5;
		}
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
			StartPointEndPointPair startPointEndPointPair4 = new StartPointEndPointPair();
			startPointEndPointPair4.StartPoint = lineParameter.StartPoint;
			startPointEndPointPair4.EndPoint = lineParameter.EndPoint;
			return startPointEndPointPair4;
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		{
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			StartPointEndPointPair startPointEndPointPair7 = new StartPointEndPointPair();
			startPointEndPointPair7.StartPoint = arcParameter.StartPoint;
			startPointEndPointPair7.EndPoint = arcParameter.EndPoint;
			return startPointEndPointPair7;
		}
		case CommonEnums.eShape.Ellipse:
		{
			EllipseParameter ellipseParameter = idrawObject_0.ShapeParam as EllipseParameter;
			StartPointEndPointPair startPointEndPointPair6 = new StartPointEndPointPair();
			startPointEndPointPair6.StartPoint = ellipseParameter.GetRotatedStartPoint();
			startPointEndPointPair6.EndPoint = ellipseParameter.GetRotatedEndPoint();
			return startPointEndPointPair6;
		}
		default:
		{
			UnitPoint[] points = idrawObject_0.ShapeParam.Points;
			if (points.IsNullOrEmpty())
			{
				return null;
			}
			StartPointEndPointPair startPointEndPointPair3 = new StartPointEndPointPair();
			startPointEndPointPair3.StartPoint = points.First();
			startPointEndPointPair3.EndPoint = points.Last();
			return startPointEndPointPair3;
		}
		case CommonEnums.eShape.Spline:
		{
			SplineParameter splineParameter = idrawObject_0.ShapeParam as SplineParameter;
			StartPointEndPointPair startPointEndPointPair2 = new StartPointEndPointPair();
			startPointEndPointPair2.StartPoint = splineParameter.SplinePoints.First();
			startPointEndPointPair2.EndPoint = splineParameter.SplinePoints.Last();
			return startPointEndPointPair2;
		}
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
			StartPointEndPointPair startPointEndPointPair = new StartPointEndPointPair();
			startPointEndPointPair.StartPoint = curveParameter.StartPoint;
			startPointEndPointPair.EndPoint = curveParameter.EndPoint;
			return startPointEndPointPair;
		}
		}
	}

	public static List<StartPointEndPointPair> GetStartPointEdnPointPairCollection(List<IDrawObject> list_0)
	{
		int count = list_0.Count;
		StartPointEndPointPair[] startPointEndPointPair_0 = new StartPointEndPointPair[count];
		Parallel.For(0, count, (int int_0, ParallelLoopState parallelLoopState_0) =>
		{
			startPointEndPointPair_0[int_0] = GetStartPointEndPointPair(list_0[int_0]);
		});
		return startPointEndPointPair_0.ToList();
	}

	public static List<List<IDrawObject>> ArrangeShapesInContinuousOrder(List<IDrawObject> list_0, double double_1, bool bool_0)
	{
		List<List<IDrawObject>> list = new List<List<IDrawObject>>();
		List<IDrawObject> list2 = list_0.ToList();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject.IsCloseShape)
			{
				List<IDrawObject> list3 = new List<IDrawObject>();
				list3.Add(drawObject);
				CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list3, bool_0);
				if (closeShapeTool != null)
				{
					list2.Remove(drawObject);
					list.Add(closeShapeTool.CloseShapeParam.DrawingObjects.ToList());
				}
			}
		}
		List<IDrawObject> list4 = new List<IDrawObject>();
		for (int j = 0; j < list2.Count; j++)
		{
			IDrawObject drawObject2 = list2[j];
			switch (drawObject2.ObjectType)
			{
			case CommonEnums.eShape.Arc2:
			case CommonEnums.eShape.Arc3:
				drawObject2 = ArcHelper.ConvertArc3ToCurve(drawObject2 as Arc3Tool, bool_0);
				goto default;
			case CommonEnums.eShape.Arc:
				drawObject2 = ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool, bool_0);
				goto default;
			default:
				list4.Add(drawObject2);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list5 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list5.Add(polylinePoints[0]);
					polylinePoints = list5.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list4.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list4.IsNullOrEmpty())
		{
			return list;
		}
		List<IDrawObject> list6 = list4.ToList();
		double num = list_0.Min((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0));
		if (num < double_1)
		{
			double_1 = num / 2.0;
		}
		List<IDrawObject> list7 = new List<IDrawObject>();
		for (int num2 = 0; num2 < list6.Count; num2++)
		{
			IDrawObject drawObject3 = list6[num2];
			UnitPoint[] polylinePoints2 = drawObject3.GetPolylinePoints(isAllPoints: false);
			UnitPoint unitPoint = polylinePoints2[0];
			UnitPoint unitPoint2 = polylinePoints2[polylinePoints2.Length - 1];
			list4.Remove(drawObject3);
			list7.Add(drawObject3);
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				IDrawObject drawObject4 = list4[num3];
				UnitPoint[] polylinePoints3 = drawObject4.GetPolylinePoints(isAllPoints: false);
				UnitPoint unitPoint3 = polylinePoints3[0];
				UnitPoint unitPoint4 = polylinePoints3[polylinePoints3.Length - 1];
				if (unitPoint2.IsConnected(unitPoint3, double_1))
				{
					list7.Add(drawObject4);
					list6.Remove(drawObject4);
					unitPoint2 = unitPoint4;
					list4.Remove(drawObject4);
					num3 = -1;
				}
				else if (unitPoint2.IsConnected(unitPoint4, double_1))
				{
					drawObject4.ShapeParam.ChangeParameterOrder();
					list7.Add(drawObject4);
					list6.Remove(drawObject4);
					unitPoint2 = unitPoint3;
					list4.Remove(drawObject4);
					num3 = -1;
				}
				else if (unitPoint.IsConnected(unitPoint4, double_1))
				{
					list7.Insert(0, drawObject4);
					list6.Remove(drawObject4);
					unitPoint = unitPoint3;
					list4.Remove(drawObject4);
					num3 = -1;
				}
				else if (unitPoint.IsConnected(unitPoint3, double_1))
				{
					drawObject4.ShapeParam.ChangeParameterOrder();
					list7.Insert(0, drawObject4);
					list6.Remove(drawObject4);
					unitPoint = unitPoint4;
					list4.Remove(drawObject4);
					num3 = -1;
				}
			}
			for (int num4 = 0; num4 < list7.Count; num4++)
			{
				if (list7[num4].ObjectType == CommonEnums.eShape.Curve)
				{
					list7[num4] = ArcHelper.ConvertCurveToArc(list7[num4] as CurveTool, bool_0);
				}
			}
			CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list7);
			if (closeShapeTool2 != null)
			{
				list.Add(closeShapeTool2.CloseShapeParam.DrawingObjects.ToList());
				list7.Clear();
			}
		}
		return list;
	}

	public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> list_0)
	{
		smethod_42(ref list_0);
	}

	private static void smethod_42(ref List<IDrawObject> list_0)
	{
		if (list_0.Count == 2)
		{
			IDrawObject drawObject = list_0[0];
			IDrawObject drawObject2 = list_0[1];
			if (drawObject.ObjectType == CommonEnums.eShape.Circle || drawObject2.ObjectType == CommonEnums.eShape.Circle)
			{
				return;
			}
			UnitPoint startPoint = GetStartPoint(drawObject);
			UnitPoint endPoint = GetEndPoint(drawObject);
			UnitPoint startPoint2 = GetStartPoint(drawObject2);
			UnitPoint endPoint2 = GetEndPoint(drawObject2);
			if (startPoint.IsConnected(endPoint2) && endPoint.IsConnected(startPoint2))
			{
				return;
			}
			new List<VertexConnection>();
			double double_ = double.NaN;
			if (startPoint.IsConnected(endPoint2, CommonConstants.ArrangeTolerance, ref double_) && endPoint.IsConnected(startPoint2, CommonConstants.ArrangeTolerance, ref double_))
			{
				return;
			}
		}
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			IDrawObject drawObject = list_0[i];
			IDrawObject drawObject2 = list_0[i + 1];
			if (drawObject.ObjectType == CommonEnums.eShape.Circle || drawObject2.ObjectType == CommonEnums.eShape.Circle)
			{
				continue;
			}
			if (drawObject.ObjectType == CommonEnums.eShape.Line)
			{
				if (drawObject2.ObjectType == CommonEnums.eShape.Line)
				{
					smethod_1((LineTool)drawObject, (LineTool)drawObject2);
				}
				else
				{
					smethod_2((LineTool)drawObject, (CurveTool)drawObject2, bool_0: true);
				}
			}
			else if (drawObject2.ObjectType == CommonEnums.eShape.Line)
			{
				smethod_2((LineTool)drawObject2, (CurveTool)drawObject, bool_0: false);
			}
			else
			{
				smethod_3((CurveTool)drawObject, (CurveTool)drawObject2);
			}
		}
	}

	public static void ArrangeConnectedShapesInStartEndFormat(params IDrawObject[] idrawObject_0)
	{
		if (idrawObject_0 != null)
		{
			for (int i = 0; i < idrawObject_0.Count() - 1; i++)
			{
				IDrawObject idrawObject_1 = idrawObject_0[i];
				IDrawObject idrawObject_2 = idrawObject_0[i + 1];
				ArrangeConnectedShapesInStartEndFormat(idrawObject_1, idrawObject_2);
			}
		}
	}

	public static void ArrangeConnectedShapesInStartEndFormat(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 != null && idrawObject_1 != null && !IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true))
		{
			if (IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: true, bool_1: true))
			{
				idrawObject_0.ShapeParam.ChangeParameterOrder();
			}
			else if (IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: true, bool_1: false))
			{
				idrawObject_0.ShapeParam.ChangeParameterOrder();
				idrawObject_1.ShapeParam.ChangeParameterOrder();
			}
			else if (IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: false, bool_1: false))
			{
				idrawObject_1.ShapeParam.ChangeParameterOrder();
			}
		}
	}

	public static List<IDrawObject> ArrangeShapesInContinuousOrder(List<IDrawObject> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)drawObject;
				drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
				goto default;
			}
			default:
				list_1.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list_1 != null && list_1.Count != 0)
		{
			ArrangeShapesInStartEndFormat(ref list_1);
			CommonEnums.eArc3PDirection direction = GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (eArc3PDirection_0 != direction)
			{
				ReverseShapes(ref list_1);
			}
			return list_1;
		}
		return list_1;
	}

	[Obsolete("Common Cut Pattern functionality removed by user")]
	public static List<IDrawObject> ArrangeShapesInContinuousOrderForPatternSelection(List<IDrawObject> list_0)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)drawObject;
				drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
				goto default;
			}
			default:
				list_1.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list_1 != null && list_1.Count != 0)
		{
			ArrangeShapesInStartEndFormat(ref list_1);
			return list_1;
		}
		return list_1;
	}

	public static List<IDrawObject> ArrangeShapesInContinuousOrder(List<IDrawObject> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0, bool bool_0)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)drawObject;
				CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool_);
				if (bool_0)
				{
					AssignExistingObjectId(drawObject, curveTool);
				}
				drawObject = curveTool;
				goto default;
			}
			default:
				list_1.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list_1 != null && list_1.Count != 0)
		{
			ArrangeShapesInStartEndFormat(ref list_1);
			CommonEnums.eArc3PDirection direction = GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (eArc3PDirection_0 != direction)
			{
				ReverseShapes(ref list_1);
			}
			return list_1;
		}
		return list_1;
	}

	public static List<IDrawObject> ArrangeShapesInContinuousOrderExtended(List<IDrawObject> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0, double double_1 = 0.0001)
	{
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Dimension).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Insert).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.MText).ToList();
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int num = 0; num < list_0.Count; num++)
		{
			IDrawObject drawObject = list_0[num];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool_ = (ArcTool)drawObject;
				drawObject = ArcHelper.ConvertArcToCurve(arcTool_);
				goto default;
			}
			default:
				list_1.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list_1 != null && list_1.Count != 0)
		{
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			List<PointOfShape> list_2 = new List<PointOfShape>();
			list_1.ForEach((IDrawObject drawObject3) =>
			{
				if (drawObject3.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(drawObject3.ShapeParam.Points[0], drawObject3.ShapeParam.Points[1]) != 0.0)
				{
					smethod_41(list_2, drawObject3);
				}
			});
			IDrawObject drawObject2 = null;
			UnitPoint unitPoint_0 = UnitPoint.Empty;
			CommonEnums.eShapePoints eShapePoints_0 = CommonEnums.eShapePoints.Start;
			CloseShapeTool closeShapeTool = null;
			bool flag = true;
			while (list_2.Count > 0)
			{
				if (drawObject2 == null)
				{
					int num2 = -1;
					while (num2 < list_2.Count - 1)
					{
						num2++;
						if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
						{
							break;
						}
					}
					drawObject2 = list_2[num2].DrawObject;
					unitPoint_0 = list_2[num2].PointOfObject;
					eShapePoints_0 = list_2[num2].WhichPoint;
					list_2.RemoveAt(num2);
					closeShapeTool = smethod_48(drawObject2);
					list2.Add(closeShapeTool);
				}
				int num3 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.eShapePoints.End);
				int num4 = num3;
				if (num4 == -1)
				{
					num4 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1));
				}
				if (num4 == -1)
				{
					List<VertexConnection2> points = new List<VertexConnection2>();
					for (int num5 = 0; num5 < list_2.Count; num5++)
					{
						PointOfShape pointOfShape = list_2[num5];
						double double_2 = double.NaN;
						if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_1, ref double_2))
						{
							points.Add(new VertexConnection2
							{
								Index = num5,
								Distance = double_2
							});
						}
					}
					VertexConnection2 vertexConnection = points.FirstOrDefault((VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
					if (vertexConnection != null)
					{
						num4 = vertexConnection.Index;
					}
				}
				if (num4 != -1)
				{
					_ = list_2[num4];
					IDrawObject idrawObject_0 = list_2[num4].DrawObject;
					if (eShapePoints_0 == list_2[num4].WhichPoint)
					{
						idrawObject_0.ShapeParam.ChangeParameterOrder();
					}
					list_2.RemoveAt(num4);
					if (list_2.Count == 0)
					{
						break;
					}
					int num6 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == idrawObject_0);
					if (num6 < 0)
					{
						drawObject2 = null;
						continue;
					}
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
					if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
					{
						List<PointOfShape> list_3 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList();
						PointOfShape pointOfShape_0 = list_2[num6];
						UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
						list_3.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
						list_2.RemoveAt(num6);
						List<PointOfShape> list_4 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double_1)).ToList();
						List<PointOfShape> list3 = new List<PointOfShape>();
						int int_0;
						for (int_0 = 0; int_0 < list_4.Count; int_0++)
						{
							list3.AddRange(list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == list_4[int_0].DrawObject).ToList());
						}
						list3.ForEach((PointOfShape item) =>
						{
							list_3.Remove(item);
						});
						for (int num7 = 0; num7 < list3.Count; num7++)
						{
							PointOfShape pointOfShape_1 = list3[num7];
							List<PointOfShape> list4 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1)).ToList();
							if (list4.Count == 0)
							{
								continue;
							}
							list4.ForEach((PointOfShape item) =>
							{
								list_3.Remove(item);
							});
							List<PointOfShape> list_5 = new List<PointOfShape>();
							list4.ForEach((PointOfShape pointOfShape4) =>
							{
								list_5.AddRange(list_3.Where((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
							});
							list_5.ForEach((PointOfShape item) =>
							{
								list_3.Remove(item);
							});
							list4.AddRange(list_5);
							list3.AddRange(list4);
							if (list_3.Count == 0)
							{
								break;
							}
						}
						PointOfShape pointOfShape_2 = null;
						List<UnitPoint> list5 = new List<UnitPoint>();
						list5.Add(unitPoint_1);
						List<UnitPoint> list6 = list5;
						list6.AddRange(list3.Select((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject));
						for (int num8 = 0; num8 < list3.Count; num8++)
						{
							PointOfShape pointOfShape_3 = list3[num8];
							if (Enumerable.Count(list6, (UnitPoint unitPoint) => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
							{
								pointOfShape_2 = pointOfShape_3;
								list3.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
								break;
							}
						}
						UnitPoint unitPoint_2 = unitPoint_1;
						for (int num9 = 0; num9 < list3.Count; num9++)
						{
							PointOfShape pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1) && pointOfShape4.WhichPoint == eShapePoints_0);
							if (pointOfShape_4 == null)
							{
								pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1));
								if (pointOfShape_4 == null)
								{
									continue;
								}
							}
							list3.Remove(pointOfShape_4);
							PointOfShape pointOfShape2 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
							if (pointOfShape2 != null)
							{
								unitPoint_2 = pointOfShape2.PointOfObject;
								list3.Remove(pointOfShape2);
								closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
							}
							else
							{
								unitPoint_2 = pointOfShape_4.PointOfObject;
							}
							list_2.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
							num9 = -1;
						}
						if (pointOfShape_2 == null)
						{
							drawObject2 = null;
							continue;
						}
						List<PointOfShape> list7 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_2.DrawObject).ToList();
						list7.Remove(pointOfShape_2);
						list7.ForEach((PointOfShape item) =>
						{
							list_2.Remove(item);
						});
						num6 = list_2.IndexOf(pointOfShape_2);
						closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
					}
					PointOfShape pointOfShape3 = list_2[num6];
					drawObject2 = pointOfShape3.DrawObject;
					unitPoint_0 = pointOfShape3.PointOfObject;
					list_2.Remove(pointOfShape3);
					continue;
				}
				flag = false;
				break;
			}
			if (flag && closeShapeTool.CloseShapeParam.DrawingObjects != null && closeShapeTool.CloseShapeParam.DrawingObjects.Count > 0)
			{
				list_1 = closeShapeTool.CloseShapeParam.DrawingObjects;
			}
			CommonEnums.eArc3PDirection direction = GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (eArc3PDirection_0 != direction)
			{
				ReverseShapes(ref list_1);
			}
			List<string> list_6 = new List<string>();
			smethod_43(ref list_1, list_6, double_1);
			return list_1;
		}
		return list_1;
	}

	public static List<IDrawObject> ArrangeShapesInContinuousOrderExtended(List<IDrawObject> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0, bool bool_0, double double_1 = 0.0001)
	{
		if (!bool_0)
		{
			return ArrangeShapesInContinuousOrderExtended(list_0, eArc3PDirection_0);
		}
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Dimension).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Insert).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.MText).ToList();
		List<IDrawObject> list_1 = new List<IDrawObject>();
		for (int num = 0; num < list_0.Count; num++)
		{
			IDrawObject drawObject = list_0[num];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Arc:
				drawObject = ArcHelper.ConvertArcToCurve((ArcTool)drawObject, bool_0: true);
				goto default;
			default:
				list_1.Add(drawObject);
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				list_1.AddRange(PolyLineTool.GetLines(polylinePoints));
				break;
			}
			}
		}
		if (list_1 != null && list_1.Count != 0)
		{
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			List<PointOfShape> list_2 = new List<PointOfShape>();
			list_1.ForEach((IDrawObject drawObject3) =>
			{
				if (drawObject3.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(GetStartPoint(drawObject3), GetEndPoint(drawObject3)) != 0.0)
				{
					smethod_41(list_2, drawObject3);
				}
			});
			IDrawObject drawObject2 = null;
			UnitPoint unitPoint_0 = UnitPoint.Empty;
			CommonEnums.eShapePoints eShapePoints_0 = CommonEnums.eShapePoints.Start;
			CloseShapeTool closeShapeTool = null;
			bool flag = true;
			while (list_2.Count > 0)
			{
				if (drawObject2 == null)
				{
					int num2 = -1;
					while (num2 < list_2.Count - 1)
					{
						num2++;
						if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
						{
							break;
						}
					}
					drawObject2 = list_2[num2].DrawObject;
					unitPoint_0 = list_2[num2].PointOfObject;
					eShapePoints_0 = list_2[num2].WhichPoint;
					list_2.RemoveAt(num2);
					closeShapeTool = smethod_48(drawObject2);
					list2.Add(closeShapeTool);
				}
				int num3 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.eShapePoints.End);
				int num4 = num3;
				if (num4 == -1)
				{
					num4 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1));
				}
				if (num4 == -1)
				{
					List<VertexConnection2> points = new List<VertexConnection2>();
					for (int num5 = 0; num5 < list_2.Count; num5++)
					{
						PointOfShape pointOfShape = list_2[num5];
						double double_2 = double.NaN;
						if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_1, ref double_2))
						{
							points.Add(new VertexConnection2
							{
								Index = num5,
								Distance = double_2
							});
						}
					}
					VertexConnection2 vertexConnection = points.FirstOrDefault((VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
					if (vertexConnection != null)
					{
						num4 = vertexConnection.Index;
					}
				}
				if (num4 != -1)
				{
					_ = list_2[num4];
					IDrawObject idrawObject_0 = list_2[num4].DrawObject;
					if (eShapePoints_0 == list_2[num4].WhichPoint)
					{
						idrawObject_0.ShapeParam.ChangeParameterOrder();
					}
					list_2.RemoveAt(num4);
					if (list_2.Count == 0)
					{
						break;
					}
					int num6 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == idrawObject_0);
					if (num6 < 0)
					{
						drawObject2 = null;
						continue;
					}
					closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
					if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
					{
						List<PointOfShape> list_3 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList();
						PointOfShape pointOfShape_0 = list_2[num6];
						UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
						list_3.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
						list_2.RemoveAt(num6);
						List<PointOfShape> list_4 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double_1)).ToList();
						List<PointOfShape> list3 = new List<PointOfShape>();
						int int_0;
						for (int_0 = 0; int_0 < list_4.Count; int_0++)
						{
							list3.AddRange(list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == list_4[int_0].DrawObject).ToList());
						}
						list3.ForEach((PointOfShape item) =>
						{
							list_3.Remove(item);
						});
						for (int num7 = 0; num7 < list3.Count; num7++)
						{
							PointOfShape pointOfShape_1 = list3[num7];
							List<PointOfShape> list4 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1)).ToList();
							if (list4.Count == 0)
							{
								continue;
							}
							list4.ForEach((PointOfShape item) =>
							{
								list_3.Remove(item);
							});
							List<PointOfShape> list_5 = new List<PointOfShape>();
							list4.ForEach((PointOfShape pointOfShape4) =>
							{
								list_5.AddRange(list_3.Where((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
							});
							list_5.ForEach((PointOfShape item) =>
							{
								list_3.Remove(item);
							});
							list4.AddRange(list_5);
							list3.AddRange(list4);
							if (list_3.Count == 0)
							{
								break;
							}
						}
						PointOfShape pointOfShape_2 = null;
						List<UnitPoint> list5 = new List<UnitPoint>();
						list5.Add(unitPoint_1);
						List<UnitPoint> list6 = list5;
						list6.AddRange(list3.Select((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject));
						for (int num8 = 0; num8 < list3.Count; num8++)
						{
							PointOfShape pointOfShape_3 = list3[num8];
							if (Enumerable.Count(list6, (UnitPoint unitPoint) => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
							{
								pointOfShape_2 = pointOfShape_3;
								list3.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
								break;
							}
						}
						UnitPoint unitPoint_2 = unitPoint_1;
						for (int num9 = 0; num9 < list3.Count; num9++)
						{
							PointOfShape pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1) && pointOfShape4.WhichPoint == eShapePoints_0);
							if (pointOfShape_4 == null)
							{
								pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1));
								if (pointOfShape_4 == null)
								{
									continue;
								}
							}
							list3.Remove(pointOfShape_4);
							PointOfShape pointOfShape2 = list3.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
							if (pointOfShape2 != null)
							{
								unitPoint_2 = pointOfShape2.PointOfObject;
								list3.Remove(pointOfShape2);
								closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
							}
							else
							{
								unitPoint_2 = pointOfShape_4.PointOfObject;
							}
							list_2.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
							num9 = -1;
						}
						if (pointOfShape_2 == null)
						{
							drawObject2 = null;
							continue;
						}
						List<PointOfShape> list7 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_2.DrawObject).ToList();
						list7.Remove(pointOfShape_2);
						list7.ForEach((PointOfShape item) =>
						{
							list_2.Remove(item);
						});
						num6 = list_2.IndexOf(pointOfShape_2);
						closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
					}
					PointOfShape pointOfShape3 = list_2[num6];
					drawObject2 = pointOfShape3.DrawObject;
					unitPoint_0 = pointOfShape3.PointOfObject;
					list_2.Remove(pointOfShape3);
					continue;
				}
				flag = false;
				break;
			}
			if (flag && closeShapeTool.CloseShapeParam.DrawingObjects != null && closeShapeTool.CloseShapeParam.DrawingObjects.Count > 0)
			{
				list_1 = closeShapeTool.CloseShapeParam.DrawingObjects;
			}
			CommonEnums.eArc3PDirection direction = GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
			if (eArc3PDirection_0 != direction)
			{
				ReverseShapes(ref list_1);
			}
			List<string> list_6 = new List<string>();
			smethod_43(ref list_1, list_6, double_1);
			return list_1;
		}
		return list_1;
	}

	private static void smethod_43(ref List<IDrawObject> list_0, List<string> list_1, double double_1)
	{
		if (!LoopHelper.HasLoops(list_0))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject idrawObject_0 = list_0[i];
			if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop || (list_1 != null && list_1.Any((string string_0) => string_0 == idrawObject_0.LoopId)))
			{
				continue;
			}
			List<IDrawObject> loop = LoopHelper.GetLoop(list_0, idrawObject_0.LoopId);
			if (loop == null)
			{
				continue;
			}
			int previousIndex = GetPreviousIndex(i, list_0.Count);
			IDrawObject idrawObject_1 = list_0[previousIndex];
			List<IDrawObject> list = smethod_44(loop, idrawObject_1, double_1);
			if (list != null)
			{
				list_0 = smethod_45(list_0, list, i);
				if (list_1 == null)
				{
					list_1 = new List<string>();
				}
				list_1.Add(idrawObject_0.LoopId);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			flag = false;
			smethod_43(ref list_0, list_1, double_1);
		}
	}

	private static List<IDrawObject> smethod_44(List<IDrawObject> list_0, IDrawObject idrawObject_0, double double_1)
	{
		list_0 = list_0.OrderBy((IDrawObject drawObject) => drawObject.ObjectIndex).ToList();
		IDrawObject idrawObject_1 = idrawObject_0;
		foreach (IDrawObject item in list_0)
		{
			if (IsObjectsConnected(idrawObject_1, item, bool_0: false, bool_1: true, double_1))
			{
				idrawObject_1 = item;
			}
			else if (IsObjectsConnected(idrawObject_1, item, bool_0: false, bool_1: false, double_1))
			{
				item.ShapeParam.ChangeParameterOrder();
				idrawObject_1 = item;
			}
		}
		return list_0;
	}

	private static List<IDrawObject> smethod_45(List<IDrawObject> list_0, List<IDrawObject> list_1, int int_0)
	{
		list_1.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.Remove(list_0.FirstOrDefault((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id));
		});
		list_0.InsertRange(int_0, list_1);
		return list_0;
	}

	public static List<IDrawObject> ArrangeShapesInOrderAsPerReference(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
	{
		if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
		{
			CommonEnums.eArc3PDirection eArc3PDirection_ = ((!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
			List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
			list_1 = ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_, bool_0: true);
			List<IDrawObject> list = ConvertShapesToLinesAndCurves(list_0, bool_0: true);
			List<IDrawObject> list2 = new List<IDrawObject>();
			using (List<IDrawObject>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<IDrawObject, bool> func = null;
					IDrawObject idrawObject_0 = enumerator.Current;
					List<IDrawObject> source = list_1;
					func = (IDrawObject drawObject4) => drawObject4.Id == idrawObject_0.Id;
					IDrawObject drawObject = source.FirstOrDefault(func);
					if (drawObject == null)
					{
						list2.Add(idrawObject_0);
					}
					else
					{
						OrderShape(drawObject, idrawObject_0);
					}
				}
			}
			if (list.Count == 0)
			{
				return new List<IDrawObject>();
			}
			if (list.Count == 1)
			{
				return list;
			}
			if (!list2.IsNullOrEmpty())
			{
				foreach (IDrawObject item in list2)
				{
					if (item.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
					{
						continue;
					}
					UnitPoint startPoint = GetStartPoint(item);
					UnitPoint endPoint = GetEndPoint(item);
					foreach (IDrawObject item2 in list)
					{
						if (item2 != item && IsObjectsConnected(item2, item, CommonConstants.MeetTolerance))
						{
							UnitPoint startPoint2 = GetStartPoint(item2);
							UnitPoint endPoint2 = GetEndPoint(item2);
							if (endPoint2.EqualsInPrecision(endPoint, CommonConstants.MeetTolerance) || startPoint2.EqualsInPrecision(startPoint, CommonConstants.MeetTolerance))
							{
								item.ShapeParam.ChangeParameterOrder();
								break;
							}
						}
					}
				}
			}
			List<List<IDrawObject>> list3 = new List<List<IDrawObject>>();
			List<IDrawObject> list4 = new List<IDrawObject>();
			for (int num = 0; num < list.Count - 1; num++)
			{
				IDrawObject idrawObject_1 = list[num];
				if (!list4.Exists((IDrawObject drawObject4) => drawObject4 == idrawObject_1))
				{
					list4.Add(idrawObject_1);
				}
				int nextIndex = GetNextIndex(num, list.Count);
				IDrawObject idrawObject_2 = list[nextIndex];
				if (!IsObjectsConnected(idrawObject_1, idrawObject_2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance))
				{
					list3.Add(list4.ToList());
					list4.Clear();
					if (!list4.Exists((IDrawObject drawObject4) => drawObject4 == idrawObject_2))
					{
						list4.Add(idrawObject_2);
					}
				}
				else if (!list4.Exists((IDrawObject drawObject4) => drawObject4 == idrawObject_2))
				{
					list4.Add(idrawObject_2);
				}
				if (nextIndex == list.Count - 1)
				{
					list3.Add(list4.ToList());
				}
			}
			int num2 = list3.Count - 1;
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				int nextIndex2 = GetNextIndex(num2, list3.Count);
				if (num2 != nextIndex2)
				{
					List<IDrawObject> list5 = list3[num2];
					List<IDrawObject> list6 = list3[nextIndex2];
					IDrawObject drawObject2 = list5.LastOrDefault();
					IDrawObject drawObject3 = list6.FirstOrDefault();
					if (drawObject2 != null && drawObject3 != null && IsObjectsConnected(drawObject2, drawObject3, CommonConstants.MeetTolerance))
					{
						list5.AddRange(list6);
						list3.Remove(list6);
						num3 = -1;
						num2 = list3.Count - 1;
					}
					else
					{
						num2 = nextIndex2;
					}
				}
			}
			List<IDrawObject> list_2 = new List<IDrawObject>();
			list3.ForEach((List<IDrawObject> collection) =>
			{
				list_2.AddRange(collection);
			});
			return list_2;
		}
		return list_0;
	}

	public static void OrderShape(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
		{
			double num = smethod_46((idrawObject_0.ShapeParam as LineParameter).Angle) % 360.0;
			double obj = smethod_46((idrawObject_1.ShapeParam as LineParameter).Angle) % 360.0;
			if (!num.Equals(obj) && smethod_47(idrawObject_0, idrawObject_1))
			{
				idrawObject_1.ShapeParam.ChangeParameterOrder();
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = idrawObject_1.ShapeParam as CurveParameter;
			LineTool line = LineTool.GetLine(new LineParameter(curveParameter.StartPoint, curveParameter.EndPoint));
			double obj2 = smethod_46(line.LineParam.Angle) % 360.0;
			if (!(smethod_46((idrawObject_0.ShapeParam as LineParameter).Angle) % 360.0).Equals(obj2) && smethod_47(idrawObject_0, line))
			{
				idrawObject_1.ShapeParam.ChangeParameterOrder();
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter2 = idrawObject_0.ShapeParam as CurveParameter;
			CurveParameter curveParameter3 = idrawObject_1.ShapeParam as CurveParameter;
			if (curveParameter2.Direction != curveParameter3.Direction)
			{
				double num2 = smethod_46(curveParameter2.StartAngle) % 360.0;
				double obj3 = smethod_46(curveParameter3.StartAngle) % 360.0;
				if (!num2.Equals(obj3))
				{
					idrawObject_1.ShapeParam.ChangeParameterOrder();
				}
				else
				{
					curveParameter3.Direction = curveParameter2.Direction;
				}
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
		{
			CurveParameter curveParameter4 = idrawObject_0.ShapeParam as CurveParameter;
			LineTool line2 = LineTool.GetLine(new LineParameter(curveParameter4.StartPoint, curveParameter4.EndPoint));
			double num3 = smethod_46(line2.LineParam.Angle) % 360.0;
			double obj4 = smethod_46((idrawObject_1.ShapeParam as LineParameter).Angle) % 360.0;
			if (!num3.Equals(obj4) && smethod_47(line2, idrawObject_1))
			{
				idrawObject_1.ShapeParam.ChangeParameterOrder();
			}
		}
	}

	private static double smethod_46(double double_1)
	{
		return double_1.Round(1);
	}

	private static bool smethod_47(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		LineTool line = LineTool.GetLine(new LineParameter(idrawObject_0.ShapeParam.Points.First(), idrawObject_1.ShapeParam.Points.First()));
		LineTool line2 = LineTool.GetLine(new LineParameter(idrawObject_0.ShapeParam.Points.Last(), idrawObject_1.ShapeParam.Points.Last()));
		CollisionStatus collisionStatus = IntersectionHelper.LineLineIntersection(line.LineParam, line2.LineParam, 0.0001);
		if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
		{
			return true;
		}
		return false;
	}

	private static CloseShapeTool smethod_48(IDrawObject idrawObject_0)
	{
		CloseShapeParameter closeShapeParameter = new CloseShapeParameter();
		closeShapeParameter.DrawingObjects.Add(idrawObject_0);
		CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, closeShapeParameter);
		closeShapeTool.OperationMode = idrawObject_0.OperationMode;
		return closeShapeTool;
	}

	public static List<CloseShapeTool> GetAllCloseShapes(CAMShapeParameter camShapeParam, CommonEnums.eArc3PDirection direction)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(camShapeParam.ClosedShapeOuterLayer);
		list.AddRange(camShapeParam.ClosedShapeInnerObjects);
		list.AddRange(camShapeParam.MarkingShapes);
		list.AddRange(camShapeParam.OpenShapes);
		list.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1)
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects = ArrangeShapesInContinuousOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects, direction);
				for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
				{
					IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
					if (drawObject.ObjectType == CommonEnums.eShape.Curve)
					{
						closeShapeTool_0.CloseShapeParam.DrawingObjects[i] = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
					}
				}
			}
		});
		return list;
	}

	public static List<List<IDrawObject>> ArrangeShapesAccordingToConnection(List<List<IDrawObject>> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<List<IDrawObject>> list = new List<List<IDrawObject>>();
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int i = 0; i < list_0.Count; i++)
			{
				List<IDrawObject> list3 = list_0[i];
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				list2.AddRange(list3.ToList());
				for (int j = i + 1; j < list_0.Count; j++)
				{
					List<IDrawObject> list4 = list_0[j];
					if (list4 != null && list4.Count != 0)
					{
						IDrawObject idrawObject_ = list3.Last();
						IDrawObject idrawObject_2 = list4.First();
						if (IsObjectsConnected(idrawObject_, idrawObject_2, bool_0, bool_1, double_1))
						{
							list2.AddRange(list4.ToList());
							list3 = list4;
						}
					}
				}
				list.Add(list2.ToList());
				list2.ForEach((IDrawObject item) =>
				{
					list_0.ForEach((List<IDrawObject> list7) =>
					{
						list7.Remove(item);
					});
				});
				list_0.RemoveAll((List<IDrawObject> list7) => list7 == null || list7.Count == 0);
				list2.Clear();
				i = -1;
			}
			if (list != null && list.Count > 1)
			{
				List<IDrawObject> list5 = list.First();
				List<IDrawObject> list6 = list.Last();
				IDrawObject idrawObject_3 = list6.Last();
				IDrawObject idrawObject_4 = list5.First();
				if (IsObjectsConnected(idrawObject_3, idrawObject_4, bool_0, bool_1, double_1))
				{
					list6.AddRange(list5.ToList());
					list.Remove(list5);
				}
			}
			list.RemoveAll((List<IDrawObject> list7) => list7 == null || list7.Count == 0);
			return list;
		}
		return null;
	}

	public static List<List<IDrawObject>> MergeShapesAccordingToConnection(List<List<IDrawObject>> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				List<IDrawObject> list_1 = list_0[i];
				if (list_1 != null && list_1.Count != 0)
				{
					IDrawObject idrawObject_ = list_1.Last();
					List<List<IDrawObject>> list_2 = list_0.Where((List<IDrawObject> list2) => list2 != list_1).ToList();
					List<IDrawObject> list = smethod_58(idrawObject_, list_2, bool_0, bool_1, double_1);
					if (list != null && list.Count != 0)
					{
						list_1.AddRange(list);
						list_0.Remove(list);
						i--;
					}
				}
			}
			list_0.RemoveAll((List<IDrawObject> list2) => list2 == null || list2.Count == 0);
			return list_0;
		}
		return null;
	}

	public static void ArrangeSingleShapeInOrder(CloseShapeTool closeShapeTool_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		if (closeShapeTool_0 != null && closeShapeTool_0.CloseShapeParam.DrawingObjects.Count >= 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects.Count <= 1)
		{
			ArrangeSingleShapeInOrder(closeShapeTool_0.CloseShapeParam.DrawingObjects.First(), eArc3PDirection_0);
		}
	}

	public static void ArrangeSingleShapeInOrder(IDrawObject idrawObject_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		if (idrawObject_0 == null)
		{
			return;
		}
		string string_0 = "_temp";
		List<IDrawObject> list_ = new List<IDrawObject>();
		IDrawObject drawObject = idrawObject_0;
		string id = drawObject.Id;
		switch (drawObject.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveTool curveTool = drawObject as CurveTool;
			LineTool line = LineTool.GetLine(new LineParameter(curveTool.CurveParam.StartPoint, curveTool.CurveParam.CenterPoint));
			line.Id += string_0;
			LineTool line2 = LineTool.GetLine(new LineParameter(curveTool.CurveParam.EndPoint, curveTool.CurveParam.CenterPoint));
			line2.Id += string_0;
			list_.Add(curveTool);
			list_.Add(line);
			list_.Add(line2);
			IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_);
			IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = GetDirection(ienumerable_);
			if (direction != eArc3PDirection_0)
			{
				ReverseShapes(ref list_);
			}
			list_.RemoveAll((IDrawObject drawObject2) => drawObject2.Id.Contains(string_0));
			CurveTool curveTool2 = null;
			if (list_ != null && list_.Count > 0)
			{
				curveTool2 = ((list_.First().ObjectType != CommonEnums.eShape.Arc) ? (list_.First() as CurveTool) : ArcHelper.ConvertArcToCurve(list_.First() as ArcTool));
				curveTool2.Id = id;
				drawObject = curveTool2;
			}
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			ArcTool arcTool = drawObject as ArcTool;
			LineTool line = LineTool.GetLine(new LineParameter(arcTool.ArcParam.StartPoint, arcTool.ArcParam.CenterPoint));
			line.Id += string_0;
			LineTool line2 = LineTool.GetLine(new LineParameter(arcTool.ArcParam.EndPoint, arcTool.ArcParam.CenterPoint));
			line2.Id += string_0;
			list_.Add(arcTool);
			list_.Add(line);
			list_.Add(line2);
			IEnumerable<UnitPoint> shapePoints = GetShapePoints(list_);
			IEnumerable<UnitPoint> ienumerable_ = (shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints);
			CommonEnums.eArc3PDirection direction = GetDirection(ienumerable_);
			if (direction != eArc3PDirection_0)
			{
				ReverseShapes(ref list_);
			}
			list_.RemoveAll((IDrawObject drawObject2) => drawObject2.Id.Contains(string_0));
			ArcTool arcTool2 = null;
			if (list_ != null && list_.Count > 0)
			{
				arcTool2 = ((list_.First().ObjectType != CommonEnums.eShape.Curve) ? (list_.First() as ArcTool) : ArcHelper.ConvertCurveToArc(list_.First() as CurveTool));
				arcTool2.Id = id;
				drawObject = arcTool2;
			}
			break;
		}
		}
	}

	public static void ArrangeCloseShapesHavingSingleShapeInOrder(List<CloseShapeTool> list_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			CloseShapeTool closeShapeTool = list_0[i];
			int num = (i + 1) % list_0.Count;
			if (num != 0)
			{
				CloseShapeTool closeShapeTool_ = list_0[num];
				List<UnitPoint> list = new List<UnitPoint>();
				List<UnitPoint> collection = smethod_49(closeShapeTool, bool_0: true);
				List<UnitPoint> collection2 = smethod_49(closeShapeTool_, bool_0: false);
				list.AddRange(collection);
				list.AddRange(collection2);
				IEnumerable<UnitPoint> ienumerable_ = (list.First().IsEqual(list.Last()) ? list.Take(Enumerable.Count(list) - 1) : list);
				CommonEnums.eArc3PDirection direction = GetDirection(ienumerable_);
				List<IDrawObject> list_1 = closeShapeTool.CloseShapeParam.DrawingObjects;
				if (eArc3PDirection_0 != direction)
				{
					ReverseShapes(ref list_1);
				}
			}
		}
	}

	private static List<UnitPoint> smethod_49(CloseShapeTool closeShapeTool_0, bool bool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		List<UnitPoint> list = new List<UnitPoint>();
		if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1)
		{
			UnitPoint item = smethod_50(closeShapeTool_0.CloseShapeParam.DrawingObjects.First(), bool_0: true);
			list.Add(item);
			if (bool_0)
			{
				UnitPoint item2 = smethod_50(closeShapeTool_0.CloseShapeParam.DrawingObjects.Last(), bool_0: false);
				list.Add(item2);
			}
		}
		else
		{
			UnitPoint item3 = smethod_50(closeShapeTool_0.CloseShapeParam.DrawingObjects.First(), bool_0: true);
			list.Add(item3);
			if (bool_0)
			{
				UnitPoint item4 = smethod_50(closeShapeTool_0.CloseShapeParam.DrawingObjects.First(), bool_0: false);
				list.Add(item4);
			}
		}
		return list;
	}

	private static UnitPoint smethod_50(IDrawObject idrawObject_0, bool bool_0)
	{
		if (idrawObject_0 == null)
		{
			return UnitPoint.Empty;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			if (bool_0)
			{
				return (idrawObject_0 as CurveTool).CurveParam.StartPoint;
			}
			return (idrawObject_0 as CurveTool).CurveParam.EndPoint;
		case CommonEnums.eShape.Line:
			if (bool_0)
			{
				return (idrawObject_0 as LineTool).LineParam.StartPoint;
			}
			return (idrawObject_0 as LineTool).LineParam.EndPoint;
		default:
			return UnitPoint.Empty;
		case CommonEnums.eShape.Arc:
			if (bool_0)
			{
				return (idrawObject_0 as ArcTool).ArcParam.StartPoint;
			}
			return (idrawObject_0 as ArcTool).ArcParam.EndPoint;
		}
	}

	public static List<IDrawObject> ReOrderShapes(int int_0, List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(list_0.Skip(int_0));
		list.AddRange(list_0.Take(int_0));
		return list;
	}

	internal static List<int> smethod_51(IDrawObject idrawObject_0, List<IDrawObject> list_0)
	{
		List<int> list = new List<int>();
		if (idrawObject_0 != null && !list_0.IsNullOrEmpty())
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				if (IsObjectsConnected(idrawObject_0, list_0[i]))
				{
					list.Add(i);
				}
			}
			list.Sort();
			return list;
		}
		return list;
	}

	internal static IDrawObject smethod_52(IDrawObject idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, double double_1 = 0.01)
	{
		if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
		{
			int num = 0;
			IDrawObject drawObject;
			while (true)
			{
				if (num < list_0.Count)
				{
					drawObject = list_0[num];
					if (drawObject != null && !(idrawObject_0.Id == drawObject.Id) && IsObjectsConnected(idrawObject_0, drawObject, bool_0, bool_1, double_1))
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			return drawObject;
		}
		return null;
	}

	internal static List<IDrawObject> smethod_53(IDrawObject idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, double double_1 = 0.01)
	{
		List<IDrawObject> list_1 = new List<IDrawObject>();
		return smethod_59(idrawObject_0, bool_0, bool_1, list_0, list_1, double_1);
	}

	internal static List<List<IDrawObject>> smethod_54(List<List<IDrawObject>> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<List<IDrawObject>> list_1 = new List<List<IDrawObject>>();
			list_0.ForEach((List<IDrawObject> source) =>
			{
				list_1.Add(source.ToList());
			});
			List<List<IDrawObject>> list_2 = smethod_55(list_0, null, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
			if (list_2 != null && list_2.Count != 0)
			{
				if (list_2.Count == list_1.Count)
				{
					return list_2;
				}
				if (list_2.Count < list_1.Count && list_0 != null && list_0.Count > 0)
				{
					list_0.ForEach((List<IDrawObject> item) =>
					{
						list_2.Add(item);
					});
					return list_2;
				}
				return list_2;
			}
			return list_1;
		}
		return list_0;
	}

	internal static List<List<IDrawObject>> smethod_55(List<List<IDrawObject>> list_0, List<List<IDrawObject>> list_1, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			if (list_1 == null)
			{
				list_1 = new List<List<IDrawObject>>();
			}
			List<IDrawObject> list = list_1.LastOrDefault();
			if (list == null)
			{
				List<IDrawObject> item = list_0.First();
				list_1.Add(item);
				list_0.Remove(item);
				list = list_1.LastOrDefault();
			}
			IDrawObject idrawObject_ = list.LastOrDefault();
			List<IDrawObject> list2 = smethod_58(idrawObject_, list_0, bool_0, bool_1, double_1);
			if (list2 != null)
			{
				list_1.Add(list2.ToList());
				list_0.Remove(list2);
				list_1 = smethod_55(list_0, list_1, bool_0, bool_1, double_1);
			}
			return list_1;
		}
		return list_1;
	}

	internal static List<CloseShapeTool> smethod_56(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			CloseShapeTool closeShapeTool = list_1.LastOrDefault();
			if (closeShapeTool == null)
			{
				CloseShapeTool item = list_0.First();
				list_1.Add(item);
				list_0.Remove(item);
				closeShapeTool = list_1.LastOrDefault();
			}
			IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
			CloseShapeTool closeShapeTool2 = smethod_57(idrawObject_, list_0, bool_0, bool_1, double_1);
			if (closeShapeTool2 != null)
			{
				list_1.Add(closeShapeTool2);
				list_0.Remove(closeShapeTool2);
				list_1 = smethod_56(list_0, list_1, bool_0, bool_1, double_1);
			}
			return list_1;
		}
		return list_1;
	}

	internal static CloseShapeTool smethod_57(IDrawObject idrawObject_0, List<CloseShapeTool> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (idrawObject_0 == null)
		{
			return null;
		}
		foreach (CloseShapeTool item in list_0)
		{
			if (item != null)
			{
				List<IDrawObject> drawingObjects = item.CloseShapeParam.DrawingObjects;
				IDrawObject idrawObject_1 = (bool_1 ? drawingObjects.FirstOrDefault() : drawingObjects.LastOrDefault());
				if (IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0, bool_1, double_1))
				{
					return item;
				}
			}
		}
		return null;
	}

	internal static List<IDrawObject> smethod_58(IDrawObject idrawObject_0, List<List<IDrawObject>> list_0, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
		{
			foreach (List<IDrawObject> item in list_0)
			{
				IDrawObject idrawObject_1 = (bool_1 ? item.FirstOrDefault() : item.LastOrDefault());
				if (IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0, bool_1, double_1))
				{
					return item;
				}
			}
			return null;
		}
		return null;
	}

	private static List<IDrawObject> smethod_59(IDrawObject idrawObject_0, bool bool_0, bool bool_1, List<IDrawObject> list_0, List<IDrawObject> list_1, double double_1)
	{
		if (idrawObject_0 == null)
		{
			return list_1;
		}
		if (list_0 != null && list_0.Count != 0)
		{
			IDrawObject drawObject = smethod_52(idrawObject_0, bool_0, bool_1, list_0, double_1);
			if (drawObject == null)
			{
				return list_1;
			}
			list_1.Add(drawObject);
			list_0.Remove(drawObject);
			list_1 = smethod_59(list_1.LastOrDefault(), bool_0, bool_1, list_0, list_1, double_1);
			return list_1;
		}
		return list_1;
	}

	public static bool IsObjectsConnected(IDrawObject idrawObject_0, IDrawObject idrawObject_1, double double_1 = 0.01)
	{
		if (idrawObject_0 != null && idrawObject_1 != null)
		{
			UnitPoint startPoint = GetStartPoint(idrawObject_0);
			UnitPoint endPoint = GetEndPoint(idrawObject_0);
			UnitPoint startPoint2 = GetStartPoint(idrawObject_1);
			UnitPoint endPoint2 = GetEndPoint(idrawObject_1);
			if (!startPoint.EqualsInPrecision(startPoint2, double_1) && !startPoint.EqualsInPrecision(endPoint2, double_1) && !endPoint.EqualsInPrecision(startPoint2, double_1) && !endPoint.EqualsInPrecision(endPoint2, double_1))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool IsObjectsConnected(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1, bool bool_2, double double_1 = 0.01)
	{
		if (idrawObject_0 != null && idrawObject_1 != null)
		{
			if (bool_2 && idrawObject_0.Id == idrawObject_1.Id)
			{
				return false;
			}
			return IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0, bool_1, double_1);
		}
		return false;
	}

	public static bool IsObjectsConnected(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, double double_1 = 0.01)
	{
		UnitPoint empty = UnitPoint.Empty;
		empty = ((!bool_0) ? GetEndPoint(idrawObject_0) : GetStartPoint(idrawObject_0));
		UnitPoint startPoint = GetStartPoint(idrawObject_1);
		UnitPoint endPoint = GetEndPoint(idrawObject_1);
		if (empty.EqualsInPrecision(startPoint, double_1))
		{
			return true;
		}
		if (empty.EqualsInPrecision(endPoint, double_1))
		{
			return true;
		}
		return false;
	}

	public static bool IsObjectsConnected(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1, double double_1 = 0.01)
	{
		UnitPoint startPoint = GetStartPoint(idrawObject_0);
		UnitPoint endPoint = GetEndPoint(idrawObject_0);
		UnitPoint startPoint2 = GetStartPoint(idrawObject_1);
		UnitPoint endPoint2 = GetEndPoint(idrawObject_1);
		if (bool_0 && bool_1)
		{
			if (startPoint.EqualsInPrecision(startPoint2, double_1))
			{
				return true;
			}
		}
		else if (!bool_0 && !bool_1)
		{
			if (endPoint.EqualsInPrecision(endPoint2, double_1))
			{
				return true;
			}
		}
		else if (bool_0 && !bool_1)
		{
			if (startPoint.EqualsInPrecision(endPoint2, double_1))
			{
				return true;
			}
		}
		else if (!bool_0 && bool_1 && endPoint.EqualsInPrecision(startPoint2, double_1))
		{
			return true;
		}
		return false;
	}

	public static bool IsObjectConnected(UnitPoint unitPoint_0, IDrawObject idrawObject_0, bool bool_0, double double_1 = 0.01)
	{
		if (bool_0)
		{
			UnitPoint startPoint = GetStartPoint(idrawObject_0);
			if (unitPoint_0.EqualsInPrecision(startPoint, double_1))
			{
				return true;
			}
		}
		else
		{
			UnitPoint endPoint = GetEndPoint(idrawObject_0);
			if (unitPoint_0.EqualsInPrecision(endPoint, double_1))
			{
				return true;
			}
		}
		return false;
	}

	public static List<IDrawObject> SplitObject(UnitPoint unitPoint_0, IDrawObject idrawObject_0, double double_1 = 0.01)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			if (curveTool.CurveParam.StartPoint.EqualsInPrecision4(curveTool.CurveParam.EndPoint))
			{
				return list;
			}
			if (!unitPoint_0.EqualsInPrecision(curveTool.CurveParam.StartPoint, double_1) && !unitPoint_0.EqualsInPrecision(curveTool.CurveParam.EndPoint, double_1))
			{
				CurveTool curve = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, unitPoint_0, curveTool.CurveParam.Direction));
				CurveTool curve2 = CurveTool.GetCurve(new CurveParameter(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint_0, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction));
				list.Add(curve);
				list.Add(curve2);
			}
			else
			{
				list.Add(curveTool);
			}
			break;
		}
		case CommonEnums.eShape.Line:
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			if (!unitPoint_0.EqualsInPrecision(lineTool.LineParam.StartPoint, double_1) && !unitPoint_0.EqualsInPrecision(lineTool.LineParam.EndPoint, double_1))
			{
				LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, unitPoint_0));
				LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, lineTool.LineParam.EndPoint));
				list.Add(line);
				list.Add(line2);
			}
			else
			{
				list.Add(lineTool);
			}
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			CircleTool circleTool = idrawObject_0 as CircleTool;
			double num = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint_0);
			double num2 = (num + 180.0) % 360.0;
			CurveParameter curveParameter = new CurveParameter(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, num2);
			curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
			CurveParameter curveParameter_ = curveParameter;
			CurveTool curve = CurveTool.GetCurve(curveParameter_);
			CurveParameter curveParameter2 = new CurveParameter(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num2, num);
			curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
			CurveParameter curveParameter_2 = curveParameter2;
			CurveTool curve2 = CurveTool.GetCurve(curveParameter_2);
			list.Add(curve);
			list.Add(curve2);
			break;
		}
		}
		return list;
	}

	public static UnitPoint GetConnectionPoint(IDrawObject idrawObject_0, IDrawObject idrawObject_1, double double_1 = 0.01)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Circle && idrawObject_1.ObjectType != CommonEnums.eShape.Circle)
		{
			UnitPoint startPoint = GetStartPoint(idrawObject_0);
			UnitPoint endPoint = GetEndPoint(idrawObject_0);
			UnitPoint startPoint2 = GetStartPoint(idrawObject_1);
			UnitPoint endPoint2 = GetEndPoint(idrawObject_1);
			if (!startPoint.EqualsInPrecision(startPoint2, double_1) && !startPoint.EqualsInPrecision(endPoint2, double_1))
			{
				if (!endPoint.EqualsInPrecision(startPoint2, double_1) && !endPoint.EqualsInPrecision(endPoint2, double_1))
				{
					return UnitPoint.Empty;
				}
				return endPoint;
			}
			return startPoint;
		}
		return UnitPoint.Empty;
	}

	public static void AssignExistingObjectId(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 != null && idrawObject_1 != null)
		{
			idrawObject_1.Id = idrawObject_0.Id;
		}
	}

	public static void AssignExistingFamilyId(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0 != null && idrawObject_1 != null)
		{
			idrawObject_1.FamilyId = idrawObject_0.FamilyId;
		}
	}

	public static void AssignExistingBevelObjects(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		idrawObject_1.BevelObjects.TopBevelObject = idrawObject_0.BevelObjects.TopBevelObject;
		idrawObject_1.BevelObjects.BottomBevelObject = idrawObject_0.BevelObjects.BottomBevelObject;
	}

	public static void AssignExistingBevelParameter(IShapeParameter existingParameter, IShapeParameter clonedParameter)
	{
		if (existingParameter.Bevel != null)
		{
			clonedParameter.Bevel = existingParameter.Bevel.Clone();
		}
	}

	public static CloseShapeTool CloneCloseShapeWithSameId(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
		CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
		closeShapeTool.Id = closeShapeTool_0.Id;
		closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
		closeShapeTool.IsTopBevelDirty = closeShapeTool_0.IsTopBevelDirty;
		closeShapeTool.IsBottomBevelDirty = closeShapeTool_0.IsBottomBevelDirty;
		closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
		closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(collection);
		return closeShapeTool;
	}

	private static List<IDrawObject> smethod_60(List<IDrawObject> list_0)
	{
		if (list_0 == null)
		{
			return null;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			IDrawObject drawObject = item.Clone();
			drawObject.Id = item.Id;
			if (item.BevelObjects.TopBevelObject != null)
			{
				drawObject.BevelObjects.TopBevelObject.Id = item.BevelObjects.TopBevelObject.Id;
			}
			if (item.BevelObjects.TopBevelAttachedObjects != null)
			{
				for (int i = 0; i < item.BevelObjects.TopBevelAttachedObjects.Count; i++)
				{
					drawObject.BevelObjects.TopBevelAttachedObjects[i].Id = item.BevelObjects.TopBevelAttachedObjects[i].Id;
				}
			}
			if (item.BevelObjects.BottomBevelObject != null)
			{
				drawObject.BevelObjects.BottomBevelObject.Id = item.BevelObjects.BottomBevelObject.Id;
			}
			if (item.BevelObjects.BottomBevelAttachedObjects != null)
			{
				for (int j = 0; j < item.BevelObjects.BottomBevelAttachedObjects.Count; j++)
				{
					drawObject.BevelObjects.BottomBevelAttachedObjects[j].Id = item.BevelObjects.BottomBevelAttachedObjects[j].Id;
				}
			}
			list.Add(drawObject);
		}
		return list;
	}

	public static CloseShapeTool CloneCloseShapeWithSameId(CloseShapeTool closeShapeTool_0, bool bool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		if (!bool_0)
		{
			return CloneCloseShapeWithSameId(closeShapeTool_0);
		}
		CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
		closeShapeTool.Id = closeShapeTool_0.Id;
		closeShapeTool.IsTopBevelDirty = closeShapeTool_0.IsTopBevelDirty;
		closeShapeTool.IsBottomBevelDirty = closeShapeTool_0.IsBottomBevelDirty;
		CloseShapeTool topBevelCloseShape = CloneCloseShapeWithSameId(closeShapeTool_0.TopBevelCloseShape);
		closeShapeTool.SetTopBevelCloseShape(topBevelCloseShape);
		CloseShapeTool bottomBevelCloseShape = CloneCloseShapeWithSameId(closeShapeTool_0.BottomBevelCloseShape);
		closeShapeTool.SetBottomBevelCloseShape(bottomBevelCloseShape);
		List<IDrawObject> list = smethod_60(closeShapeTool_0.CloseShapeParam.DrawingObjects);
		if (list != null)
		{
			closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
		}
		return closeShapeTool;
	}

	public static CAMShapeTool CloneCamShapeWithSameId(CAMShapeTool camshapeTool_0)
	{
		CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
		cAMShapeTool.Id = camshapeTool_0.Id;
		cAMShapeTool.UniqueID = camshapeTool_0.UniqueID;
		CloseShapeTool closedShapeOuterLayer = CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bool_0: true);
		cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
		for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
		{
			CloseShapeTool value = CloneCloseShapeWithSameId(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i], bool_0: true);
			cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i] = value;
		}
		cAMShapeTool.UpdateMeasurementsAndLocation();
		return cAMShapeTool;
	}

	public static IDrawObject CloneDrawingObjectWithSameId(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return null;
		}
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	public static int GetPreviousIndex(int int_0, int int_1)
	{
		if (int_0 < 0)
		{
			return int_0;
		}
		return (int_0 == 0) ? (int_1 - 1) : (int_0 - 1);
	}

	public static int GetNextIndex(int int_0, int int_1)
	{
		if (int_0 < 0)
		{
			return int_0;
		}
		return (int_0 != int_1 - 1) ? (int_0 + 1) : 0;
	}

	public static List<IDrawObject> GetObjectsBetweenIndexes(List<IDrawObject> list_0, int int_0, int int_1)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			int nextIndex = GetNextIndex(int_0, list_0.Count);
			if (nextIndex == int_1)
			{
				return null;
			}
			while (nextIndex != int_1)
			{
				list.Add(list_0[nextIndex]);
				nextIndex = GetNextIndex(nextIndex, list_0.Count);
			}
			return list;
		}
		return null;
	}

	public static List<IDrawObject> RemoveVerySmallObjects(List<IDrawObject> list_0, double double_1 = 0.01)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			double_1 *= CommonConstants.MMScan;
			List<IDrawObject> list = new List<IDrawObject>();
			foreach (IDrawObject item in list_0.ToList())
			{
				double num = Math.Round(Utils.CalculatePerimeter(item), 4);
				if (!(num > double_1))
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				list.ForEach((IDrawObject idrawObject_0) =>
				{
					list_0.Remove(idrawObject_0);
				});
			}
			return list_0;
		}
		return list_0;
	}

	internal static CloseShapeTool smethod_61(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
		{
			return null;
		}
		if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
		{
			List<IDrawObject> list_0 = new List<IDrawObject>();
			autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.ForEach((AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0) =>
			{
				list_0.AddRange(autoOrderedCommonCutLeadPoint_0.DrawObjects.CloneWithSameId());
			});
			CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
			closeShapeTool.IsOuterShape = (autoOrderedCommonCutCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			return closeShapeTool;
		}
		return null;
	}

	internal static List<IDrawObject> smethod_62(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		if (autoOrderedCommonCutCloseShapeLeadPoint_0 == null)
		{
			return null;
		}
		if (autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Count != 0)
		{
			List<IDrawObject> list = new List<IDrawObject>();
			{
				foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints)
				{
					list.AddRange(autoOrderedCommonCutLeadPoint.DrawObjects);
				}
				return list;
			}
		}
		return null;
	}

	internal static bool smethod_63(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, bool bool_0 = true)
	{
		if (idrawObject_0 != null && idrawObject_1 != null)
		{
			int int_ = list_0.IndexOf(idrawObject_0);
			int num = list_0.IndexOf(idrawObject_1);
			bool flag = false;
			int num2 = -1;
			int num3 = -1;
			if (bool_0)
			{
				IDrawObject drawObject = smethod_64(idrawObject_0, list_0);
				IDrawObject drawObject2 = smethod_65(idrawObject_0, list_0);
				if (drawObject == null || drawObject2 == null)
				{
					return false;
				}
				num2 = list_0.IndexOf(drawObject);
				num3 = list_0.IndexOf(drawObject2);
			}
			else
			{
				num2 = GetPreviousIndex(int_, list_0.Count);
				num3 = GetNextIndex(int_, list_0.Count);
			}
			if (num2 != -1 && num3 != -1)
			{
				if (!(flag = num3 == num))
				{
					flag = num2 == num;
				}
				return flag;
			}
			return false;
		}
		return false;
	}

	internal static IDrawObject smethod_64(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_0 = true)
	{
		int num = list_0.IndexOf(idrawObject_0);
		if (num < 0)
		{
			return null;
		}
		int previousIndex = GetPreviousIndex(num, list_0.Count);
		IDrawObject drawObject = list_0[previousIndex];
		if (!bool_0)
		{
			return drawObject;
		}
		while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
		{
			previousIndex = GetPreviousIndex(previousIndex, list_0.Count);
			drawObject = list_0[previousIndex];
		}
		return drawObject;
	}

	internal static IDrawObject smethod_65(IDrawObject idrawObject_0, List<IDrawObject> list_0, bool bool_0 = true)
	{
		int num = list_0.IndexOf(idrawObject_0);
		if (num < 0)
		{
			return null;
		}
		int nextIndex = GetNextIndex(num, list_0.Count);
		IDrawObject drawObject = list_0[nextIndex];
		if (!bool_0)
		{
			return drawObject;
		}
		while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
		{
			nextIndex = GetNextIndex(nextIndex, list_0.Count);
			drawObject = list_0[nextIndex];
		}
		return drawObject;
	}

	internal static bool smethod_66(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
	{
		if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
		{
			UnitPoint startPoint = GetStartPoint(idrawObject_0);
			return startPoint.EqualsInPrecision(unitPoint_0, double_1);
		}
		return false;
	}

	internal static bool smethod_67(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
	{
		if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
		{
			UnitPoint endPoint = GetEndPoint(idrawObject_0);
			return endPoint.EqualsInPrecision(unitPoint_0, double_1);
		}
		return false;
	}

	internal static bool smethod_68(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1 = 0.001)
	{
		if (idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
		{
			UnitPoint startPoint = GetStartPoint(idrawObject_0);
			if (startPoint.EqualsInPrecision(unitPoint_0, double_1))
			{
				return true;
			}
			UnitPoint endPoint = GetEndPoint(idrawObject_0);
			if (endPoint.EqualsInPrecision(unitPoint_0, double_1))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	internal static bool smethod_69(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
	{
		if (idrawObject_0 != null && idrawObject_1 != null && list_0 != null)
		{
			int num = list_0.IndexOf(idrawObject_0);
			int num2 = list_0.IndexOf(idrawObject_1);
			if (num >= 0 && num2 >= 0)
			{
				if (num == 0)
				{
					return num2 == list_0.Count - 1;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static bool smethod_70(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
	{
		if (idrawObject_0 != null && idrawObject_1 != null && list_0 != null)
		{
			int num = list_0.IndexOf(idrawObject_0);
			int num2 = list_0.IndexOf(idrawObject_1);
			if (num >= 0 && num2 >= 0)
			{
				if (num == list_0.Count - 1)
				{
					return num2 == 0;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static void smethod_71(IDrawObject idrawObject_0, UnitPoint unitPoint_0, bool bool_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			if (bool_0)
			{
				lineTool.LineParam.StartPoint = unitPoint_0;
			}
			else
			{
				lineTool.LineParam.EndPoint = unitPoint_0;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			if (bool_0)
			{
				curveTool.CurveParam.StartPoint = unitPoint_0;
			}
			else
			{
				curveTool.CurveParam.EndPoint = unitPoint_0;
			}
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse)
		{
			EllipseTool ellipseTool = idrawObject_0 as EllipseTool;
			double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0) - (double)ellipseTool.Angle;
			if (bool_0)
			{
				ellipseTool.EllipseParam.StartAngleR = num * (Math.PI / 180.0);
			}
			else
			{
				ellipseTool.EllipseParam.EndAngleR = num * (Math.PI / 180.0);
			}
		}
	}

	internal static List<CloseShapeTool> smethod_72(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
	{
		if (camshapeTool_0 != null && closeShapeTool_0 != null && !closeShapeTool_0.IsOuterShape)
		{
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
			foreach (CloseShapeTool item in closedShapeInnerObjects)
			{
				CloseShapeTool closeShapeTool = item;
				switch (bevelCuttingType_0)
				{
				case BevelCuttingType.Top:
					closeShapeTool = item.TopBevelCloseShape;
					break;
				case BevelCuttingType.Bottom:
					closeShapeTool = item.BottomBevelCloseShape;
					break;
				}
				if (closeShapeTool != closeShapeTool_0 && closeShapeTool != null)
				{
					list.Add(closeShapeTool);
				}
			}
			return smethod_78(list, closeShapeTool_0);
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_73(ToolPath toolPath_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
	{
		if (camshapeTool_0 != null && closeShapeTool_0 != null && !closeShapeTool_0.IsOuterShape)
		{
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
			foreach (CloseShapeTool item in closedShapeInnerObjects)
			{
				CloseShapeTool closeShapeTool = item;
				if (bevelCuttingType_0 == BevelCuttingType.Top)
				{
					closeShapeTool = item.TopBevelCloseShape;
				}
				if (bevelCuttingType_0 == BevelCuttingType.Bottom)
				{
					closeShapeTool = item.BottomBevelCloseShape;
				}
				if (closeShapeTool != closeShapeTool_0 && toolPath_0.FindLeadPointByCloseShapeID(item.Id, BevelCuttingType.Side) != null)
				{
					list.Add(closeShapeTool);
				}
			}
			return smethod_78(list, closeShapeTool_0);
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_74(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
	{
		if (closeShapeTool_0 != null && list_0 != null && list_0.Count != 0)
		{
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			foreach (CloseShapeTool item in list_0)
			{
				if (closeShapeTool_0.IsOuterShape == item.IsOuterShape)
				{
					CloseShapeTool closeShapeTool = item;
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						closeShapeTool = item.TopBevelCloseShape;
					}
					if (bevelCuttingType_0 == BevelCuttingType.Bottom)
					{
						closeShapeTool = item.BottomBevelCloseShape;
					}
					if (closeShapeTool != closeShapeTool_0)
					{
						list.Add(closeShapeTool);
					}
				}
			}
			return smethod_78(list, closeShapeTool_0);
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_75(CAMShapeTool camshapeTool_0, List<CloseShapeTool> list_0, BevelCuttingType bevelCuttingType_0)
	{
		if (camshapeTool_0 != null && list_0 != null)
		{
			Dictionary<string, CloseShapeTool> dictionary = new Dictionary<string, CloseShapeTool>();
			foreach (CloseShapeTool item in list_0)
			{
				if (!dictionary.ContainsKey(item.FamilyId))
				{
					dictionary.Add(item.FamilyId, item);
				}
			}
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
			for (int i = 0; i < closedShapeInnerObjects.Count; i++)
			{
				CloseShapeTool closeShapeTool = closedShapeInnerObjects[i];
				if (closeShapeTool != null)
				{
					CloseShapeTool closeShapeTool2 = closeShapeTool;
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						closeShapeTool2 = closeShapeTool.TopBevelCloseShape;
					}
					if (bevelCuttingType_0 == BevelCuttingType.Bottom)
					{
						closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
					}
					if (closeShapeTool2 != null && dictionary.TryGetValue(closeShapeTool2.FamilyId, out var value))
					{
						closeShapeTool2.RotationAngle = value.RotationAngle;
						list.Add(closeShapeTool2);
					}
				}
			}
			return list;
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_76(CAMShapeTool camshapeTool_0, List<CloseShapeTool> list_0, double double_1, BevelCuttingType bevelCuttingType_0, bool bool_0)
	{
		if (camshapeTool_0 != null && list_0 != null)
		{
			Dictionary<string, CloseShapeTool> dictionary = new Dictionary<string, CloseShapeTool>();
			foreach (CloseShapeTool item in list_0)
			{
				if (!dictionary.ContainsKey(item.FamilyId))
				{
					dictionary.Add(item.FamilyId, item);
				}
			}
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
			for (int i = 0; i < closedShapeInnerObjects.Count; i++)
			{
				CloseShapeTool closeShapeTool = closedShapeInnerObjects[i];
				if (closeShapeTool != null)
				{
					CloseShapeTool closeShapeTool2 = closeShapeTool;
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						closeShapeTool2 = closeShapeTool.TopBevelCloseShape;
					}
					if (bevelCuttingType_0 == BevelCuttingType.Bottom)
					{
						closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
					}
					if (closeShapeTool2 != null && dictionary.TryGetValue(closeShapeTool2.FamilyId, out var value) && (value.IsCircle || !bool_0 || double_1.EqualsInPrecision4Rounded(value.RotationAngle)))
					{
						list.Add(closeShapeTool2);
					}
				}
			}
			return list;
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_77(BevelCuttingType bevelCuttingType_0, List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
	{
		if (list_1 != null && list_1.Count != 0 && list_0 != null && list_0.Count != 0)
		{
			Dictionary<string, CloseShapeTool> dictionary = new Dictionary<string, CloseShapeTool>();
			foreach (CloseShapeTool item in list_0)
			{
				if (!dictionary.ContainsKey(item.FamilyId))
				{
					dictionary.Add(item.FamilyId, item);
				}
			}
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			{
				foreach (CloseShapeTool item2 in list_1)
				{
					CloseShapeTool closeShapeTool = item2;
					if (bevelCuttingType_0 == BevelCuttingType.Top)
					{
						closeShapeTool = item2.TopBevelCloseShape;
					}
					if (bevelCuttingType_0 == BevelCuttingType.Bottom)
					{
						closeShapeTool = item2.BottomBevelCloseShape;
					}
					if (closeShapeTool != null && dictionary.TryGetValue(closeShapeTool.FamilyId, out var value))
					{
						closeShapeTool.RotationAngle = value.RotationAngle;
						list.Add(closeShapeTool);
					}
				}
				return list;
			}
		}
		return null;
	}

	internal static List<CloseShapeTool> smethod_78(List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0)
	{
		return CompareShapeHelper.smethod_0(list_0, closeShapeTool_0);
	}

	internal static void smethod_79(List<CloseShapeTool> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		foreach (CloseShapeTool item in list_0)
		{
			if (item != null)
			{
				item.RotationAngle = 0.0;
			}
		}
	}

	private static bool smethod_80(List<IDrawObject> list_0, ref List<double> list_1, ref List<Tuple<double, double>> list_2, ref List<double> list_3, ref List<Tuple<double, double>> list_4)
	{
		foreach (IDrawObject item in list_0)
		{
			if (item.ObjectType == CommonEnums.eShape.Line)
			{
				if (list_1 == null)
				{
					list_1 = new List<double>();
				}
				list_1.Add(((LineParameter)item.ShapeParam).Length);
				continue;
			}
			if (item.ObjectType == CommonEnums.eShape.Arc)
			{
				if (list_2 == null)
				{
					list_2 = new List<Tuple<double, double>>();
				}
				ArcTool arcTool = item as ArcTool;
				list_2.Add(new Tuple<double, double>(arcTool.ArcParam.Radius, ArcHelper.GetCurveLenght(arcTool.ArcParam.Radius, Math.Abs(arcTool.ArcParam.SweepAngle) % 360.0)));
				continue;
			}
			if (item.ObjectType == CommonEnums.eShape.Curve)
			{
				if (list_2 == null)
				{
					list_2 = new List<Tuple<double, double>>();
				}
				CurveTool curveTool = item as CurveTool;
				list_2.Add(new Tuple<double, double>(curveTool.CurveParam.Radius, ArcHelper.GetCurveLenght(curveTool.CurveParam)));
				continue;
			}
			if (item.ObjectType == CommonEnums.eShape.Circle)
			{
				if (list_3 == null)
				{
					list_3 = new List<double>();
				}
				list_3.Add(((CircleParameter)item.ShapeParam).Radius);
				continue;
			}
			if (item.ObjectType == CommonEnums.eShape.Ellipse)
			{
				if (list_4 == null)
				{
					list_4 = new List<Tuple<double, double>>();
				}
				EllipseTool ellipseTool = item as EllipseTool;
				list_4.Add(new Tuple<double, double>(ellipseTool.EllipseParam.XRadius, ellipseTool.EllipseParam.YRadius));
				continue;
			}
			return false;
		}
		return true;
	}

	private static double smethod_81(double double_1)
	{
		return double_1 % 360.0;
	}

	internal static bool smethod_82(List<IDrawObject> list_0, List<IDrawObject> list_1)
	{
		if (list_0 != null && list_1 != null)
		{
			if (list_0.Count != list_1.Count)
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				if (num < list_0.Count)
				{
					IDrawObject drawObject = list_0[num];
					IDrawObject drawObject2 = list_1[num];
					if (drawObject.FamilyId != drawObject2.FamilyId)
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	internal static void smethod_83(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		idrawObject_1.FamilyId = idrawObject_0.FamilyId;
	}

	internal static bool smethod_84(double double_1, double double_2, int int_0 = 1)
	{
		return Math.Round(double_1 % 360.0, int_0) == Math.Round(double_2 % 360.0, int_0);
	}

	internal static int smethod_85(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_1 = 0.001)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = drawObject as CurveTool;
				if (!curveTool.CurveParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
				{
					if (curveTool.CurveParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
					{
						return i;
					}
					break;
				}
				return i;
			}
			case CommonEnums.eShape.Line:
			{
				LineTool lineTool = drawObject as LineTool;
				if (!lineTool.LineParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
				{
					if (lineTool.LineParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
					{
						return i;
					}
					break;
				}
				return i;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = drawObject as ArcTool;
				if (!arcTool.ArcParam.StartPoint.EqualsInPrecision(unitPoint_0, double_1))
				{
					if (arcTool.ArcParam.EndPoint.EqualsInPrecision(unitPoint_0, double_1))
					{
						return i;
					}
					break;
				}
				return i;
			}
			}
		}
		return -1;
	}

	internal static double smethod_86(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return -1.0;
		}
		return idrawObject_0.ObjectType switch
		{
			CommonEnums.eShape.Curve => ArcHelper.GetCurveLenght(idrawObject_0.ShapeParam as CurveParameter), 
			CommonEnums.eShape.Line => (idrawObject_0.ShapeParam as LineParameter).Length, 
			CommonEnums.eShape.Arc => ArcHelper.GetArcLenght(idrawObject_0.ShapeParam as ArcParameter), 
			_ => -1.0, 
		};
	}

	internal static double smethod_87(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return -1.0;
		}
		switch (idrawObject_0.ObjectType)
		{
		default:
			return -1.0;
		case CommonEnums.eShape.Curve:
			return (idrawObject_0.ShapeParam as CurveParameter).Radius;
		case CommonEnums.eShape.Arc3:
			return (idrawObject_0.ShapeParam as Arc3Parameter).Radius;
		case CommonEnums.eShape.Circle:
			return (idrawObject_0.ShapeParam as CircleParameter).Radius;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
			return (idrawObject_0.ShapeParam as ArcParameter).Radius;
		}
	}

	internal static UnitPoint smethod_88(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return UnitPoint.Empty;
		}
		switch (idrawObject_0.ObjectType)
		{
		default:
			return UnitPoint.Empty;
		case CommonEnums.eShape.Curve:
			return (idrawObject_0.ShapeParam as CurveParameter).CenterPoint;
		case CommonEnums.eShape.Arc3:
			return (idrawObject_0.ShapeParam as Arc3Parameter).CenterPoint;
		case CommonEnums.eShape.Circle:
			return (idrawObject_0.ShapeParam as CircleParameter).CenterPoint;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
			return (idrawObject_0.ShapeParam as ArcParameter).CenterPoint;
		}
	}

	internal static List<IDrawObject> smethod_89(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return null;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Rectangle)
		{
			if (!(idrawObject_0 is RectangleTool rectangleTool))
			{
				return null;
			}
			PolyLineTool polyLine = rectangleTool.GetPolyLine();
			if (polyLine == null)
			{
				return null;
			}
			List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLine);
			if (list2 == null || list2.Count == 0)
			{
				return null;
			}
			list.AddRange(list2);
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.Polygon)
		{
			if (!(idrawObject_0 is PolygonTool polygonTool))
			{
				return null;
			}
			PolyLineTool polyLine2 = polygonTool.GetPolyLine();
			if (polyLine2 == null)
			{
				return null;
			}
			List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLine2);
			if (list3 == null || list3.Count == 0)
			{
				return null;
			}
			list.AddRange(list3);
		}
		else if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine)
		{
			if (!(idrawObject_0 is PolyLineTool polyLineTool_))
			{
				return null;
			}
			List<LineTool> list4 = PolylineHelper.DividePolyLineToLines(polyLineTool_);
			if (list4 == null || list4.Count == 0)
			{
				return null;
			}
			list.AddRange(list4);
		}
		else
		{
			list.Add(idrawObject_0);
		}
		return list;
	}

	internal static bool smethod_90(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
		{
			return false;
		}
		return true;
	}

	internal static Tuple<int, IDrawObject> smethod_91(List<IDrawObject> list_0, UnitPoint unitPoint_0, double double_1)
	{
		int item = -1;
		double num = -1.0;
		IDrawObject drawObject = null;
		Tuple<int, IDrawObject> tuple = null;
		for (int i = 0; i < list_0.Count; i++)
		{
			bool flag = false;
			IDrawObject drawObject2 = list_0[i];
			if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Marking)
			{
				continue;
			}
			UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
			for (int j = 0; j < polylinePoints.Length - 1; j++)
			{
				UnitPoint unitPoint = polylinePoints[j];
				UnitPoint unitPoint2 = polylinePoints[j + 1];
				if (LineHelper.IsFloatingPointInLine(unitPoint, unitPoint2, unitPoint_0, double_1))
				{
					if (unitPoint.EqualsInPrecision4(unitPoint_0) || unitPoint2.EqualsInPrecision4(unitPoint_0))
					{
						item = i;
						drawObject = drawObject2;
						flag = true;
						break;
					}
					double num2 = PointHelper.Distance(unitPoint_0, unitPoint);
					double num3 = PointHelper.Distance(unitPoint_0, unitPoint2);
					double num4 = ((num2 < num3) ? num2 : num3);
					if (drawObject == null || num4 < num)
					{
						item = i;
						num = num4;
						drawObject = drawObject2;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (drawObject == null)
		{
			return null;
		}
		return new Tuple<int, IDrawObject>(item, drawObject);
	}

	internal static UnitPoint smethod_92(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1)
	{
		if (idrawObject_0 != null && !unitPoint_0.IsEmpty)
		{
			if (double_1 > 3.0)
			{
				double_1 = 3.0;
			}
			UnitPoint empty = UnitPoint.Empty;
			UnitPoint empty2 = UnitPoint.Empty;
			UnitPoint result = UnitPoint.Empty;
			switch (idrawObject_0.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
				result = ArcHelper.GetPointOnCurveAtAngle(curveParameter, LineHelper.LineAngle(curveParameter.CenterPoint, unitPoint_0));
				break;
			}
			case CommonEnums.eShape.Arc3:
			{
				Arc3Parameter arc3Parameter = idrawObject_0.ShapeParam as Arc3Parameter;
				result = ArcHelper.GetPointOnCurveAtAngle(arc3Parameter.GetCurveParameter(), LineHelper.LineAngle(arc3Parameter.CenterPoint, unitPoint_0));
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
				empty = lineParameter.StartPoint;
				empty2 = lineParameter.EndPoint;
				result = LineHelper.NearestPointOnLineShortExtended(ref empty, ref empty2, ref unitPoint_0, bool_0: false);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
				result = CircleHelper.PointOnCircleAtAngle(circleParameter.CenterPoint, circleParameter.Radius, LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint_0));
				break;
			}
			case CommonEnums.eShape.Arc:
			case CommonEnums.eShape.Arc2:
			{
				ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
				result = ArcHelper.GetPointOnCurveAtAngle(arcParameter.GetCurveParameter(), LineHelper.LineAngle(arcParameter.CenterPoint, unitPoint_0));
				break;
			}
			case CommonEnums.eShape.Ellipse:
			{
				EllipseTool ellipseTool = idrawObject_0 as EllipseTool;
				double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0) - ellipseTool.EllipseParam.Angle;
				result = EllipseHelper.GetPointOnEllipse(ellipseTool, num);
				break;
			}
			}
			return result;
		}
		return UnitPoint.Empty;
	}

	internal static bool smethod_93(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
	{
		if (camshapeTool_0 != null && camshapeTool_1 != null)
		{
			double double_ = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
			double double_2 = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
			if (!double_.EqualsInPrecision4Rounded(double_2))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool smethod_94(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		if (closeShapeTool_0 != null && closeShapeTool_1 != null)
		{
			int num = 0;
			while (true)
			{
				if (num < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count)
				{
					IDrawObject idrawObject_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num];
					if (idrawObject_0 != null && closeShapeTool_1.CloseShapeParam.DrawingObjects.Exists((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool smethod_95(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		if (closeShapeTool_0 != null && closeShapeTool_1 != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
			{
				if (drawingObject != null && !dictionary.ContainsKey(drawingObject.FamilyId))
				{
					dictionary.Add(drawingObject.FamilyId, null);
				}
			}
			int num = 0;
			while (true)
			{
				if (num < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count)
				{
					IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[num];
					if (drawObject != null && dictionary.ContainsKey(drawObject.FamilyId))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static CommonEnums.eShape smethod_96(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return CommonEnums.eShape.IrregularShape;
		}
		return smethod_97(closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList());
	}

	internal static CommonEnums.eShape smethod_97(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return CommonEnums.eShape.IrregularShape;
		}
		list_0 = list_0.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGeneratedObject()).ToList();
		if (list_0 != null && list_0.Any() && list_0.Count <= 4)
		{
			if (list_0.Count == 3)
			{
				if (list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Line))
				{
					return CommonEnums.eShape.IrregularShape;
				}
				bool flag = true;
				List<LineTool> list = list_0.OfType<LineTool>().ToList();
				int num = 0;
				while (true)
				{
					if (num < list.Count)
					{
						int nextIndex = GetNextIndex(num, list.Count);
						LineTool lineTool = list[num];
						LineTool lineTool2 = list[nextIndex];
						if (!IsObjectsConnected(lineTool, lineTool2, bool_0: false, bool_1: true))
						{
							break;
						}
						if (flag)
						{
							flag = lineTool.LineParam.Length.EqualsInPrecision4(lineTool2.LineParam.Length);
						}
						num++;
						continue;
					}
					if (flag)
					{
						return CommonEnums.eShape.EquilateralTriangle;
					}
					return CommonEnums.eShape.Triangle;
				}
				return CommonEnums.eShape.IrregularShape;
			}
			if (list_0.Count == 4)
			{
				if (list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Line))
				{
					return CommonEnums.eShape.IrregularShape;
				}
				bool flag2 = true;
				List<LineTool> list2 = list_0.OfType<LineTool>().ToList();
				int num2 = 0;
				while (true)
				{
					if (num2 < list2.Count)
					{
						int nextIndex2 = GetNextIndex(num2, list2.Count);
						LineTool lineTool3 = list2[num2];
						LineTool lineTool4 = list2[nextIndex2];
						if (IsObjectsConnected(lineTool3, lineTool4, bool_0: false, bool_1: true))
						{
							double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool3, lineTool4, lineTool3.LineParam.EndPoint);
							if (!angleBetweenLines.EqualsInPrecision(90.0, 0.1))
							{
								break;
							}
							if (flag2)
							{
								flag2 = lineTool3.LineParam.Length.EqualsInPrecision4(lineTool4.LineParam.Length);
							}
							num2++;
							continue;
						}
						return CommonEnums.eShape.IrregularShape;
					}
					if (flag2)
					{
						return CommonEnums.eShape.Square;
					}
					return CommonEnums.eShape.Rectangle;
				}
				return CommonEnums.eShape.IrregularShape;
			}
			return CommonEnums.eShape.IrregularShape;
		}
		return CommonEnums.eShape.IrregularShape;
	}

	internal static UnitPoint smethod_98(CommonEnums.eShape eShape_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return UnitPoint.Empty;
		}
		if (!smethod_99(eShape_0))
		{
			return UnitPoint.Empty;
		}
		if (eShape_0 != CommonEnums.eShape.Triangle && eShape_0 != CommonEnums.eShape.EquilateralTriangle)
		{
			return RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list_0));
		}
		LineTool lineTool = list_0[0] as LineTool;
		LineTool lineTool2 = list_0[1] as LineTool;
		LineTool lineTool3 = list_0[2] as LineTool;
		LineTool line = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint), lineTool2.LineParam.EndPoint));
		LineTool line2 = LineTool.GetLine(new LineParameter(LineHelper.LineMidpoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint), lineTool3.LineParam.EndPoint));
		return LineHelper.FindApparentIntersectPoint(line, line2, bool_0: false, bool_1: false);
	}

	internal static bool smethod_99(CommonEnums.eShape eShape_0)
	{
		if (eShape_0 != CommonEnums.eShape.Square && eShape_0 != CommonEnums.eShape.Rectangle && eShape_0 != CommonEnums.eShape.EquilateralTriangle && eShape_0 != CommonEnums.eShape.Triangle)
		{
			return false;
		}
		return true;
	}

	internal static CommonEnums.DrawingObjectCollectionType smethod_100(List<IDrawObject> list_0, bool bool_0 = false)
	{
		if (list_0.IsNullOrEmpty())
		{
			return CommonEnums.DrawingObjectCollectionType.None;
		}
		bool flag = list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line);
		bool flag2 = false;
		flag2 = ((!bool_0) ? list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3 || idrawObject_0.ObjectType == CommonEnums.eShape.Curve) : list_0.Exists((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGeneratedObject() && (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3 || idrawObject_0.ObjectType == CommonEnums.eShape.Curve)));
		if (flag && flag2)
		{
			return CommonEnums.DrawingObjectCollectionType.LinesAndArcs;
		}
		if (flag && !flag2)
		{
			return CommonEnums.DrawingObjectCollectionType.OnlyLines;
		}
		if (!flag && flag2)
		{
			return CommonEnums.DrawingObjectCollectionType.OnlyArcs;
		}
		return CommonEnums.DrawingObjectCollectionType.None;
	}

	internal static bool smethod_101(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = true)
	{
		if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
		{
			List<ArcTool> list = list_0.OfType<ArcTool>().ToList();
			if (list.IsNullOrEmpty())
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					ArcTool arcTool = list[num];
					if (arcTool != null && (!bool_0 || !arcTool.ShapeParam.IsGenerated) && ArcHelper.IsConvexArc(arcTool, closeShapeTool_0))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool smethod_102(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, bool bool_0 = true)
	{
		if (closeShapeTool_0 != null && !list_0.IsNullOrEmpty())
		{
			List<CurveTool> list = list_0.OfType<CurveTool>().ToList();
			if (list.IsNullOrEmpty())
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					CurveTool curveTool = list[num];
					if (curveTool != null && (!bool_0 || !curveTool.ShapeParam.IsGeneratedObject()) && ArcHelper.IsConvexCurve(curveTool, closeShapeTool_0))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static double smethod_103(bool bool_0, IDrawObject idrawObject_0)
	{
		return smethod_104(idrawObject_0.GetPolylinePoints(bool_0).ToList());
	}

	internal static double smethod_104(List<UnitPoint> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count - 1; i++)
		{
			num += PointHelper.Distance(list_0[i], list_0[i + 1]);
		}
		return num;
	}

	internal static bool smethod_105(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1)
	{
		bool result = false;
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
			result = ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, unitPoint_0, double_1);
			break;
		case CommonEnums.eShape.Line:
			result = LineHelper.IsPointInLine(idrawObject_0.ShapeParam as LineParameter, unitPoint_0, double_1);
			break;
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
			result = CircleHelper.IsPointInCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint_0, double_1);
			break;
		}
		case CommonEnums.eShape.Arc:
			result = ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, unitPoint_0, double_1);
			break;
		case CommonEnums.eShape.Ellipse:
			result = EllipseHelper.IsPointOnEllipse(idrawObject_0.ShapeParam as EllipseParameter, unitPoint_0, double_1);
			break;
		case CommonEnums.eShape.PolyLine:
		{
			List<UnitPoint> polylinePoints = (idrawObject_0 as PolyLineTool).PolyLineParam.PolylinePoints;
			for (int j = 0; j < polylinePoints.Count - 1; j++)
			{
				if (result = LineHelper.IsPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_0, double_1))
				{
					break;
				}
			}
			break;
		}
		case CommonEnums.eShape.Polygon:
		{
			List<UnitPoint> polygonPoints = (idrawObject_0 as PolygonTool).PolygonParam.PolygonPoints;
			int num = polygonPoints.Count - 1;
			for (int i = 0; i < num; i++)
			{
				if (result = LineHelper.IsPointInLine(polygonPoints[i], (i == num) ? polygonPoints[0] : polygonPoints[i + 1], unitPoint_0, double_1))
				{
					break;
				}
			}
			break;
		}
		}
		return result;
	}

	public static bool CanArcOrCurveMakeCircle(double double_1, IDrawObject idrawObject_0)
	{
		double double_2 = 0.5;
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
		{
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			double double_3 = Math.Abs(arcParameter.SweepAngle) % 360.0;
			if (!double_3.EqualsInPrecision(360.0, double_2))
			{
				return false;
			}
			return arcParameter.StartPoint.IsConnected(arcParameter.EndPoint, double_1);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc3)
		{
			Arc3Parameter arc3Parameter = idrawObject_0.ShapeParam as Arc3Parameter;
			double double_4 = Math.Abs(arc3Parameter.SweepAngle) % 360.0;
			if (!double_4.EqualsInPrecision(360.0, double_2))
			{
				return false;
			}
			return arc3Parameter.P1.IsConnected(arc3Parameter.P3, double_1);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
			double double_5 = Math.Abs(curveParameter.SweepAngle) % 360.0;
			if (!double_5.EqualsInPrecision(360.0, double_2))
			{
				return false;
			}
			return curveParameter.StartPoint.IsConnected(curveParameter.EndPoint, double_1);
		}
		return false;
	}

	public static bool IsPointInsidePolygon(UnitPoint unitPoint_0, List<UnitPoint> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		bool flag = false;
		int count = list_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			UnitPoint unitPoint = list_0[num];
			UnitPoint unitPoint2 = list_0[index];
			bool flag2 = unitPoint.Y > unitPoint_0.Y != unitPoint2.Y > unitPoint_0.Y;
			bool flag3 = unitPoint_0.X < (unitPoint2.X - unitPoint.X) * (unitPoint_0.Y - unitPoint.Y) / (unitPoint2.Y - unitPoint.Y) + unitPoint.X;
			if (flag2 && flag3)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	internal static Tuple<int, T> smethod_106<T>(T gparam_0, List<T> list_0, Func<T, T, bool> func_182)
	{
		if (gparam_0 != null && !list_0.IsNullOrEmpty())
		{
			int num = 0;
			T val;
			while (true)
			{
				if (num < list_0.Count)
				{
					val = list_0[num];
					if (func_182(gparam_0, val))
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			return Tuple.Create(num, val);
		}
		return null;
	}

	public static List<IDrawObject> ConvertSplinesToPolylines(List<IDrawObject> list_0)
	{
		int count = list_0.Count;
		IDrawObject[] idrawObject_0 = new IDrawObject[count];
		Parallel.For(0, count, (int int_0) =>
		{
			IDrawObject drawObject = list_0[int_0];
			if (drawObject.ObjectType == CommonEnums.eShape.Spline)
			{
				UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
				if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
				{
					List<UnitPoint> list = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
					list.Add(polylinePoints[0]);
					polylinePoints = list.ToArray();
				}
				else
				{
					polylinePoints = polylinePoints.Distinct().ToArray();
				}
				PolyLineTool polyLine = PolyLineTool.GetPolyLine(polylinePoints);
				polyLine.SetProperties(drawObject);
				idrawObject_0[int_0] = polyLine;
			}
			else
			{
				idrawObject_0[int_0] = drawObject;
			}
		});
		return idrawObject_0.ToList();
	}

	public static UnitPoint GetMidPoint(IDrawObject idrawObject_0)
	{
		UnitPoint empty = UnitPoint.Empty;
		switch (idrawObject_0.ObjectType)
		{
		default:
		{
			if (idrawObject_0.ShapeParam.Points.IsNullOrEmpty())
			{
				return UnitPoint.Empty;
			}
			int num = idrawObject_0.ShapeParam.Points.Count() / 2;
			if (num < idrawObject_0.ShapeParam.Points.Count() - 1)
			{
				return idrawObject_0.ShapeParam.Points[num];
			}
			return UnitPoint.Empty;
		}
		case CommonEnums.eShape.Curve:
			return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
		case CommonEnums.eShape.Line:
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			return LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		}
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParam = (idrawObject_0 as CircleTool).CircleParam;
			return HitUtil.LineEndpointFloating(circleParam.CenterPoint, 0.0, circleParam.Radius, bool_0: false);
		}
		case CommonEnums.eShape.Arc:
			return (idrawObject_0 as ArcTool).ArcParam.ArcCenter;
		}
	}

	public static IDrawObject GetDrawingObjectToMeasure(UnitPoint unitPoint_0, List<IDrawObject> list_0)
	{
		foreach (IDrawObject item in list_0)
		{
			if (smethod_105(item, unitPoint_0, 4.0))
			{
				return item;
			}
		}
		return null;
	}

	public static IDrawObject GetChildDrawingObject(UnitPoint unitPoint_0, IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return null;
		}
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.JoinTool:
		{
			IDrawObject drawObject2 = smethod_107(unitPoint_0, (idrawObject_0 as JoinTool).JointToolParameter.DrawingObjects);
			if (drawObject2 != null)
			{
				switch (drawObject2.ObjectType)
				{
				case CommonEnums.eShape.Rectangle:
				case CommonEnums.eShape.PolyLine:
				case CommonEnums.eShape.Polygon:
				case CommonEnums.eShape.CAMShape:
				case CommonEnums.eShape.JoinTool:
					return GetChildDrawingObject(unitPoint_0, drawObject2);
				}
			}
			return drawObject2;
		}
		case CommonEnums.eShape.CAMShape:
		{
			CAMShapeTool cAMShapeTool = idrawObject_0 as CAMShapeTool;
			IDrawObject drawObject = smethod_108(unitPoint_0, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
			if (drawObject != null)
			{
				return drawObject;
			}
			List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
			int num = 0;
			while (true)
			{
				if (num < closedShapeInnerObjects.Count)
				{
					CloseShapeTool closeShapeTool_ = closedShapeInnerObjects[num];
					drawObject = smethod_108(unitPoint_0, closeShapeTool_);
					if (drawObject != null)
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			return drawObject;
		}
		default:
			return null;
		case CommonEnums.eShape.Rectangle:
		case CommonEnums.eShape.PolyLine:
		case CommonEnums.eShape.Polygon:
		{
			List<IDrawObject> lines = PolyLineTool.GetLines(idrawObject_0.GetPolylinePoints(isAllPoints: true));
			if (lines.IsNullOrEmpty())
			{
				return null;
			}
			foreach (IDrawObject item in lines)
			{
				if (smethod_105(item, unitPoint_0, 4.0))
				{
					return item;
				}
			}
			return null;
		}
		}
	}

	private static IDrawObject smethod_107(UnitPoint unitPoint_0, List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		int num = 0;
		IDrawObject drawObject;
		while (true)
		{
			if (num < list_0.Count)
			{
				drawObject = list_0[num];
				if (smethod_105(drawObject, unitPoint_0, 4.0))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return drawObject;
	}

	private static IDrawObject smethod_108(UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		IDrawObject drawObject = smethod_109(unitPoint_0, closeShapeTool_0);
		if (drawObject != null)
		{
			return drawObject;
		}
		drawObject = smethod_109(unitPoint_0, closeShapeTool_0.TopBevelCloseShape);
		if (drawObject != null)
		{
			return drawObject;
		}
		drawObject = smethod_109(unitPoint_0, closeShapeTool_0.BottomBevelCloseShape);
		if (drawObject != null)
		{
			return drawObject;
		}
		return null;
	}

	private static IDrawObject smethod_109(UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null)
		{
			return null;
		}
		return smethod_107(unitPoint_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	internal static bool smethod_110(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return false;
		}
		list_0 = list_0.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGeneratedObject()).ToList();
		if (list_0 != null && list_0.Any())
		{
			if (list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Line))
			{
				return false;
			}
			List<LineTool> list = list_0.OfType<LineTool>().ToList();
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					int nextIndex = GetNextIndex(num, list.Count);
					LineTool lineTool = list[num];
					LineTool lineTool2 = list[nextIndex];
					if (!IsObjectsConnected(lineTool, lineTool2, bool_0: false, bool_1: true) || !lineTool.LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.1))
					{
						double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, lineTool2, lineTool.LineParam.EndPoint);
						if (!angleBetweenLines.EqualsInPrecision(90.0, 0.1))
						{
							break;
						}
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_111(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_112(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_113(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_114(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_115(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_116(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static void smethod_117(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static bool smethod_118(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static void smethod_119(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static UnitPoint[] smethod_120(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetPolyLinePointsForDirection();
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_121(UnitPoint unitPoint_0)
	{
		return new System.Windows.Point(unitPoint_0.Point.X, unitPoint_0.Point.Y);
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_122(UnitPoint unitPoint_0)
	{
		return new System.Windows.Point(unitPoint_0.Point.X, unitPoint_0.Point.Y);
	}

	[CompilerGenerated]
	private static bool smethod_123(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.IsLastCut;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_124(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static bool smethod_125(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_126(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_127(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_128(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_129(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_130(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_131(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_132(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_133(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_134(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_135(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_136(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_137(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_138(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_139(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_140(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_141(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_142(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_143(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_144(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_145(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_146(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_147(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_148(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_149(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_150(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_151(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_152(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_153(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_154(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_155(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_156(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_157(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_158(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_159(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_160(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_161(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_162(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_163(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_164(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_165(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_166(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_167(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_168(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_169(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_170(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_171(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_172(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_173(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_174(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_175(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_176(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_177(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_178(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_179(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_180(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_181(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_182(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_183(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_184(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_185(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_186(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_187(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_188(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_189(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_190(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_191(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_192(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_193(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_194(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_195(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_196(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_197(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_198(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_199(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_200(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_201(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_202(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_203(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_204(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_205(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_206(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_207(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_208(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_209(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_210(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_211(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_212(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_213(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_214(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_215(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_216(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_217(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_218(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_219(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_220(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_221(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_222(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_223(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_224(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_225(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_226(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_227(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_228(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_229(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_230(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_231(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_232(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_233(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_234(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_235(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_236(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_237(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_238(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_239(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_240(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_241(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_242(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_243(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_244(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_245(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_246(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_247(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_248(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_249(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_250(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_251(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_252(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_253(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_254(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_255(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_256(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_257(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_258(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_259(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_260(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_261(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_262(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_263(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_264(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_265(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ToolPathColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_266(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_267(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadInColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_268(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_269(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.LeadOutColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_270(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_271(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_272(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_273(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.PiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_274(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_275(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item2 == CommonEnums.eDrawingColorType.ZeroPiercingHoleColor;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_276(Tuple<IDrawObject, CommonEnums.eDrawingColorType> tuple_0)
	{
		return tuple_0.Item1;
	}

	[CompilerGenerated]
	private static bool smethod_277(IDrawObject idrawObject_0)
	{
		return idrawObject_0 == null;
	}

	[CompilerGenerated]
	private static bool smethod_278(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Bevel != null;
	}

	[CompilerGenerated]
	private static bool smethod_279(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Bevel != null;
	}

	[CompilerGenerated]
	private static bool smethod_280(IDrawObject idrawObject_0)
	{
		return idrawObject_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal;
	}

	[CompilerGenerated]
	private static void smethod_281(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_282(IDrawObject idrawObject_0)
	{
		return Utils.CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_283(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_284(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_285(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_286(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Insert;
	}

	[CompilerGenerated]
	private static bool smethod_287(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.MText;
	}

	[CompilerGenerated]
	private static bool smethod_288(PointOfShape pointOfShape_0)
	{
		return pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_289(PointOfShape pointOfShape_0)
	{
		return pointOfShape_0.PointOfObject;
	}

	[CompilerGenerated]
	private static bool smethod_290(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_291(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_292(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_293(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Insert;
	}

	[CompilerGenerated]
	private static bool smethod_294(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.MText;
	}

	[CompilerGenerated]
	private static bool smethod_295(PointOfShape pointOfShape_0)
	{
		return pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_296(PointOfShape pointOfShape_0)
	{
		return pointOfShape_0.PointOfObject;
	}

	[CompilerGenerated]
	private static int smethod_297(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectIndex;
	}

	[CompilerGenerated]
	private static bool smethod_298(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			return list_0.Count == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_299(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			return list_0.Count == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_300(List<IDrawObject> list_0)
	{
		if (list_0 != null)
		{
			return list_0.Count == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_301(IDrawObject idrawObject_0)
	{
		return !idrawObject_0.ShapeParam.IsGeneratedObject();
	}

	[CompilerGenerated]
	private static bool smethod_302(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_303(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_304(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_305(IDrawObject idrawObject_0)
	{
		if (!idrawObject_0.ShapeParam.IsGeneratedObject())
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3)
			{
				return idrawObject_0.ObjectType == CommonEnums.eShape.Curve;
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_306(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Curve;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_307(IDrawObject idrawObject_0)
	{
		return !idrawObject_0.ShapeParam.IsGeneratedObject();
	}

	[CompilerGenerated]
	private static bool smethod_308(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Line;
	}
}
