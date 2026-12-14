using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using AvMedia = Avalonia.Media;

namespace SteelsCAM.CadCam;

[Serializable]
public partial class CAMShapeTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1388
	{
		public int int_0;

		public CAMShapeTool camshapeTool_0;

		public void method_0()
		{
			int_0 = camshapeTool_0._transformGroup.Children.Count;
		}
	}

	[CompilerGenerated]
	private sealed class Class1389
	{
		public CAMShapeTool camshapeTool_0;

		public System.Windows.Media.Geometry geometry_0;

		public void method_0()
		{
			camshapeTool_0._closeShapesGeometry = geometry_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1390
	{
		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.Move(unitPoint_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1391
	{
		private sealed class Class1392
		{
			public Class1391 class1391_0;

			public IDrawObject idrawObject_0;

			public bool method_0(ArcTool arcTool_0)
			{
				return arcTool_0.Id.Equals(idrawObject_0.Id);
			}
		}

		public List<ArcTool> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Any((ArcTool arcTool_0) => arcTool_0.Id.Equals(idrawObject_0.Id));
		}
	}

	[CompilerGenerated]
	private sealed class Class1393
	{
		private sealed class Class1394
		{
			public Class1393 class1393_0;

			public IDrawObject idrawObject_0;

			public bool method_0(CurveTool curveTool_0)
			{
				return curveTool_0.Id.Equals(idrawObject_0.Id);
			}
		}

		public List<CurveTool> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Any((CurveTool curveTool_0) => curveTool_0.Id.Equals(idrawObject_0.Id));
		}
	}

	[CompilerGenerated]
	private sealed class Class1395
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1396
	{
		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public void method_0()
		{
			camshapeTool_0.CloseShapesGeometry = ((camshapeTool_1._closeShapesGeometry == null) ? null : camshapeTool_1._closeShapesGeometry.Clone());
		}

		public void method_1()
		{
			camshapeTool_0.MarkingShapesGeometry = ((camshapeTool_1.MarkingShapesGeometry == null) ? null : camshapeTool_1.MarkingShapesGeometry.Clone());
		}

		public void method_2()
		{
			camshapeTool_0.OpenShapesGeometry = ((camshapeTool_1.OpenShapesGeometry == null) ? null : camshapeTool_1.OpenShapesGeometry.Clone());
		}

		public void method_3()
		{
			camshapeTool_0.CommonCutObjectsGeometry = ((camshapeTool_1.CommonCutObjectsGeometry == null) ? null : camshapeTool_1.CommonCutObjectsGeometry.Clone());
		}
	}

	[CompilerGenerated]
	private sealed class Class1399
	{
		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}
	}

	[CompilerGenerated]
	private static class Class1400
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
	}

	[CompilerGenerated]
	private sealed class Class1401
	{
		public CAMShapeTool camshapeTool_0;

		public ToolPath toolPath_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			camshapeTool_0.method_29(BevelCuttingType.Side, toolPath_0, closeShapeTool_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			camshapeTool_0.method_27(BevelCuttingType.Top, toolPath_0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, CommonEnums.eDrawingColorType.TopBevelColor);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			camshapeTool_0.method_27(BevelCuttingType.Bottom, toolPath_0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, CommonEnums.eDrawingColorType.BottomBevelColor);
		}
	}

	[CompilerGenerated]
	private sealed class Class1402
	{
		public CAMShapeTool camshapeTool_0;

		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			camshapeTool_0.method_28(idrawObject_0, eDrawingColorType_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1403
	{
		public CAMShapeTool camshapeTool_0;

		public ToolPath toolPath_0;

		public bool bool_0;

		public bool bool_1;

		public bool bool_2;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			camshapeTool_0.method_31(toolPath_0, closeShapeTool_0, bool_0, bool_1, bool_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1404
	{
		public ICanvas icanvas_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.QuickDrawShape(icanvas_0);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, icanvas_0);
		}

		public void method_2(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, icanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1405
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return !closeShapeTool_0.IsPointInside(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1406
	{
		public UnitPoint unitPoint_0;

		public ICanvas icanvas_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1407
	{
		public UnitPoint unitPoint_0;

		public ICanvas icanvas_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}

		public bool method_2(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}

		public bool method_3(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1408
	{
		public StreamWriter streamWriter_0;

		public bool bool_0;

		public BevelCuttingType bevelCuttingType_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.GetGCodeEntity(streamWriter_0, bool_0, bevelCuttingType_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1409
	{
		public List<UnitPoint> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(closeShapeTool_0.GetPolylinePoints(isAllPoints: false));
		}
	}

	[CompilerGenerated]
	private sealed class Class1410
	{
		public List<UnitPoint> list_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(closeShapeTool_0.GetPolyLinePointsForDirection());
		}
	}

	[CompilerGenerated]
	private sealed class Class1411
	{
		public double double_0;

		public int int_0;

		public List<CloseShapeTool> list_0;

		public CloseShapeTool[] closeShapeTool_0;

		public CAMShapeTool camshapeTool_0;

		public double double_1;

		public bool bool_0;

		public void method_0(int int_1)
		{
			CloseShapeTool closeShapeTool = list_0[int_1];
			SteelsCAM.DrawingGeometry.RectangleF boundingBox = closeShapeTool.BoundingBox;
			if (!boundingBox.Height.LessOrEqualsInPrecision(double_0, 0.001) && !boundingBox.Width.LessOrEqualsInPrecision(double_0, 0.001))
			{
				if (camshapeTool_0.Data == null && int_0 > 1 && closeShapeTool.IsOuterShape)
				{
					closeShapeTool.IsOuterShape = true;
				}
				else
				{
					closeShapeTool.IsOuterShape = false;
				}
				CloseShapeTool closeShapeTool2 = closeShapeTool.Offset(double_1, bool_0);
				if (closeShapeTool2 != null)
				{
					closeShapeTool_0[int_1] = closeShapeTool2;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1412
	{
		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public void method_0()
		{
			camshapeTool_0.CloseShapesGeometry = camshapeTool_1.CloseShapesGeometry.Clone();
		}

		public void method_1()
		{
			camshapeTool_0.MarkingShapesGeometry = camshapeTool_1.MarkingShapesGeometry.Clone();
		}

		public void method_2()
		{
			camshapeTool_0.OpenShapesGeometry = camshapeTool_1.OpenShapesGeometry.Clone();
		}

		public void method_3()
		{
			camshapeTool_0.CommonCutObjectsGeometry = camshapeTool_1.CommonCutObjectsGeometry.Clone();
		}
	}

	[CompilerGenerated]
	private sealed class Class1413
	{
		public List<LXDEntity> list_0;

		public UnitPoint unitPoint_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			closeShapeTool_0.GetLXDEntity(list_0, unitPoint_0);
		}
	}

	private readonly object _geomSyncLock = new object();

	[NonSerialized]
	private System.Windows.Media.Geometry _closeShapesGeometry;

	[NonSerialized]
	private System.Windows.Media.Geometry _markingShapesGeometry;

	[NonSerialized]
	private System.Windows.Media.Geometry _openShapesGeometry;

	[NonSerialized]
	private System.Windows.Media.Geometry _commonCutObjsGeometry;

	[NonSerialized]
	private TransformGroup _transformGroup = new TransformGroup();

	[NonSerialized]
	private List<StreamGeometry> mOuterFrames;

	[NonSerialized]
	private System.Windows.Media.Geometry mTopCloseShapeGeometry;

	[NonSerialized]
	private List<System.Windows.Media.Brush> mBrushesToUse;

	[NonSerialized]
	private System.Windows.Media.Brush mInnerGradientBrush;

	[NonSerialized]
	private System.Windows.Media.Brush mInnerGradientBrush2;

	[NonSerialized]
	private System.Windows.Media.Brush mBaseBrush;

	[NonSerialized]
	private System.Windows.Media.Brush mTopBrush;

	[NonSerialized]
	private List<StreamGeometry> mInnerSingleGeometry;

	[NonSerialized]
	private AvMedia.Geometry overlayOutline;

	[NonSerialized]
	private AvMedia.Geometry overlayMarking;

	[NonSerialized]
	private AvMedia.Geometry overlayOpen;

	[NonSerialized]
	private AvMedia.Geometry overlayCommonCut;

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.CAMShape;

	public override int MaxDrawingPoints => -1;

	public SteelsCAM.DrawingGeometry.RectangleF CurrentLocation => CAMShapeParam.ClosedShapeOuterLayer.CurrentLocation;

	public string DrawingFillColor
	{
		get
		{
			return _DrawingFillColor;
		}
		set
		{
			_DrawingFillColor = value;
		}
	}

	public System.Windows.Media.Geometry CloseShapesGeometry
	{
		get
		{
			lock (_geomSyncLock)
			{
				if (_closeShapesGeometry != null && _markingShapesGeometry != null && _openShapesGeometry != null && _commonCutObjsGeometry != null)
				{
					int int_0 = 0;
					_transformGroup.Dispatcher.EnsureUIThread(() =>
					{
						int_0 = _transformGroup.Children.Count;
					});
					if (_transformGroup == null || int_0 != 2)
					{
						_transformGroup = new TransformGroup();
						_transformGroup.Children.Add(new TranslateTransform());
						_transformGroup.Children.Add(new ScaleTransform());
						_closeShapesGeometry.Transform = TransformGroup;
						_markingShapesGeometry.Transform = TransformGroup;
						_openShapesGeometry.Transform = TransformGroup;
						_commonCutObjsGeometry.Transform = TransformGroup;
					}
					if (!DrawingOffset.IsZero)
					{
						System.Windows.Point drawingPoint = DrawingOffset.DrawingPoint;
						_transformGroup.Children[0] = new TranslateTransform(drawingPoint.X, drawingPoint.Y);
					}
				}
				else
				{
					_closeShapesGeometry = ShapeHelper.GetCAMShapeGeometry(this, out _markingShapesGeometry, out _openShapesGeometry, out _commonCutObjsGeometry);
					_transformGroup = new TransformGroup();
					TransformGroup.Children.Add(new TranslateTransform());
					_transformGroup.Children.Add(new ScaleTransform());
					if (_closeShapesGeometry != null)
					{
						_closeShapesGeometry.Transform = TransformGroup;
						_markingShapesGeometry.Transform = TransformGroup;
						_openShapesGeometry.Transform = TransformGroup;
						_commonCutObjsGeometry.Transform = TransformGroup;
					}
				}
				return _closeShapesGeometry;
			}
		}
		set
		{
			System.Windows.Application.Current.Dispatcher.EnsureUIThread(() =>
			{
				_closeShapesGeometry = value;
			});
		}
	}

	public System.Windows.Media.Geometry MarkingShapesGeometry
	{
		get
		{
			return _markingShapesGeometry;
		}
		set
		{
			_markingShapesGeometry = value;
		}
	}

	public System.Windows.Media.Geometry OpenShapesGeometry
	{
		get
		{
			return _openShapesGeometry;
		}
		set
		{
			_openShapesGeometry = value;
		}
	}

	public System.Windows.Media.Geometry CommonCutObjectsGeometry
	{
		get
		{
			return _commonCutObjsGeometry;
		}
		set
		{
			_commonCutObjsGeometry = value;
		}
	}

	private TransformGroup TransformGroup
	{
		get
		{
			return _transformGroup;
		}
		set
		{
			_transformGroup = value;
		}
	}

	public UnitPoint DrawingOffset
	{
		get
		{
			return _drawingOffset;
		}
		set
		{
			_drawingOffset = value;
		}
	}

	public UnitPoint GeometryOffset
	{
		get
		{
			return CAMShapeParam.ClosedShapeOuterLayer.GeometryOffset;
		}
		set
		{
			CAMShapeParam.ClosedShapeOuterLayer.GeometryOffset = value;
		}
	}

	public UnitPoint BoundingBoxCenter => RectangleHelper.RectangleCenterPoint(CurrentLocation);

	public SteelsCAM.DrawingGeometry.RectangleF BoundingBox
	{
		get
		{
			return CAMShapeParam.ClosedShapeOuterLayer.BoundingBox;
		}
		set
		{
			CAMShapeParam.ClosedShapeOuterLayer.BoundingBox = value;
		}
	}

	public UnitPoint CenterOfGravityPoint
	{
		get
		{
			return CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
		}
		set
		{
			CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint = value;
		}
	}

	public double BoundingArea
	{
		get
		{
			return CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
		}
		set
		{
			CAMShapeParam.ClosedShapeOuterLayer.BoundingArea = value;
		}
	}

	public UnitPoint DistanceOffset
	{
		get
		{
			return CAMShapeParam.ClosedShapeOuterLayer.DistanceOffset;
		}
		set
		{
			CAMShapeParam.ClosedShapeOuterLayer.DistanceOffset = value;
		}
	}

	public int Rotation
	{
		get
		{
			return mRotation;
		}
		set
		{
			mRotation = value;
		}
	}

	public double RotationAngle
	{
		get
		{
			return _rotationAngle % 360.0;
		}
		set
		{
			_rotationAngle = value;
		}
	}

	public double RotationAngleAdjusted
	{
		get
		{
			return _RotationAngleAdjusted % 360.0;
		}
		set
		{
			_RotationAngleAdjusted = value;
		}
	}

	public bool HasHoles => CAMShapeParam.ClosedShapeInnerObjects.Count > 0;

	public int ShapeIndex
	{
		get
		{
			return mShapeIndex;
		}
		set
		{
			mShapeIndex = value;
		}
	}

	public int HoleIndex
	{
		get
		{
			return mHoleIndex;
		}
		set
		{
			mHoleIndex = value;
		}
	}

	public int IDIndex
	{
		get
		{
			return mIDIndex;
		}
		set
		{
			mIDIndex = value;
		}
	}

	public string UniqueID
	{
		get
		{
			return mUniqueID;
		}
		set
		{
			mUniqueID = value;
		}
	}

	public int GroupId
	{
		get
		{
			return mGroupId;
		}
		set
		{
			mGroupId = value;
		}
	}

	public int CommoncutGroupId
	{
		get
		{
			return mCommoncutGroupId;
		}
		set
		{
			mCommoncutGroupId = value;
		}
	}

	public void UpdateMeasurements()
	{
		Update();
	}

	public void UpdateLocation()
	{
		CAMShapeParam.ClosedShapeOuterLayer.UpdateLocation();
	}

	public void UpdateShapeLocation()
	{
		CAMShapeParam.ClosedShapeOuterLayer.UpdateShapeLocation();
	}

	public void UpdateMeasurementsAndLocation()
	{
		Update();
	}

	private void Update()
	{
		lock (_geomSyncLock)
		{
			InvalidateOverlayGeometry();
			CloseShapesGeometry = null;
			isDirty = true;
			CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
			Parallel.ForEach(CAMShapeParam.ClosedShapeInnerObjects, (CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.UpdateMeasurementsAndLocation();
			});
			Parallel.ForEach(CAMShapeParam.MarkingShapes, (CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.UpdateMeasurementsAndLocation();
			});
			Parallel.ForEach(CAMShapeParam.OpenShapes, (CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.UpdateMeasurementsAndLocation();
			});
			Parallel.ForEach(CAMShapeParam.CommonCutObjects, (IDrawObject idrawObject_0) =>
			{
				idrawObject_0.ShapeParam.AddOffset(GeometryOffset);
			});
			if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
			{
				CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.UpdateMeasurementsAndLocation();
			}
			if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
			}
			foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
			{
				if (closedShapeInnerObject.TopBevelCloseShape != null)
				{
					closedShapeInnerObject.TopBevelCloseShape.UpdateMeasurementsAndLocation();
				}
				if (closedShapeInnerObject.BottomBevelCloseShape != null)
				{
					closedShapeInnerObject.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
				}
			}
			if (!CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				CAMShapeParam.ConnectionDataContainer.AddOffset(DrawingOffset);
			}
			_drawingOffset.X = 0.0;
			_drawingOffset.Y = 0.0;
			InvalidateOverlayGeometry();
			CloseShapesGeometry = null;
			isDirty = true;
		}
	}


	public void MoveShape(UnitPoint unitPoint_0)
	{
		if (unitPoint_0.X != 0.0 || unitPoint_0.Y != 0.0)
		{
			DrawingOffset += unitPoint_0;
			CAMShapeParam.ClosedShapeOuterLayer.MoveShape(unitPoint_0);
			for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
			{
				CAMShapeParam.ClosedShapeInnerObjects[i].MoveShape(unitPoint_0);
			}
			for (int j = 0; j < CAMShapeParam.MarkingShapes.Count; j++)
			{
				CAMShapeParam.MarkingShapes[j].MoveShape(unitPoint_0);
			}
			for (int k = 0; k < CAMShapeParam.OpenShapes.Count; k++)
			{
				CAMShapeParam.OpenShapes[k].MoveShape(unitPoint_0);
			}
			for (int l = 0; l < CAMShapeParam.CommonCutObjects.Count; l++)
			{
				CAMShapeParam.CommonCutObjects[l].Move(unitPoint_0);
			}
		}
	}

	public void MoveShape(SteelsCAM.DrawingGeometry.PointF pointF_0)
	{
		UnitPoint unitPoint = new UnitPoint(BoundingBox.Location) - GeometryOffset;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(new SteelsCAM.DrawingGeometry.PointF(unitPoint.XWhole, unitPoint.YWhole), BoundingBox.Size);
		if (rectangleF.Location.X != pointF_0.X || rectangleF.Location.Y != pointF_0.Y)
		{
			UnitPoint unitPoint_ = new UnitPoint(0.0 - rectangleF.Location.X + pointF_0.X, 0.0 - rectangleF.Location.Y + pointF_0.Y);
			MoveShape(unitPoint_);
		}
	}

	public void MoveShape(SteelsCAM.DrawingGeometry.PointF pointF_0, SteelsCAM.DrawingGeometry.RectangleF rectangleF_0)
	{
		if (rectangleF_0.Location.X != pointF_0.X || rectangleF_0.Location.Y != pointF_0.Y)
		{
			UnitPoint offSet = new UnitPoint(0.0 - rectangleF_0.Location.X, 0.0 - rectangleF_0.Location.Y);
			offSet += new UnitPoint(pointF_0.X, pointF_0.Y);
			Move(offSet);
		}
	}

	public void MoveShape(SteelsCAM.DrawingGeometry.PointF pointF_0, RectangleLight rectangleLight_0)
	{
		if (rectangleLight_0.Left != pointF_0.X || rectangleLight_0.Top != pointF_0.Y)
		{
			UnitPoint unitPoint_ = new UnitPoint(0.0 - rectangleLight_0.Left, 0.0 - rectangleLight_0.Top);
			unitPoint_ += new UnitPoint(pointF_0.X, pointF_0.Y);
			MoveShape(unitPoint_);
		}
	}

	public CAMShapeTool()
	{
	}

	public CAMShapeTool(List<IDrawObject> list_0, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
		: this(CloseShapeTool.GetClosedShapes(list_0), MarkingHelper.GetMarkingShapes(list_0), OpenShapeHelper.GetOpenShapes(list_0), null, bool_0, camshapeToolOptions_0)
	{
	}

	public CAMShapeTool(List<IDrawObject> list_0, double double_0, bool bool_0 = false)
		: this(bool_0, double_0, list_0)
	{
	}

	private CAMShapeTool(bool bool_0, double double_0, List<IDrawObject> list_0, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		list_0.FilterShapes(out var list_1, out var list_2, out var list_3);
		method_0(double_0, list_1, list_2, list_3, null, bool_0, camshapeToolOptions_0);
	}

	public CAMShapeTool(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		smethod_0(list_0);
		method_1(list_0, ienumerable_0, ienumerable_1, ienumerable_2, bool_0, camshapeToolOptions_0);
	}

	private static void smethod_0(List<CloseShapeTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		try
		{
			foreach (CloseShapeTool item in list_0)
			{
				List<IDrawObject> list = item.CloseShapeParam.DrawingObjects.CloneWithSameId();
				if (list.Count != 2)
				{
					continue;
				}
				if (list.Any((IDrawObject idrawObject_0) => idrawObject_0 is ArcTool))
				{
					List<ArcTool> list_1 = list.Where((IDrawObject idrawObject_0) => idrawObject_0 is ArcTool).OfType<ArcTool>().ToList();
					List<IDrawObject> list2 = new List<IDrawObject>();
					foreach (ArcTool item2 in list_1)
					{
						List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(item2);
						if (!list3.IsNullOrEmpty())
						{
							list2.AddRange(list3);
						}
					}
					if (!list2.IsNullOrEmpty())
					{
						item.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_1.Any((ArcTool arcTool_0) => arcTool_0.Id.Equals(idrawObject_0.Id)));
						item.CloseShapeParam.DrawingObjects.AddRange(list2);
					}
				}
				if (!list.Any((IDrawObject idrawObject_0) => idrawObject_0 is CurveTool))
				{
					continue;
				}
				List<CurveTool> list_2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0 is CurveTool).OfType<CurveTool>().ToList();
				List<IDrawObject> list4 = new List<IDrawObject>();
				foreach (CurveTool item3 in list_2)
				{
					List<CurveTool> list5 = ArcHelper.BreakCurveAtBisectionalAngle(item3);
					if (!list5.IsNullOrEmpty())
					{
						list4.AddRange(list5);
					}
				}
				if (list4.IsNullOrEmpty())
				{
					continue;
				}
				item.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_2.Any((CurveTool curveTool_0) => curveTool_0.Id.Equals(idrawObject_0.Id)));
				item.CloseShapeParam.DrawingObjects.AddRange(list4);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_0(double double_0, List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2, List<IDrawObject> list_3 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		CloseShapeHelperV7 closeShapeHelperV = new CloseShapeHelperV7();
		List<CloseShapeTool> markingCloseShapes = MarkingHelper.GetMarkingCloseShapes(list_1);
		List<CloseShapeTool> openCloseShapes = OpenShapeHelper.GetOpenCloseShapes(list_2);
		List<CloseShapeTool> list_4 = (double.IsNaN(double_0) ? closeShapeHelperV.GetCloseShapes(list_0) : closeShapeHelperV.GetCloseShapes(double_0, list_0));
		method_1(list_4, markingCloseShapes, openCloseShapes, list_3, bool_0, camshapeToolOptions_0);
	}

	private void method_1(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		if (list_0.IsNullOrEmpty())
		{
			CAMShapeParam.ClosedShapeOuterLayer = null;
			return;
		}
		try
		{
			int num = 0;
			Utils.CheckInsterSectionAndSetParentQuick(list_0, camshapeToolOptions_0);
			foreach (CloseShapeTool item in list_0)
			{
				if (item.mlstParentObjects.Count > 0)
				{
					if (item.mlstParentObjects.Count > 1)
					{
						CAMShapeParam.ClosedShapeOuterLayer = null;
						if (!bool_0)
						{
							CAMShapeParam.ClosedShapeInnerObjects.Clear();
							CAMShapeParam.CommonCutObjects.Clear();
						}
						return;
					}
					item.IsOuterShape = false;
					CAMShapeParam.ClosedShapeInnerObjects.Add(item);
				}
				else if (item.mlstParentObjects.Count == 0)
				{
					CAMShapeParam.ClosedShapeOuterLayer = item;
					num++;
				}
			}
			if (num > 1)
			{
				CAMShapeParam.ClosedShapeOuterLayer = null;
				return;
			}
			if (!ienumerable_0.IsNullOrEmpty())
			{
				method_2(ienumerable_0);
				CAMShapeParam.MarkingShapes.AddRange(ienumerable_0);
			}
			if (!ienumerable_1.IsNullOrEmpty())
			{
				method_2(ienumerable_1);
				CAMShapeParam.OpenShapes.AddRange(ienumerable_1);
			}
			if (!ienumerable_2.IsNullOrEmpty())
			{
				CAMShapeParam.CommonCutObjects.AddRange(ienumerable_2);
			}
			ShowNodePoint = false;
			UniqueID = IDrawObject.GenerateNewID("CAM");
		}
		catch
		{
			CAMShapeParam.ClosedShapeOuterLayer = null;
		}
	}

	private void method_2(IEnumerable<CloseShapeTool> ienumerable_0)
	{
		foreach (CloseShapeTool item in ienumerable_0)
		{
			method_3(item);
		}
	}

	private void method_3(CloseShapeTool closeShapeTool_0)
	{
		for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Point)
			{
				closeShapeTool_0.CloseShapeParam.DrawingObjects[i] = (drawObject as PointTool).GetIDrawForCAM();
			}
		}
	}

	public static CAMShapeTool New_Backup(string string_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0)
	{
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		cAMShapeTool.Id = string_0;
		CAMShapeTool cAMShapeTool2 = cAMShapeTool;
		cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
		cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects = list_0;
		return cAMShapeTool2;
	}

	public static CAMShapeTool New(string string_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, List<CloseShapeTool> list_2, List<IDrawObject> list_3 = null)
	{
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		cAMShapeTool.Id = string_0;
		CAMShapeTool cAMShapeTool2 = cAMShapeTool;
		cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0.Clone() as CloseShapeTool;
		cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects = list_0.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool).ToList();
		cAMShapeTool2.CAMShapeParam.MarkingShapes.AddRange(list_1.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool));
		cAMShapeTool2.CAMShapeParam.OpenShapes.AddRange(list_2.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool));
		if (list_3 != null)
		{
			cAMShapeTool2.CAMShapeParam.CommonCutObjects.AddRange(list_3.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()));
		}
		return cAMShapeTool2;
	}

	public static CAMShapeTool NewRotation(CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0, int int_0)
	{
		CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
		cAMShapeTool.Id = camshapeTool_0.Id;
		cAMShapeTool.Rotation = int_0;
		cAMShapeTool.RotateShape(double_0, unitPoint_0);
		return cAMShapeTool;
	}

	public static CAMShapeTool CreateCAMShape(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		try
		{
			CAMShapeTool cAMShapeTool = new CAMShapeTool(list_0, ienumerable_0, ienumerable_1, ienumerable_2);
			if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				return cAMShapeTool;
			}
			return null;
		}
		catch
		{
		}
		return null;
	}

	public static CAMShapeTool CreateCAMShapeV2(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null)
	{
		return CreateCAMShape(list_0, ienumerable_0, ienumerable_1, ienumerable_2);
	}

	public static CAMShapeTool CreateCAMShape(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		try
		{
			CAMShapeTool cAMShapeTool = new CAMShapeTool(list_0);
			if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				return cAMShapeTool;
			}
			return null;
		}
		catch
		{
		}
		return null;
	}

	public static CAMShapeTool CreateCAMShape(CloseShapeTool closeShapeTool_0)
	{
		return CreateCAMShape(closeShapeTool_0.CloseShapeParam.DrawingObjects);
	}

	public static CAMShapeTool CreateDirectCAMShape(CloseShapeTool closeShapeTool_0)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(closeShapeTool_0);
		return new CAMShapeTool(list, null, null);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		CAMShapeParam.ClosedShapeOuterLayer.RotateShape(degree, referencePoint);
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.RotateShape(degree, referencePoint);
		});
		CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.RotateShape(degree, referencePoint);
		});
		CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.RotateShape(degree, referencePoint);
		});
		CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(degree, referencePoint);
		});
		if (!CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			CAMShapeParam.ConnectionDataContainer.Rotate(degree, referencePoint);
		}
		if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
		{
			CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.RotateShape(degree, referencePoint);
		}
		if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
		{
			CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.RotateShape(degree, referencePoint);
		}
		foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
		{
			if (closedShapeInnerObject.TopBevelCloseShape != null)
			{
				closedShapeInnerObject.TopBevelCloseShape.RotateShape(degree, referencePoint);
			}
			if (closedShapeInnerObject.BottomBevelCloseShape != null)
			{
				closedShapeInnerObject.BottomBevelCloseShape.RotateShape(degree, referencePoint);
			}
		}
		RotationAngle += degree;
		ResetDrawingGeometry();
	}

	protected override IDrawObject CloneMembers()
	{
		CAMShapeTool camshapeTool_0 = new CAMShapeTool();
		camshapeTool_0.ShapeParam = ShapeParam.CloneParameter();
		if (_closeShapesGeometry == null)
		{
			camshapeTool_0.CloseShapesGeometry = null;
		}
		else
		{
			_closeShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.CloseShapesGeometry = ((_closeShapesGeometry == null) ? null : _closeShapesGeometry.Clone());
			});
		}
		if (MarkingShapesGeometry == null)
		{
			camshapeTool_0.MarkingShapesGeometry = null;
		}
		else
		{
			MarkingShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.MarkingShapesGeometry = ((MarkingShapesGeometry == null) ? null : MarkingShapesGeometry.Clone());
			});
		}
		if (OpenShapesGeometry == null)
		{
			camshapeTool_0.OpenShapesGeometry = null;
		}
		else
		{
			OpenShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.OpenShapesGeometry = ((OpenShapesGeometry == null) ? null : OpenShapesGeometry.Clone());
			});
		}
		if (CommonCutObjectsGeometry == null)
		{
			camshapeTool_0.CommonCutObjectsGeometry = null;
		}
		else
		{
			CommonCutObjectsGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.CommonCutObjectsGeometry = ((CommonCutObjectsGeometry == null) ? null : CommonCutObjectsGeometry.Clone());
			});
		}
		camshapeTool_0.Id = Id;
		camshapeTool_0.UniqueID = IDrawObject.GenerateNewID("CAM");
		camshapeTool_0.GroupId = GroupId;
		camshapeTool_0.CommoncutGroupId = CommoncutGroupId;
		camshapeTool_0.Data = Data;
		camshapeTool_0.ShapeName = ShapeName;
		camshapeTool_0.ShowNodePoint = ShowNodePoint;
		camshapeTool_0.OperationMode = OperationMode;
		camshapeTool_0.Rotation = Rotation;
		camshapeTool_0.RotationAngle = RotationAngle;
		camshapeTool_0.RotationAngleAdjusted = RotationAngleAdjusted;
		camshapeTool_0.DrawingFillColor = DrawingFillColor;
		camshapeTool_0.DrawingOffset = DrawingOffset;
		return camshapeTool_0;
	}

	private void method_4(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_1);
		closeShapeTool.Id = IDrawObject.GenerateNewID(closeShapeTool.ObjectType.ToString());
		switch (bevelCuttingType_0)
		{
		case BevelCuttingType.Top:
			closeShapeTool_0.SetTopBevelCloseShape(closeShapeTool);
			break;
		case BevelCuttingType.Bottom:
			closeShapeTool_0.SetBottomBevelCloseShape(closeShapeTool);
			break;
		}
		method_6(closeShapeTool_0, closeShapeTool, bevelCuttingType_0);
	}

	private List<CloseShapeTool> method_5(List<CloseShapeTool> list_0)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		if (list_0.IsNullOrEmpty())
		{
			return list;
		}
		foreach (CloseShapeTool item in list_0)
		{
			list.Add(item.Clone() as CloseShapeTool);
		}
		return list;
	}

	private void method_6(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
	{
		if (closeShapeTool_0 != null && closeShapeTool_1 != null)
		{
			method_7(closeShapeTool_0.CloseShapeParam.DrawingObjects, closeShapeTool_1.CloseShapeParam.DrawingObjects, bevelCuttingType_0);
		}
	}

	private void method_7(List<IDrawObject> list_0, List<IDrawObject> list_1, BevelCuttingType bevelCuttingType_0)
	{
		List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(list_0, bevelCuttingType_0);
		for (int i = 0; i < distinctBevelDrawingObjects.Count; i++)
		{
			for (int j = 0; j < list_1.Count; j++)
			{
				if (!(distinctBevelDrawingObjects[i].FamilyId != list_1[j].FamilyId))
				{
					list_1[j].Id = distinctBevelDrawingObjects[i].Id;
					break;
				}
			}
		}
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetBoundingRectWOThreshold()
	{
		return CAMShapeParam.ClosedShapeOuterLayer.BoundingBox;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Done;
	}

	private void InvalidateOverlayGeometry()
	{
		overlayOutline = null;
		overlayMarking = null;
		overlayOpen = null;
		overlayCommonCut = null;
		CAMShapeParam.SetDirty(isDirty: true);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush,
		Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (canvas?.Type != CommonEnums.CanvasType.CAM || CAMShapeParam.ClosedShapeOuterLayer == null)
			return;
		var viewport = canvas.ViewPort;
		if (viewport != default && !viewport.IntersectsWith(BoundingBox)
			&& !viewport.Contains(new SteelsCAM.DrawingGeometry.PointF(CenterOfGravityPoint.X, CenterOfGravityPoint.Y)))
			return;
		if (!canvas.ConfigurationSettings.ShowBevelSideObjects)
			return;

		if (CAMShapeParam.IsDirty || overlayOutline == null)
		{
			overlayOutline = CanvasContour.CreateGeometry(this);
			overlayMarking = CanvasContour.CreateGeometry(CAMShapeParam.MarkingShapes ?? []);
			overlayOpen = CanvasContour.CreateGeometry(CAMShapeParam.OpenShapes ?? []);
			overlayCommonCut = CanvasContour.CreateGeometry(CAMShapeParam.CommonCutObjects ?? []);
			CAMShapeParam.SetDirty(isDirty: false);
		}

		var colors = target.DisplayBrush.DisplayColor;
		var drawing = new AvMedia.DrawingGroup();
		using (var context = drawing.Open())
		{
			if (overlayOutline != null)
			{
				if (SteelsCAM.CadCam.WPFCanvas.Display.IsFillCamShapes)
					context.DrawGeometry(IsShadowShape ? AvMedia.Brushes.Transparent : CamGeometry.PartBrush(colors.PartFillBrushes, DrawingFillColor), null, overlayOutline);
				else
					DrawContour(overlayOutline, colors.DrawingColor);
			}
			DrawContour(overlayMarking, colors.MarkingColor);
			DrawContour(overlayOpen, colors.OpenShapeColor);
			DrawContour(overlayCommonCut, colors.CommonCutColor);

			var gapPen = new AvMedia.Pen(colors.GetBrush(colors.BackgroundColor), strokeWidth);
			var arrowPen = new AvMedia.Pen(colors.GetBrush(colors.SelectedObjectColor), strokeWidth);
			DrawMicroJoints(context, CAMShapeParam.ClosedShapeOuterLayer, gapPen, arrowPen);
			foreach (var inner in CAMShapeParam.ClosedShapeInnerObjects)
				DrawMicroJoints(context, inner, gapPen, arrowPen);
			foreach (var commonCut in CAMShapeParam.CommonCutObjects ?? [])
				DrawMicroJoint(context, commonCut, gapPen);

			void DrawContour(AvMedia.Geometry geometry, AvMedia.Color color)
			{
				if (geometry != null)
					context.DrawGeometry(null, new AvMedia.Pen(colors.GetBrush(color), strokeWidth), geometry);
			}
		}
		target.DrawAvaloniaLayer(drawing, strokeWidth, AvMedia.EdgeMode.Antialias);
	}

	private static void DrawMicroJoints(AvMedia.DrawingContext context, CloseShapeTool shape, AvMedia.IPen gapPen, AvMedia.IPen arrowPen)
	{
		foreach (var item in shape.CloseShapeParam.DrawingObjects)
			DrawMicroJoint(context, item, gapPen);

		if (shape.LeadPoint == null)
			DrawMicroJointArrows(context, shape, arrowPen);
		else if (shape.LeadPoint is MicroJointCloseShapeLeadPoint { ConnectingMicroJointObjects: { } connections })
		{
			foreach (var item in connections)
				DrawMicroJoint(context, item, gapPen);
		}
	}

	private static void DrawMicroJoint(AvMedia.DrawingContext context, IDrawObject item, AvMedia.IPen pen)
	{
		if (LeadHelper.HasMicroJoint(item))
			CanvasObjectDrawing.Draw(context, item, pen);
	}

	private static void DrawMicroJointArrows(AvMedia.DrawingContext context, CloseShapeTool closeShapeTool_0, AvMedia.IPen pen)
	{
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			List<IDrawObject> list2 = new List<IDrawObject>();
			if (i == 0 && LeadHelper.HasMicroJoint(drawObject))
			{
				int num = list.Count - 1;
				IDrawObject drawObject2 = list[num];
				while (LeadHelper.HasMicroJoint(drawObject2))
				{
					list2.Add(drawObject2);
					list.RemoveAt(num);
					num--;
					if (num == 0 || list.Count == 0)
					{
						break;
					}
					drawObject2 = list[num];
				}
				list2.Reverse();
			}
			while (LeadHelper.HasMicroJoint(drawObject))
			{
				list2.Add(drawObject);
				i++;
				if (i >= list.Count)
				{
					break;
				}
				drawObject = list[i];
			}
			if (list2.Count == 0)
			{
				continue;
			}
			UnitPoint[] polylinePoints = list2.First().GetPolylinePoints(isAllPoints: false);
			UnitPoint unitPoint = polylinePoints[0];
			UnitPoint unitPoint_ = polylinePoints[1];
			if (list2.Count > 1)
			{
				UnitPoint[] polylinePoints2 = list2[1].GetPolylinePoints(isAllPoints: false);
				if (polylinePoints2.First().EqualsInPrecision4(unitPoint) || polylinePoints2.Last().EqualsInPrecision4(unitPoint))
				{
					unitPoint = polylinePoints.Last();
					unitPoint_ = polylinePoints[polylinePoints.Length - 2];
				}
			}
			DrawMicroJointArrow(context, pen, unitPoint, unitPoint_);
			polylinePoints = list2.Last().GetPolylinePoints(isAllPoints: false);
			unitPoint = polylinePoints.Last();
			unitPoint_ = polylinePoints[polylinePoints.Length - 2];
			if (list2.Count > 1)
			{
				UnitPoint[] polylinePoints3 = list2[list2.Count - 2].GetPolylinePoints(isAllPoints: false);
				if (polylinePoints3.First().EqualsInPrecision4(unitPoint) || polylinePoints3.Last().EqualsInPrecision4(unitPoint))
				{
					unitPoint = polylinePoints[0];
					unitPoint_ = polylinePoints[1];
				}
			}
			DrawMicroJointArrow(context, pen, unitPoint, unitPoint_);
		}
	}

	private static void DrawMicroJointArrow(AvMedia.DrawingContext context, AvMedia.IPen pen, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		double double_ = 5.0 * CommonConstants.MMScan;
		double num = ConversionHelper.DegressToRadians(45.0);
		double num2 = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
		UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_0, num2 + num + Math.PI, double_, bool_0: false);
		UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_0, num2 - num + Math.PI, double_, bool_0: false);
		context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint_0), CanvasContour.ToContourPoint(unitPoint_2));
		context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint_0), CanvasContour.ToContourPoint(unitPoint_3));
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (canvas.ViewPort != default(SteelsCAM.DrawingGeometry.RectangleF) && !canvas.ViewPort.IntersectsWith(BoundingBox) && !canvas.ViewPort.Contains(new SteelsCAM.DrawingGeometry.PointF(CenterOfGravityPoint.X, CenterOfGravityPoint.Y)))
		{
			return;
		}
		if (IsShadowShape)
		{
			colorType = CommonEnums.eDrawingColorType.ShadowShape;
			DrawingFillColor = new BrushConverter().ConvertTo(System.Windows.Media.Brushes.Transparent, typeof(string)) as string;
		}
		bool flag = true;
		bool bool_ = false;
		bool bool_2 = false;
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
			flag = wPFCamCanvas.ConfigurationSettings.ShowBevelSideObjects;
			bool_ = wPFCamCanvas.ConfigurationSettings.ShowBevelTopObjects;
			bool_2 = wPFCamCanvas.ConfigurationSettings.ShowBevelBottomObjects;
		}
		else if (canvas is WPFPreviewCanvas || canvas is WPFStaticCanvas)
		{
			flag = true;
			bool_ = true;
			bool_2 = true;
		}
		if (flag)
		{
			if (SteelsCAM.CadCam.WPFCanvas.Display.IsFillCamShapes)
			{
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(CloseShapesGeometry, colorType, DrawingFillColor);
				if (!IsShadowShape && !IsSelected && BevelShapeHelper.HasAnyBevelCloseShape(this))
				{
					method_15(colorType, canvas);
				}
			}
			else
			{
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(CloseShapesGeometry, colorType);
			}
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(MarkingShapesGeometry, CommonEnums.eDrawingColorType.MarkingColor, bool_2: false);
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(OpenShapesGeometry, CommonEnums.eDrawingColorType.OpenShapeColor, bool_2: false);
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(CommonCutObjectsGeometry, CommonEnums.eDrawingColorType.CommonCutColor, bool_2: false);
			method_21(CAMShapeParam.ClosedShapeOuterLayer);
			CAMShapeParam.ClosedShapeInnerObjects.ForEach(method_21);
			CAMShapeParam.CommonCutObjects.ForEach(method_22);
		}
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas2 = canvas as WPFCamCanvas;
			method_26(wPFCamCanvas2.ToolPath, flag, bool_, bool_2);
			method_32(flag);
		}
		else if (canvas is WPFPreviewCanvas)
		{
			method_26(new ToolPath(), flag, bool_, bool_2);
			method_32(flag);
		}
		else if (canvas is WPFStaticCanvas)
		{
			method_26(new ToolPath(), flag, bool_, bool_2);
			method_32(flag);
		}
	}

	public void SetDirtyFlagOn()
	{
		isDirty = true;
		ShapeParam.SetDirty(isDirty: true);
	}

	private void method_15(CommonEnums.eDrawingColorType eDrawingColorType_0, ICanvas icanvas_0)
	{
		method_16(eDrawingColorType_0, icanvas_0);
	}

	private void method_16(CommonEnums.eDrawingColorType eDrawingColorType_0, ICanvas icanvas_0)
	{
		if (isDirty || mOuterFrames == null || mInnerSingleGeometry == null)
		{
			isDirty = false;
			List<List<Preview3DBevelHelper.PointsData>> list_ = new List<List<Preview3DBevelHelper.PointsData>>();
			List<List<List<Preview3DBevelHelper.PointsData>>> list_2 = new List<List<List<Preview3DBevelHelper.PointsData>>>();
			List<CAMShapeTool> camShapes = Preview3DBevelHelper.GetCamShapes(this, ref list_, ref list_2);
			mTopCloseShapeGeometry = camShapes[1].CloseShapesGeometry;
			mOuterFrames = method_17(list_[0], list_[1]);
			mInnerSingleGeometry = new List<StreamGeometry>();
			foreach (List<List<Preview3DBevelHelper.PointsData>> item2 in list_2)
			{
				StreamGeometry streamGeometry = method_18(item2[0], item2[1]);
				if (streamGeometry != null)
				{
					mInnerSingleGeometry.Add(streamGeometry);
				}
			}
			mBrushesToUse = new List<System.Windows.Media.Brush>();
			System.Drawing.Color color = ((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(DrawingFillColor)).ToDrawingColor();
			System.Windows.Media.Color color2 = ControlPaint.Light(color).ToMediaColor();
			System.Windows.Media.Color color3 = ControlPaint.Light(color2.ToDrawingColor()).ToMediaColor();
			System.Windows.Media.Color color4 = ControlPaint.Light(color3.ToDrawingColor()).ToMediaColor();
			System.Windows.Media.Color color5 = ControlPaint.Light(color4.ToDrawingColor()).ToMediaColor();
			mBaseBrush = new System.Windows.Media.SolidColorBrush(color.ToMediaColor());
			System.Windows.Media.SolidColorBrush solidColorBrush = new System.Windows.Media.SolidColorBrush(color2);
			System.Windows.Media.SolidColorBrush solidColorBrush2 = new System.Windows.Media.SolidColorBrush(color3);
			System.Windows.Media.SolidColorBrush solidColorBrush3 = new System.Windows.Media.SolidColorBrush(color4);
			System.Windows.Media.SolidColorBrush solidColorBrush4 = new System.Windows.Media.SolidColorBrush(color5);
			mBaseBrush.Freeze();
			solidColorBrush.Freeze();
			solidColorBrush2.Freeze();
			solidColorBrush3.Freeze();
			solidColorBrush4.Freeze();
			if (CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
			{
				System.Windows.Media.Brush item = method_19(color2, color.ToMediaColor());
				mBrushesToUse.Add(item);
			}
			else
			{
				mBrushesToUse.Add(solidColorBrush2);
				mBrushesToUse.Add(solidColorBrush3);
				mBrushesToUse.Add(solidColorBrush4);
			}
			mInnerGradientBrush = method_19(color.ToMediaColor(), color5);
			mInnerGradientBrush2 = method_19(color5, color.ToMediaColor());
			mTopBrush = solidColorBrush;
		}
		if (CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(CloseShapesGeometry, eDrawingColorType_0, mBrushesToUse[0]);
		}
		else
		{
			for (int i = 0; i < mOuterFrames.Count; i++)
			{
				if (i == 0)
				{
					SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(mOuterFrames[i], eDrawingColorType_0, mBaseBrush);
				}
				else if (i % 3 == 0)
				{
					SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(mOuterFrames[i], eDrawingColorType_0, mBrushesToUse[0]);
				}
				else if (i % 3 == 1)
				{
					SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(mOuterFrames[i], eDrawingColorType_0, mBrushesToUse[1]);
				}
				else
				{
					SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(mOuterFrames[i], eDrawingColorType_0, mBrushesToUse[2]);
				}
			}
		}
		foreach (StreamGeometry item3 in mInnerSingleGeometry)
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(item3, eDrawingColorType_0, mInnerGradientBrush);
		}
		SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(mTopCloseShapeGeometry, eDrawingColorType_0, mTopBrush);
		LeadPoint leadPoint = ((icanvas_0 is WPFCamCanvas) ? (icanvas_0 as WPFCamCanvas).ToolPath.FindLeadPoint(CAMShapeParam.ClosedShapeOuterLayer) : null);
		if (leadPoint == null)
		{
			CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
			});
		}
		else
		{
			leadPoint.DrawObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
			});
		}
	}

	private List<StreamGeometry> method_17(List<Preview3DBevelHelper.PointsData> list_0, List<Preview3DBevelHelper.PointsData> list_1)
	{
		List<StreamGeometry> list = new List<StreamGeometry>();
		Enumerable.Count(list_1, (Preview3DBevelHelper.PointsData pointsData_0) => pointsData_0.ObjectType == CommonEnums.eShape.Point);
		for (int num = 0; num < list_0.Count; num++)
		{
			Preview3DBevelHelper.PointsData pointsData = list_0[num];
			Preview3DBevelHelper.PointsData pointsData2 = list_1[num];
			int num2 = num + 1;
			int num3 = num - 1;
			List<System.Windows.Point> list2 = null;
			if (pointsData.ObjectType == CommonEnums.eShape.Circle)
			{
				int num4 = 1;
				int num5 = pointsData.Points.Count / 1;
				for (int num6 = 0; num6 < num4; num6++)
				{
					list2 = new List<System.Windows.Point>();
					int count = num5 * num6 - 1;
					int count2 = num5 + 1;
					list2.AddRange(from unitPoint_0 in pointsData.Points.Skip(count).Take(count2)
						select unitPoint_0.DrawingPoint);
					if (num6 == num4 - 1)
					{
						list2.Add(pointsData.Points[0].DrawingPoint);
						list2.Add(pointsData2.Points[0].DrawingPoint);
					}
					List<System.Windows.Point> list3 = (from unitPoint_0 in pointsData2.Points.Skip(count).Take(count2)
						select unitPoint_0.DrawingPoint).ToList();
					list3.Reverse();
					list2.AddRange(list3);
					list2.Add(list2[0]);
					StreamGeometry streamGeometry = new StreamGeometry();
					streamGeometry.FillRule = FillRule.Nonzero;
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(list2[0], isFilled: true, isClosed: false);
						streamGeometryContext.PolyLineTo(list2, isStroked: true, isSmoothJoin: false);
					}
					list.Add(streamGeometry);
				}
				continue;
			}
			list2 = new List<System.Windows.Point>();
			bool flag;
			if (flag = num3 > -1 && list_1[num3].ObjectType == CommonEnums.eShape.Point)
			{
				list2.AddRange(list_0[num3].Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
			}
			list2 = pointsData.Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList();
			if (num2 < list_0.Count)
			{
				if (list_1[num2].ObjectType == CommonEnums.eShape.Point)
				{
					list2.AddRange(list_0[num2].Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
					list2.Add(list_1[num2].Points[0].DrawingPoint);
					num++;
				}
				else if (list_1[num2].ObjectType == CommonEnums.eShape.Arc || list_1[num2].ObjectType == CommonEnums.eShape.Curve)
				{
					list2.AddRange(list_0[num2].Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
					List<System.Windows.Point> list4 = list_1[num2].Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList();
					list4.Reverse();
					list2.AddRange(list4);
					num++;
				}
			}
			List<UnitPoint> list5 = pointsData2.Points.ToList();
			list5.Reverse();
			list2.AddRange(list5.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
			if (flag)
			{
				if (list2.First() == list2.Last())
				{
					list2.Add(list_1[num3].Points[0].DrawingPoint);
				}
				else
				{
					List<System.Windows.Point> list6 = list_1[num3].Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList();
					list6.Reverse();
					list2.AddRange(list6);
				}
			}
			list2.Add(list2[0]);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			streamGeometry2.FillRule = FillRule.Nonzero;
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(list2[0], isFilled: true, isClosed: false);
				streamGeometryContext2.PolyLineTo(list2, isStroked: true, isSmoothJoin: false);
			}
			list.Add(streamGeometry2);
		}
		return list.OrderByDescending((StreamGeometry streamGeometry_0) => streamGeometry_0.Bounds.Width).ToList();
	}

	private StreamGeometry method_18(List<Preview3DBevelHelper.PointsData> list_0, List<Preview3DBevelHelper.PointsData> list_1)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		streamGeometry.FillRule = FillRule.EvenOdd;
		using StreamGeometryContext streamGeometryContext = streamGeometry.Open();
		Enumerable.Count(list_1, (Preview3DBevelHelper.PointsData pointsData_0) => pointsData_0.ObjectType == CommonEnums.eShape.Point);
		for (int num = 0; num < list_0.Count; num++)
		{
			Preview3DBevelHelper.PointsData pointsData = list_0[num];
			Preview3DBevelHelper.PointsData pointsData2 = list_1[num];
			int num2 = num + 1;
			List<System.Windows.Point> list = pointsData.Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList();
			if (pointsData.ObjectType == CommonEnums.eShape.Circle)
			{
				list.Add(list[0]);
			}
			if (num2 < list_0.Count && list_1[num2].ObjectType == CommonEnums.eShape.Point)
			{
				list.AddRange((from unitPoint_0 in list_0[num2].Points.Skip(1)
					select unitPoint_0.DrawingPoint).ToList());
				list.Add(list_1[num2].Points[0].DrawingPoint);
				num++;
			}
			if (pointsData2.ObjectType == CommonEnums.eShape.Point)
			{
				list.Add(pointsData2.Points[0].DrawingPoint);
			}
			else
			{
				List<UnitPoint> list2 = pointsData2.Points.ToList();
				list2.Reverse();
				if (pointsData2.ObjectType == CommonEnums.eShape.Circle)
				{
					list2.Add(list2[0]);
				}
				list.AddRange(list2.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
			}
			System.Windows.Point point = list[0];
			list.Add(point);
			streamGeometryContext.BeginFigure(point, isFilled: true, isClosed: false);
			streamGeometryContext.PolyLineTo(list, isStroked: true, isSmoothJoin: false);
		}
		return streamGeometry;
	}

	private System.Windows.Media.Brush method_19(System.Windows.Media.Color color_0, System.Windows.Media.Color color_1)
	{
		System.Windows.Media.LinearGradientBrush linearGradientBrush = new System.Windows.Media.LinearGradientBrush(color_0, color_1, 90.0);
		linearGradientBrush.StartPoint = new System.Windows.Point(0.0, 0.0);
		linearGradientBrush.EndPoint = new System.Windows.Point(0.0, 1.0);
		linearGradientBrush.Freeze();
		return linearGradientBrush;
	}

	private StreamGeometry method_20(List<Preview3DBevelHelper.PointsData> list_0, List<Preview3DBevelHelper.PointsData> list_1)
	{
		StreamGeometry streamGeometry = new StreamGeometry();
		streamGeometry.FillRule = FillRule.EvenOdd;
		using StreamGeometryContext streamGeometryContext = streamGeometry.Open();
		Enumerable.Count(list_1, (Preview3DBevelHelper.PointsData pointsData_0) => pointsData_0.ObjectType == CommonEnums.eShape.Point);
		for (int num = 0; num < list_0.Count; num++)
		{
			Preview3DBevelHelper.PointsData pointsData = list_0[num];
			Preview3DBevelHelper.PointsData pointsData2 = list_1[num];
			int num2 = num + 1;
			List<System.Windows.Point> list = (from unitPoint_0 in pointsData.Points.Skip(1)
				select unitPoint_0.DrawingPoint).ToList();
			if (num2 < list_0.Count && list_1[num2].ObjectType == CommonEnums.eShape.Point)
			{
				list.AddRange((from unitPoint_0 in list_0[num2].Points.Skip(1)
					select unitPoint_0.DrawingPoint).ToList());
				list.Add(list_1[num2].Points[0].DrawingPoint);
				num++;
			}
			if (pointsData2.ObjectType == CommonEnums.eShape.Point)
			{
				list.Add(pointsData2.Points[0].DrawingPoint);
			}
			else
			{
				List<UnitPoint> list2 = pointsData2.Points.ToList();
				list2.Reverse();
				list.AddRange(list2.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToList());
			}
			streamGeometryContext.BeginFigure(pointsData.Points[0].DrawingPoint, isFilled: true, isClosed: false);
			streamGeometryContext.PolyLineTo(list, isStroked: true, isSmoothJoin: false);
		}
		return streamGeometry;
	}

	private void method_21(CloseShapeTool closeShapeTool_0)
	{
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			method_22(drawingObject);
		}
		if (closeShapeTool_0.LeadPoint != null)
		{
			if (!(closeShapeTool_0.LeadPoint is MicroJointCloseShapeLeadPoint))
			{
				return;
			}
			MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = closeShapeTool_0.LeadPoint as MicroJointCloseShapeLeadPoint;
			if (microJointCloseShapeLeadPoint.ConnectingMicroJointObjects != null)
			{
				microJointCloseShapeLeadPoint.ConnectingMicroJointObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					method_22(idrawObject_0);
				});
			}
		}
		else
		{
			method_24(closeShapeTool_0);
		}
	}

	private void method_22(IDrawObject idrawObject_0)
	{
		if (LeadHelper.HasMicroJoint(idrawObject_0))
		{
			method_23(idrawObject_0);
		}
	}

	private void method_23(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			dynamic arcParam = (idrawObject_0 as CurveTool).CurveParam;
			SteelsCAM.CadCam.WPFCanvas.Display.DrawArc(arcParam.StartPoint.DrawingPoint, arcParam.EndPoint.DrawingPoint, arcParam.Radius, arcParam.Direction, arcParam.SweepAngle, CommonEnums.eDrawingColorType.MicroJointShape);
			break;
		}
		case CommonEnums.eShape.PolyLine:
		{
			PolyLineParameter polyLineParam = (idrawObject_0 as PolyLineTool).PolyLineParam;
			IEnumerable<System.Windows.Point> ienumerable_ = polyLineParam.PolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint);
			SteelsCAM.CadCam.WPFCanvas.Display.DrawPolyLine(ienumerable_, CommonEnums.eDrawingColorType.MicroJointShape);
			break;
		}
		case CommonEnums.eShape.Line:
		{
			dynamic arcParam = (idrawObject_0 as LineTool).LineParam;
			SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(arcParam.StartPoint.DrawingPoint, arcParam.EndPoint.DrawingPoint, CommonEnums.eDrawingColorType.MicroJointShape);
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			dynamic arcParam = (idrawObject_0 as ArcTool).ArcParam;
			SteelsCAM.CadCam.WPFCanvas.Display.DrawArc(arcParam.StartPoint.DrawingPoint, arcParam.EndPoint.DrawingPoint, arcParam.Radius, arcParam.Direction, arcParam.SweepAngle, CommonEnums.eDrawingColorType.MicroJointShape);
			break;
		}
		}
	}

	private void method_24(CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			List<IDrawObject> list2 = new List<IDrawObject>();
			if (i == 0 && LeadHelper.HasMicroJoint(drawObject))
			{
				int num = list.Count - 1;
				IDrawObject drawObject2 = list[num];
				while (LeadHelper.HasMicroJoint(drawObject2))
				{
					list2.Add(drawObject2);
					list.RemoveAt(num);
					num--;
					if (num == 0 || list.Count == 0)
					{
						break;
					}
					drawObject2 = list[num];
				}
				list2.Reverse();
			}
			while (LeadHelper.HasMicroJoint(drawObject))
			{
				list2.Add(drawObject);
				i++;
				if (i >= list.Count)
				{
					break;
				}
				drawObject = list[i];
			}
			if (list2.Count == 0)
			{
				continue;
			}
			UnitPoint[] polylinePoints = list2.First().GetPolylinePoints(isAllPoints: false);
			UnitPoint unitPoint = polylinePoints[0];
			UnitPoint unitPoint_ = polylinePoints[1];
			if (list2.Count > 1)
			{
				UnitPoint[] polylinePoints2 = list2[1].GetPolylinePoints(isAllPoints: false);
				if (polylinePoints2.First().EqualsInPrecision4(unitPoint) || polylinePoints2.Last().EqualsInPrecision4(unitPoint))
				{
					unitPoint = polylinePoints.Last();
					unitPoint_ = polylinePoints[polylinePoints.Length - 2];
				}
			}
			method_25(unitPoint, unitPoint_);
			polylinePoints = list2.Last().GetPolylinePoints(isAllPoints: false);
			unitPoint = polylinePoints.Last();
			unitPoint_ = polylinePoints[polylinePoints.Length - 2];
			if (list2.Count > 1)
			{
				UnitPoint[] polylinePoints3 = list2[list2.Count - 2].GetPolylinePoints(isAllPoints: false);
				if (polylinePoints3.First().EqualsInPrecision4(unitPoint) || polylinePoints3.Last().EqualsInPrecision4(unitPoint))
				{
					unitPoint = polylinePoints[0];
					unitPoint_ = polylinePoints[1];
				}
			}
			method_25(unitPoint, unitPoint_);
		}
	}

	private void method_25(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		double double_ = 5.0 * CommonConstants.MMScan;
		double num = ConversionHelper.DegressToRadians(45.0);
		double num2 = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_0, num2 + num + Math.PI, double_, bool_0: false);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_0, num2 - num + Math.PI, double_, bool_0: false);
		SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(unitPoint_0.DrawingPoint, unitPoint.DrawingPoint, CommonEnums.eDrawingColorType.SelectedObjectColor);
		SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(unitPoint_0.DrawingPoint, unitPoint2.DrawingPoint, CommonEnums.eDrawingColorType.SelectedObjectColor);
	}

	private void method_26(ToolPath toolPath_0, bool bool_0, bool bool_1, bool bool_2)
	{
		if (bool_0)
		{
			method_29(BevelCuttingType.Side, toolPath_0, CAMShapeParam.ClosedShapeOuterLayer);
			CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				method_29(BevelCuttingType.Side, toolPath_0, closeShapeTool_0);
			});
		}
		if (bool_1)
		{
			method_27(BevelCuttingType.Top, toolPath_0, CAMShapeParam.ClosedShapeOuterLayer, CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, CommonEnums.eDrawingColorType.TopBevelColor);
			CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				method_27(BevelCuttingType.Top, toolPath_0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, CommonEnums.eDrawingColorType.TopBevelColor);
			});
		}
		if (bool_2)
		{
			method_27(BevelCuttingType.Bottom, toolPath_0, CAMShapeParam.ClosedShapeOuterLayer, CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, CommonEnums.eDrawingColorType.BottomBevelColor);
			CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				method_27(BevelCuttingType.Bottom, toolPath_0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, CommonEnums.eDrawingColorType.BottomBevelColor);
			});
		}
	}

	private void method_27(BevelCuttingType bevelCuttingType_0, ToolPath toolPath_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CommonEnums.eDrawingColorType eDrawingColorType_0)
	{
		if (closeShapeTool_1 == null)
		{
			return;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
		LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_1.Id);
		if (leadPoint == null)
		{
			leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.Id);
			if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
			{
				List<IDrawObject> list2 = new List<IDrawObject>();
				if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
				{
					list2 = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCuttingType_0);
				}
				if (list2 != null && list2.Count > 0)
				{
					list2.ForEach((IDrawObject idrawObject_0) =>
					{
						method_28(idrawObject_0, eDrawingColorType_0);
					});
					return;
				}
			}
			leadPoint = null;
		}
		if (leadPoint != null && leadPoint is BevelCloseShapeLeadPoint)
		{
			list.Clear();
			if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint)
			{
				list = bevelCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCloseShapeLeadPoint.Type);
			}
			if (list == null || list.Count == 0)
			{
				list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
			}
		}
		foreach (IDrawObject item in list)
		{
			method_28(item, eDrawingColorType_0);
		}
	}

	private void method_28(IDrawObject idrawObject_0, CommonEnums.eDrawingColorType eDrawingColorType_0)
	{
		if (idrawObject_0.ShapeParam.IsLastCut)
		{
			eDrawingColorType_0 = CommonEnums.eDrawingColorType.LastCutEdge;
		}
		ShapeHelper.DrawIDrawObject(idrawObject_0, eDrawingColorType_0);
	}

	private void method_29(BevelCuttingType bevelCuttingType_0, ToolPath toolPath_0, CloseShapeTool closeShapeTool_0)
	{
		LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.Id);
		if (leadPoint == null || !(leadPoint is LastCutCloseShapeLeadPoint))
		{
			return;
		}
		LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
		foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
		{
			if (lastCutEdgeLeadPoint != null && lastCutEdgeLeadPoint.Type == bevelCuttingType_0 && lastCutEdgeLeadPoint.HasLastCut && lastCutEdgeLeadPoint.DrawObjects != null && lastCutEdgeLeadPoint.DrawObjects.Count != 0)
			{
				lastCutEdgeLeadPoint.DrawObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					ShapeHelper.DrawIDrawObject(idrawObject_0, CommonEnums.eDrawingColorType.LastCutEdge);
				});
			}
		}
	}

	private void method_30(ToolPath toolPath_0, bool bool_0, bool bool_1, bool bool_2)
	{
		method_31(toolPath_0, CAMShapeParam.ClosedShapeOuterLayer, bool_0, bool_1, bool_2);
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			method_31(toolPath_0, closeShapeTool_0, bool_0, bool_1, bool_2);
		});
	}

	private void method_31(ToolPath toolPath_0, CloseShapeTool closeShapeTool_0, bool bool_0, bool bool_1, bool bool_2)
	{
		if (closeShapeTool_0 == null)
		{
			return;
		}
		LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.Id);
		if (leadPoint == null || !(leadPoint is LastCutCloseShapeLeadPoint))
		{
			return;
		}
		new List<IDrawObject>();
		CommonEnums.eDrawingColorType eDrawingColorType_ = CommonEnums.eDrawingColorType.DrawingColor;
		LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
		foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
		{
			if (lastCutEdgeLeadPoint == null || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && !bool_0) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Top && !bool_1) || (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && !bool_2) || lastCutEdgeLeadPoint.DrawObjects == null || lastCutEdgeLeadPoint.DrawObjects.Count == 0)
			{
				continue;
			}
			switch (lastCutEdgeLeadPoint.Type)
			{
			case BevelCuttingType.Side:
				eDrawingColorType_ = CommonEnums.eDrawingColorType.DrawingColor;
				break;
			case BevelCuttingType.Top:
				eDrawingColorType_ = CommonEnums.eDrawingColorType.TopBevelColor;
				break;
			case BevelCuttingType.Bottom:
				eDrawingColorType_ = CommonEnums.eDrawingColorType.BottomBevelColor;
				break;
			}
			foreach (IDrawObject drawObject in lastCutEdgeLeadPoint.DrawObjects)
			{
				if (drawObject.ShapeParam.IsLastCut)
				{
					eDrawingColorType_ = CommonEnums.eDrawingColorType.SelectedObjectColor;
				}
				ShapeHelper.DrawIDrawObject(drawObject, eDrawingColorType_);
			}
		}
	}

	private void method_32(bool bool_0)
	{
		if (bool_0)
		{
			method_33(CAMShapeParam.ClosedShapeOuterLayer);
			CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				method_33(closeShapeTool_0);
			});
		}
	}

	private void method_33(CloseShapeTool closeShapeTool_0)
	{
		if (closeShapeTool_0 == null || closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 0)
		{
			return;
		}
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		for (int i = 0; i < drawingObjects.Count; i++)
		{
			IDrawObject drawObject = drawingObjects[i];
			if (drawObject != null && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint)
			{
				if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
				{
					ShapeHelper.DrawIDrawObject(drawObject, CommonEnums.eDrawingColorType.CutEdgeColor);
				}
				else if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
				{
					ShapeHelper.DrawIDrawObject(drawObject, CommonEnums.eDrawingColorType.NotCutEdgeColor);
				}
			}
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		CAMShapeParam.ClosedShapeOuterLayer.QuickDrawShape(canvas);
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.QuickDrawShape(canvas);
		});
		CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.MarkingColor, canvas);
		});
		CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.DrawShape(CommonEnums.eDrawingColorType.OpenShapeColor, canvas);
		});
	}

	public void ResetDrawingGeometry()
	{
		lock (_geomSyncLock)
		{
			CloseShapesGeometry = null;
			MarkingShapesGeometry = null;
			OpenShapesGeometry = null;
			CommonCutObjectsGeometry = null;
			CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry = null;
			foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
			{
				closedShapeInnerObject.CloseShapeGeometry = null;
			}
			foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
			{
				markingShape.CloseShapeGeometry = null;
			}
			foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
			{
				openShape.CloseShapeGeometry = null;
			}
			isDirty = true;
			InvalidateOverlayGeometry();
			SetDirty(isDirty: true);
		}
	}

	public override string GetInfoAsString()
	{
		return $"ID: {Id}, Unique ID: {UniqueID}, Bounding Rectangle: {BoundingBox}, Inner Layers: {CAMShapeParam.ClosedShapeInnerObjects.Count}";
	}

	public override SteelsCAM.DrawingGeometry.RectangleF GetRectangle()
	{
		return GetBoundingRectWOThreshold();
	}

	public override Envelope GetEnvelope()
	{
		return CAMShapeParam.ClosedShapeOuterLayer.GetEnvelope();
	}

	public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref double double_0, bool bool_0 = true)
	{
		UnitPoint result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
		if (!result.IsEmpty)
		{
			idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
			return result;
		}
		if (bool_0)
		{
			if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
					return result;
				}
			}
			if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
					return result;
				}
			}
		}
		if (!BoundingBox.ContainsIn4Precision(unitPoint_0.XWhole, unitPoint_0.YWhole))
		{
			return UnitPoint.Empty;
		}
		foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
		{
			result = smethod_1(closedShapeInnerObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
			if (result.IsEmpty)
			{
				if (!bool_0)
				{
					continue;
				}
				if (closedShapeInnerObject.TopBevelCloseShape != null)
				{
					result = smethod_1(closedShapeInnerObject.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
					if (!result.IsEmpty)
					{
						idrawObject_0 = closedShapeInnerObject.TopBevelCloseShape;
						return result;
					}
				}
				if (closedShapeInnerObject.BottomBevelCloseShape != null)
				{
					result = smethod_1(closedShapeInnerObject.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
					if (!result.IsEmpty)
					{
						idrawObject_0 = closedShapeInnerObject.BottomBevelCloseShape;
						return result;
					}
				}
				continue;
			}
			idrawObject_0 = closedShapeInnerObject;
			return result;
		}
		foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
		{
			result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
			if (!result.IsEmpty)
			{
				idrawObject_0 = markingShape;
				return result;
			}
		}
		foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
		{
			result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
			if (!result.IsEmpty)
			{
				idrawObject_0 = openShape;
				return result;
			}
		}
		foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
		{
			result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
			if (!result.IsEmpty)
			{
				idrawObject_0 = commonCutObject;
				return result;
			}
		}
		return UnitPoint.Empty;
	}

	public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref double double_0, ref int int_0, bool bool_0 = true)
	{
		UnitPoint result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
		if (!result.IsEmpty)
		{
			idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
			return result;
		}
		if (bool_0)
		{
			if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
					return result;
				}
			}
			if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
					return result;
				}
			}
		}
		int num = 0;
		CloseShapeTool closeShapeTool;
		while (true)
		{
			if (num < CAMShapeParam.ClosedShapeInnerObjects.Count)
			{
				closeShapeTool = CAMShapeParam.ClosedShapeInnerObjects[num];
				result = smethod_1(closeShapeTool.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (result.IsEmpty)
				{
					if (bool_0)
					{
						if (closeShapeTool.TopBevelCloseShape != null)
						{
							result = smethod_1(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
							if (!result.IsEmpty)
							{
								int_0 = num;
								idrawObject_0 = closeShapeTool.TopBevelCloseShape;
								return result;
							}
						}
						if (closeShapeTool.BottomBevelCloseShape != null)
						{
							result = smethod_1(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
							if (!result.IsEmpty)
							{
								break;
							}
						}
					}
					num++;
					continue;
				}
				idrawObject_0 = closeShapeTool;
				int_0 = num;
				return result;
			}
			foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
			{
				result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = markingShape;
					return result;
				}
			}
			foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
			{
				result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = openShape;
					return result;
				}
			}
			foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
			{
				result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = commonCutObject;
					return result;
				}
			}
			return UnitPoint.Empty;
		}
		int_0 = num;
		idrawObject_0 = closeShapeTool.BottomBevelCloseShape;
		return result;
	}

	public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref IDrawObject idrawObject_1, ref double double_0, ref int int_0, ref BevelCuttingType bevelCuttingType_0, bool bool_0 = true, bool bool_1 = false)
	{
		UnitPoint result = smethod_2(CAMShapeParam.ClosedShapeOuterLayer, unitPoint_0, icanvas_0, ref double_0, bool_1);
		if (!result.IsEmpty)
		{
			idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
			return result;
		}
		if (bool_0)
		{
			if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_1 = CAMShapeParam.ClosedShapeOuterLayer;
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
					bevelCuttingType_0 = BevelCuttingType.Top;
					return result;
				}
			}
			if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_1 = CAMShapeParam.ClosedShapeOuterLayer;
					idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
					bevelCuttingType_0 = BevelCuttingType.Bottom;
					return result;
				}
			}
		}
		int num = 0;
		CloseShapeTool closeShapeTool;
		while (true)
		{
			if (num < CAMShapeParam.ClosedShapeInnerObjects.Count)
			{
				closeShapeTool = CAMShapeParam.ClosedShapeInnerObjects[num];
				result = smethod_2(closeShapeTool, unitPoint_0, icanvas_0, ref double_0, bool_1);
				if (result.IsEmpty)
				{
					if (bool_0)
					{
						if (closeShapeTool.TopBevelCloseShape != null)
						{
							result = smethod_1(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
							if (!result.IsEmpty)
							{
								int_0 = num;
								idrawObject_1 = closeShapeTool;
								idrawObject_0 = closeShapeTool.TopBevelCloseShape;
								bevelCuttingType_0 = BevelCuttingType.Top;
								return result;
							}
						}
						if (closeShapeTool.BottomBevelCloseShape != null)
						{
							result = smethod_1(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
							if (!result.IsEmpty)
							{
								break;
							}
						}
					}
					num++;
					continue;
				}
				idrawObject_0 = closeShapeTool;
				int_0 = num;
				return result;
			}
			foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
			{
				result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = markingShape;
					return result;
				}
			}
			foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
			{
				result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = openShape;
					return result;
				}
			}
			foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
			{
				result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
				if (!result.IsEmpty)
				{
					idrawObject_0 = commonCutObject;
					return result;
				}
			}
			return UnitPoint.Empty;
		}
		int_0 = num;
		idrawObject_1 = closeShapeTool;
		idrawObject_0 = closeShapeTool.BottomBevelCloseShape;
		bevelCuttingType_0 = BevelCuttingType.Bottom;
		return result;
	}

	private static UnitPoint smethod_1(IList<UnitPoint> ilist_0, UnitPoint unitPoint_0, ICanvas icanvas_0, ref double double_0)
	{
		if (ilist_0 == null)
		{
			return UnitPoint.Empty;
		}
		int num = ilist_0.Count - 1;
		double num2 = icanvas_0.CoOrdinateSys.GetHitWidth();
		if (num2 > 3.0)
		{
			num2 = 3.0;
		}
		int num3 = 0;
		while (true)
		{
			if (num3 < num)
			{
				if (LineHelper.IsPointInLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, num2))
				{
					break;
				}
				num3++;
				continue;
			}
			return UnitPoint.Empty;
		}
		double_0 = LineHelper.LineAngle(ilist_0[num3], ilist_0[num3 + 1]);
		return LineHelper.NearestPointOnLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, bool_0: false);
	}

	private static UnitPoint smethod_2(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, ICanvas icanvas_0, ref double double_0, bool bool_0 = false)
	{
		double num = icanvas_0.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		return closeShapeTool_0.GetExactPointOnShapeBorder(unitPoint_0, bool_0: true, ref double_0, num, bool_0);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		if (method_35(canvas))
		{
			return method_34(this, point, canvas);
		}
		if (method_36(canvas))
		{
			return method_37(this, point, canvas);
		}
		if (CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(point))
		{
			return CAMShapeParam.ClosedShapeInnerObjects.All((CloseShapeTool closeShapeTool_0) => !closeShapeTool_0.IsPointInside(point));
		}
		return false;
	}

	private bool method_34(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
	{
		if (CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
		{
			return true;
		}
		foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
		{
			if (closedShapeInnerObject.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
			{
				return true;
			}
		}
		return false;
	}

	private bool method_35(ICanvas icanvas_0)
	{
		if (!(icanvas_0 is WPFCommonCanvas wPFCommonCanvas))
		{
			return false;
		}
		if (!(wPFCommonCanvas.CurrentCommand is BevelCommand))
		{
			return wPFCommonCanvas.CurrentCommand is DeleteBevelCommand;
		}
		return true;
	}

	private bool method_36(ICanvas icanvas_0)
	{
		if (!(icanvas_0 is WPFCommonCanvas wPFCommonCanvas))
		{
			return false;
		}
		return wPFCommonCanvas.CurrentCommand is ExtendBevelCommand;
	}

	private bool method_37(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
	{
		if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
		{
			return true;
		}
		if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
		{
			return true;
		}
		foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
		{
			if (closedShapeInnerObject.TopBevelCloseShape == null || !closedShapeInnerObject.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
			{
				if (closedShapeInnerObject.BottomBevelCloseShape != null && closedShapeInnerObject.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
				{
					return true;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PolyLineTool polyLine = GetPolyLine();
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < polyLine.PolyLineParam.PolylinePoints.Count)
			{
				if (CircleHelper.CircleHitPoint(polyLine.PolyLineParam.PolylinePoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
				{
					break;
				}
				num++;
				continue;
			}
			return PointToEdit;
		}
		PointToEdit = num;
		return PointToEdit;
	}

	public override UnitPoint GetCenterPoint()
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override Entity GetDXFEntity()
	{
		return null;
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
		});
		CAMShapeParam.ClosedShapeOuterLayer.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		list_0.AddRange(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: false));
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			list_0.AddRange(closeShapeTool_0.GetPolylinePoints(isAllPoints: false));
		});
		return list_0.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		list_0.AddRange(CAMShapeParam.ClosedShapeOuterLayer.GetPolyLinePointsForDirection());
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			list_0.AddRange(closeShapeTool_0.GetPolyLinePointsForDirection());
		});
		return list_0.ToArray();
	}

	public bool IsIntersectWith(CAMShapeTool camshapeTool_0)
	{
		return CAMShapeParam.ClosedShapeOuterLayer.IsIntersectWith(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
	}

	public double GetMinimumAxisDistance()
	{
		double num = 0.0;
		UnitPoint[] points = CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.Points;
		for (int i = 0; i < points.Length; i++)
		{
			num += ((points[i].X < points[i].Y) ? points[i].X : points[i].Y);
		}
		return num / (double)points.Length;
	}

	public List<IDrawObject> GetDrawingObjects()
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			list.AddRange(CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}
		if (!CAMShapeParam.ClosedShapeInnerObjects.IsNullOrEmpty())
		{
			foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
			{
				list.AddRange(closedShapeInnerObject.CloseShapeParam.DrawingObjects);
			}
		}
		if (!CAMShapeParam.MarkingShapes.IsNullOrEmpty())
		{
			List<IDrawObject> list2 = CAMShapeParam.MarkingShapes.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
			list2.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
			});
			list.AddRange(list2);
		}
		if (!CAMShapeParam.OpenShapes.IsNullOrEmpty())
		{
			List<IDrawObject> list3 = CAMShapeParam.OpenShapes.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
			list3.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
			});
			list.AddRange(list3);
		}
		if (!CAMShapeParam.CommonCutObjects.IsNullOrEmpty())
		{
			List<IDrawObject> list4 = CAMShapeParam.CommonCutObjects.ToList();
			list4.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
			});
			list.AddRange(list4);
		}
		return list;
	}

	public int GetHoleIndex(CAMShapeTool camshapeTool_0)
	{
		int num = 0;
		while (true)
		{
			if (num < CAMShapeParam.ClosedShapeInnerObjects.Count)
			{
				CloseShapeTool closeShapeTool = CAMShapeParam.ClosedShapeInnerObjects[num];
				if (closeShapeTool.BoundingBox.ContainsIn4Precision(camshapeTool_0.BoundingBox))
				{
					break;
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	public override double Area()
	{
		double num = CAMShapeParam.ClosedShapeOuterLayer.Area();
		double num2 = CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Area());
		return num - num2;
	}

	public override UnitPoint Minimum()
	{
		return CAMShapeParam.ClosedShapeOuterLayer.Minimum();
	}

	public override UnitPoint Maximum()
	{
		return CAMShapeParam.ClosedShapeOuterLayer.Maximum();
	}

	public double GetNetArea()
	{
		double netArea = CAMShapeParam.ClosedShapeOuterLayer.GetNetArea();
		double num = CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
		return netArea - num;
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override void OnMouseMove(ICanvas canvas, UnitPoint point, MouseEventArgs e)
	{
	}

	public CAMShapeTool Offset(double double_0, bool bool_0, bool bool_1 = false)
	{
		CloseShapeTool closeShapeTool = (bool_1 ? (CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool) : CAMShapeParam.ClosedShapeOuterLayer);
		CloseShapeTool closeShapeTool2 = closeShapeTool.Offset(double_0, bool_0, bool_1);
		if (closeShapeTool2 == null)
		{
			return null;
		}
		double double_1 = double_0 * 2.0;
		int int_0 = CAMShapeParam.ClosedShapeInnerObjects.Count;
		List<CloseShapeTool> list_0 = (bool_1 ? CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList() : CAMShapeParam.ClosedShapeInnerObjects);
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(closeShapeTool2);
		List<CloseShapeTool> list2 = list;
		bool_0 = !bool_0;
		CloseShapeTool[] closeShapeTool_0 = new CloseShapeTool[int_0];
		Parallel.For(0, int_0, (int num) =>
		{
			CloseShapeTool closeShapeTool3 = list_0[num];
			SteelsCAM.DrawingGeometry.RectangleF boundingBox = closeShapeTool3.BoundingBox;
			if (!boundingBox.Height.LessOrEqualsInPrecision(double_1, 0.001) && !boundingBox.Width.LessOrEqualsInPrecision(double_1, 0.001))
			{
				if (Data == null && int_0 > 1 && closeShapeTool3.IsOuterShape)
				{
					closeShapeTool3.IsOuterShape = true;
				}
				else
				{
					closeShapeTool3.IsOuterShape = false;
				}
				CloseShapeTool closeShapeTool4 = closeShapeTool3.Offset(double_0, bool_0);
				if (closeShapeTool4 != null)
				{
					closeShapeTool_0[num] = closeShapeTool4;
				}
			}
		});
		list2.AddRange(closeShapeTool_0.ToList());
		List<CloseShapeTool> list3 = CAMShapeParam.MarkingShapes;
		if (bool_1 && !list3.IsNullOrEmpty())
		{
			list3 = list3.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList();
		}
		List<CloseShapeTool> list4 = CAMShapeParam.OpenShapes;
		if (bool_1 && !list4.IsNullOrEmpty())
		{
			list4 = list4.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList();
		}
		List<IDrawObject> list5 = CAMShapeParam.CommonCutObjects;
		if (bool_1 && !list5.IsNullOrEmpty())
		{
			list5 = list5.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
		}
		CAMShapeTool cAMShapeTool = CreateCAMShape(list2, list3, list4, list5);
		if (cAMShapeTool == null)
		{
			return null;
		}
		cAMShapeTool.UniqueID = UniqueID;
		cAMShapeTool.DrawingFillColor = DrawingFillColor;
		cAMShapeTool.Rotation = Rotation;
		cAMShapeTool.RotationAngle = RotationAngle;
		cAMShapeTool.RotationAngleAdjusted = RotationAngleAdjusted;
		cAMShapeTool.CloseShapesGeometry = null;
		cAMShapeTool.MarkingShapesGeometry = null;
		cAMShapeTool.OpenShapesGeometry = null;
		cAMShapeTool.CommonCutObjectsGeometry = null;
		return cAMShapeTool;
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		CloseShapeTool closeShapeTool = (CloseShapeTool)CAMShapeParam.ClosedShapeOuterLayer.Offset(offsetBy, isInsideOffset, closeShape.Clone() as CloseShapeTool, canResolveLoops);
		if (closeShapeTool == null)
		{
			return null;
		}
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		bool isInsideOffset2 = !isInsideOffset;
		for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
		{
			CloseShapeTool closeShapeTool2 = CAMShapeParam.ClosedShapeInnerObjects[i];
			if (closeShapeTool2.BoundingBox.Height.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001) || closeShapeTool2.BoundingBox.Width.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001))
			{
				continue;
			}
			if (Data == null && CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape)
			{
				closeShapeTool2.IsOuterShape = true;
			}
			else
			{
				closeShapeTool2.IsOuterShape = false;
			}
			CloseShapeTool closeShape2 = (CloseShapeTool)closeShapeTool2.Clone();
			IDrawObject drawObject = closeShapeTool2.Offset(offsetBy, isInsideOffset2, closeShape2, canResolveLoops: false);
			if (drawObject != null)
			{
				CAMShapeTool cAMShapeTool = new CAMShapeTool((drawObject as CloseShapeTool).CloseShapeParam.DrawingObjects);
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					list.Add((CloseShapeTool)drawObject);
				}
			}
		}
		CAMShapeTool camshapeTool_0 = New(Id, closeShapeTool, list, CAMShapeParam.MarkingShapes, CAMShapeParam.OpenShapes, CAMShapeParam.CommonCutObjects);
		camshapeTool_0.Id = Id;
		camshapeTool_0.UniqueID = UniqueID;
		camshapeTool_0.DrawingFillColor = DrawingFillColor;
		camshapeTool_0.Rotation = Rotation;
		camshapeTool_0.RotationAngle = RotationAngle;
		camshapeTool_0.RotationAngleAdjusted = RotationAngleAdjusted;
		if (_closeShapesGeometry == null)
		{
			camshapeTool_0.CloseShapesGeometry = null;
		}
		else
		{
			_closeShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.CloseShapesGeometry = CloseShapesGeometry.Clone();
			});
		}
		if (_markingShapesGeometry == null)
		{
			camshapeTool_0.MarkingShapesGeometry = null;
		}
		else
		{
			_markingShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.MarkingShapesGeometry = MarkingShapesGeometry.Clone();
			});
		}
		if (_openShapesGeometry == null)
		{
			camshapeTool_0.OpenShapesGeometry = null;
		}
		else
		{
			_openShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.OpenShapesGeometry = OpenShapesGeometry.Clone();
			});
		}
		if (_commonCutObjsGeometry == null)
		{
			camshapeTool_0.CommonCutObjectsGeometry = null;
		}
		else
		{
			_commonCutObjsGeometry.Dispatcher.EnsureUIThread(() =>
			{
				camshapeTool_0.CommonCutObjectsGeometry = CommonCutObjectsGeometry.Clone();
			});
		}
		CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool_0.Clone();
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		list2.Add(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer);
		List<CloseShapeTool> list3 = list2;
		list3.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.ToArray());
		CAMShapeTool cAMShapeTool3 = CreateCAMShapeV2(list3, cAMShapeTool2.CAMShapeParam.MarkingShapes, cAMShapeTool2.CAMShapeParam.OpenShapes, cAMShapeTool2.CAMShapeParam.CommonCutObjects);
		if (cAMShapeTool3 != null)
		{
			return camshapeTool_0;
		}
		return null;
	}

	public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
	{
		CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.GetLXDEntity(list, pointOnShape);
		});
		CAMShapeParam.ClosedShapeOuterLayer.GetLXDEntity(list, pointOnShape);
	}

	public CloseShapeTool OffsetPart(double double_0)
	{
		CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
		CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Offset(double_0, isInsideOffset: false, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, canResolveLoops: false);
		if (closeShapeTool == null)
		{
			return null;
		}
		if (!closeShapeTool.GeometryOffset.IsZero)
		{
			closeShapeTool.SetBoundingBox();
		}
		return closeShapeTool;
	}

	public CloseShapeTool OffsetPart(double double_0, bool bool_0)
	{
		if (!bool_0)
		{
			return OffsetPart(double_0);
		}
		CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
		CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.ReverseOffset(double_0, isInsideOffset: false, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, handleLoops: true);
		if (!closeShapeTool.GeometryOffset.IsZero)
		{
			closeShapeTool.SetBoundingBox();
		}
		return closeShapeTool;
	}

	public override EntityObject GetNetDXFEntity()
	{
		return null;
	}

	[ProtoAfterDeserialization]
	[OnDeserialized]
	private void method_38(StreamingContext streamingContext_0)
	{
		if (CommoncutGroupId == -1)
		{
			CommoncutGroupId = CommonConstants.DefaultCommonCutGroupId;
		}
	}

	[CompilerGenerated]
	private static void smethod_3(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_4(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_5(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private void method_39(IDrawObject idrawObject_0)
	{
		idrawObject_0.ShapeParam.AddOffset(GeometryOffset);
	}

	[CompilerGenerated]
	private static bool smethod_6(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is ArcTool;
	}

	[CompilerGenerated]
	private static bool smethod_7(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is ArcTool;
	}

	[CompilerGenerated]
	private static bool smethod_8(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CurveTool;
	}

	[CompilerGenerated]
	private static bool smethod_9(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CurveTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_10(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_11(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_12(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_13(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static bool smethod_14(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
	}

	[CompilerGenerated]
	private static bool smethod_16(Preview3DBevelHelper.PointsData pointsData_0)
	{
		return pointsData_0.ObjectType == CommonEnums.eShape.Point;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_17(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_18(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_19(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_20(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_21(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_22(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_23(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_24(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_25(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static double smethod_26(StreamGeometry streamGeometry_0)
	{
		return streamGeometry_0.Bounds.Width;
	}

	[CompilerGenerated]
	private static bool smethod_27(Preview3DBevelHelper.PointsData pointsData_0)
	{
		return pointsData_0.ObjectType == CommonEnums.eShape.Point;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_28(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_29(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_30(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static bool smethod_31(Preview3DBevelHelper.PointsData pointsData_0)
	{
		return pointsData_0.ObjectType == CommonEnums.eShape.Point;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_32(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_33(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_34(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private void method_40(IDrawObject idrawObject_0)
	{
		method_22(idrawObject_0);
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_35(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static void smethod_36(IDrawObject idrawObject_0)
	{
		ShapeHelper.DrawIDrawObject(idrawObject_0, CommonEnums.eDrawingColorType.LastCutEdge);
	}

	[CompilerGenerated]
	private void method_41(CloseShapeTool closeShapeTool_0)
	{
		method_33(closeShapeTool_0);
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_37(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static void smethod_38(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_39(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static void smethod_40(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static void smethod_41(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_42(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Area();
	}

	[CompilerGenerated]
	private static double smethod_43(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetNetArea();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_44(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_45(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_46(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}
}
