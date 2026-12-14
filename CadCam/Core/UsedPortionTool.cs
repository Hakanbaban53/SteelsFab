using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract]
public class UsedPortionTool : CAMShapeTool, IStaticObject
{
	[CompilerGenerated]
	private sealed class Class1414
	{
		public UsedPortionTool usedPortionTool_0;

		public Geometry geometry_0;

		public void method_0()
		{
			usedPortionTool_0._drawShapesGeometry = geometry_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1415
	{
		public UsedPortionTool usedPortionTool_0;

		public Geometry geometry_0;

		public void method_0()
		{
			usedPortionTool_0._closeShapesGeometryFrozen = geometry_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1416
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1417
	{
		public Geometry geometry_0;

		public UsedPortionTool usedPortionTool_0;

		public void method_0()
		{
			geometry_0 = usedPortionTool_0.CloseShapesGeometry.CloneCurrentValue();
		}
	}

	[CompilerGenerated]
	private sealed class Class1418
	{
		public UsedPortionTool usedPortionTool_0;

		public UsedPortionTool usedPortionTool_1;

		public void method_0()
		{
			usedPortionTool_0.DrawShapesGeometry = usedPortionTool_1._drawShapesGeometry.Clone();
		}

		public void method_1()
		{
			usedPortionTool_0.CloseShapesGeometryFrozen = usedPortionTool_1._closeShapesGeometryFrozen.Clone();
		}
	}

	private readonly object _geomSyncLock = new object();

	[NonSerialized]
	private Geometry _drawShapesGeometry;

	[NonSerialized]
	private Geometry _closeShapesGeometryFrozen;

	[ProtoMember(1, AsReference = true)]
	public List<IDrawObject> UsedIDrawObjs { get; set; }

	[ProtoMember(2)]
	public new bool IsSelected { get; set; }

	public Geometry DrawShapesGeometry
	{
		get
		{
			lock (_geomSyncLock)
			{
				if (_drawShapesGeometry == null)
				{
					_drawShapesGeometry = new PathGeometry(ShapeHelper.GetDiscontinousPathFigures(UsedIDrawObjs, bool_0: false, bool_1: false));
				}
				return _drawShapesGeometry;
			}
		}
		set
		{
			Application.Current.Dispatcher.EnsureUIThread(() =>
			{
				_drawShapesGeometry = value;
			});
		}
	}

	public Geometry CloseShapesGeometryFrozen
	{
		get
		{
			if (_closeShapesGeometryFrozen == null)
			{
				method_42();
			}
			return _closeShapesGeometryFrozen;
		}
		set
		{
			Application.Current.Dispatcher.EnsureUIThread(() =>
			{
				_closeShapesGeometryFrozen = value;
			});
		}
	}

	public UsedPortionTool()
	{
		DrawingFillColor = new BrushConverter().ConvertToString(Brushes.LightGray);
		ShapeParam = new CAMShapeParameter();
		UniqueID = IDrawObject.GenerateNewID("UsedPortion");
		UsedIDrawObjs = new List<IDrawObject>();
		IsSelected = false;
	}

	public override void Draw(ICanvas canvas)
	{
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
	}

	public override void Move(UnitPoint offSet)
	{
		UsedIDrawObjs.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(offSet);
		});
		base.Move(offSet);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		base.RotateShape(degree, referencePoint);
	}

	public new void UpdateShapeLocation()
	{
		Update();
	}

	public new void UpdateMeasurements()
	{
		Update();
	}

	public new void UpdateMeasurementsAndLocation()
	{
		Update();
	}

	public new void UpdateLocation()
	{
		Update();
	}

	private void Update()
	{
		base.UpdateMeasurementsAndLocation();
		CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry = null;
		_drawShapesGeometry = null;
		method_42();
	}

	public Geometry GetCloseShapesGeometry()
	{
		lock (_geomSyncLock)
		{
			Geometry geometry_0 = null;
			Dispatcher.CurrentDispatcher.EnsureUIThreadSync(() =>
			{
				geometry_0 = CloseShapesGeometry.CloneCurrentValue();
			});
			return geometry_0;
		}
	}

	protected override IDrawObject CloneMembers()
	{
		UsedPortionTool usedPortionTool_0 = new UsedPortionTool();
		usedPortionTool_0.UsedIDrawObjs = UsedIDrawObjs.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
		usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer = (CloseShapeTool)CAMShapeParam.ClosedShapeOuterLayer.Clone();
		usedPortionTool_0.ShowNodePoint = ShowNodePoint;
		usedPortionTool_0.Data = Data;
		usedPortionTool_0.ShapeName = ShapeName;
		usedPortionTool_0.UniqueID = IDrawObject.GenerateNewID("UsedPortion");
		usedPortionTool_0.OperationMode = OperationMode;
		usedPortionTool_0.GroupId = GroupId;
		usedPortionTool_0.Rotation = Rotation;
		usedPortionTool_0.RotationAngle = RotationAngle;
		usedPortionTool_0.DrawingFillColor = DrawingFillColor;
		usedPortionTool_0.DrawingOffset = DrawingOffset;
		if (_drawShapesGeometry == null)
		{
			usedPortionTool_0._drawShapesGeometry = null;
		}
		else
		{
			_drawShapesGeometry.Dispatcher.EnsureUIThread(() =>
			{
				usedPortionTool_0.DrawShapesGeometry = _drawShapesGeometry.Clone();
			});
		}
		if (_closeShapesGeometryFrozen == null)
		{
			usedPortionTool_0._closeShapesGeometryFrozen = null;
		}
		else
		{
			Dispatcher.CurrentDispatcher.EnsureUIThread(() =>
			{
				usedPortionTool_0.CloseShapesGeometryFrozen = _closeShapesGeometryFrozen.Clone();
			});
		}
		usedPortionTool_0.Id = Id;
		return usedPortionTool_0;
	}

	private void method_42()
	{
		if (CAMShapeParam.ClosedShapeOuterLayer != null && CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry != null)
		{
			_closeShapesGeometryFrozen = CAMShapeParam.ClosedShapeOuterLayer.CloseShapeGeometry.GetCurrentValueAsFrozen() as Geometry;
		}
	}

	[CompilerGenerated]
	private static IDrawObject smethod_48(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}
}
