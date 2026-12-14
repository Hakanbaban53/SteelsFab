using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class InsertTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2454
	{
		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2455
	{
		public int int_0;

		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return (int_0 = idrawObject_0.IsHitPoint(icanvas_0, unitPoint_0)) != -1;
		}
	}

	[CompilerGenerated]
	private sealed class Class2456
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2457
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	private static int int_0 = -1;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_3;

	public InsertParameter InsertParam => (InsertParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Insert;

	public override int MaxDrawingPoints
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	private InsertTool(InsertParameter insertParameter_0)
	{
		ShapeParam = new InsertParameter(insertParameter_0);
	}

	public static InsertTool GetInsert(InsertParameter insertParameter_0)
	{
		return new InsertTool(insertParameter_0);
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		InsertTool insert = GetInsert(InsertParam);
		insert.OperationMode = OperationMode;
		return insert;
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		throw new NotImplementedException();
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		foreach (IDrawObject insertObject in InsertParam.InsertObjects)
		{
			insertObject.DrawShape(colorType, canvas);
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		foreach (IDrawObject insertObject in InsertParam.InsertObjects)
		{
			insertObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		foreach (IDrawObject insertObject in InsertParam.InsertObjects)
		{
			insertObject.QuickDrawShape(canvas);
		}
	}

	public override string GetInfoAsString()
	{
		return $"Insert Block: {InsertParam.InsertObjects.Count} objects";
	}

	public override RectangleF GetRectangle()
	{
		return RectangleHelper.GetBoundingRectangle(InsertParam.InsertObjects);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_5(InsertParam.InsertObjects);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return InsertParam.InsertObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		int int_0 = -1;
		InsertParam.InsertObjects.Any((IDrawObject idrawObject_0) => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
		return int_0;
	}

	public override UnitPoint GetCenterPoint()
	{
		throw new NotImplementedException();
	}

	public DXFLibrary.Block GetDXFBlock()
	{
		DXFLibrary.Block block = new DXFLibrary.Block();
		block.SetName("*U" + int_0);
		block.SetHandle(int_0.ToString());
		block.SetLayer("Insert");
		foreach (IDrawObject insertObject in InsertParam.InsertObjects)
		{
			block.method_0(insertObject.GetDXFEntity());
		}
		block.data_1 = new DXFLibrary.Data(0, CommonEnums.eDXFSections.ENDBLK);
		return block;
	}

	public override Entity GetDXFEntity()
	{
		int_0++;
		string string_ = "*U" + int_0;
		return new DXFLibrary.Insert(string_, InsertParam.StartX, InsertParam.StartY, "0");
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return new UnitPoint[0];
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		foreach (IDrawObject insertObject in InsertParam.InsertObjects)
		{
			UnitPoint nearestPointOnShape = insertObject.GetNearestPointOnShape(referencePoint, type);
			if (!nearestPointOnShape.IsEmpty)
			{
				return nearestPointOnShape;
			}
		}
		return UnitPoint.Empty;
	}

	public override UnitPoint Minimum()
	{
		try
		{
			double double_ = InsertParam.InsertObjects.Min((IDrawObject idrawObject_0) => idrawObject_0.Minimum().XWhole);
			double double_2 = InsertParam.InsertObjects.Min((IDrawObject idrawObject_0) => idrawObject_0.Minimum().YWhole);
			return new UnitPoint(double_, double_2);
		}
		catch
		{
			return UnitPoint.Empty;
		}
	}

	public override UnitPoint Maximum()
	{
		try
		{
			double double_ = InsertParam.InsertObjects.Min((IDrawObject idrawObject_0) => idrawObject_0.Maximum().XWhole);
			double double_2 = InsertParam.InsertObjects.Min((IDrawObject idrawObject_0) => idrawObject_0.Maximum().YWhole);
			return new UnitPoint(double_, double_2);
		}
		catch
		{
			return UnitPoint.Empty;
		}
	}

	public override void Move(UnitPoint offSet)
	{
		InsertParam.InsertObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(offSet);
		});
		InsertParam.SetDirty(isDirty: true);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		InsertParam.InsertObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(degree, referencePoint);
		});
		InsertParam.SetDirty(isDirty: true);
	}

	public override EntityObject GetNetDXFEntity()
	{
		int_0++;
		netDxf.Entities.Insert insert = new netDxf.Entities.Insert(new netDxf.Blocks.Block("U" + int_0), new Vector2(InsertParam.StartX, InsertParam.StartY));
		insert.Layer = new netDxf.Tables.Layer("Insert");
		return insert;
	}

	[CompilerGenerated]
	private static double smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Minimum().XWhole;
	}

	[CompilerGenerated]
	private static double smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Minimum().YWhole;
	}

	[CompilerGenerated]
	private static double smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Maximum().XWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Maximum().YWhole;
	}
}
