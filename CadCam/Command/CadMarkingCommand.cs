using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command;

public abstract class CadMarkingCommand : MarkingCommand
{
	[CompilerGenerated]
	private sealed class Class965
	{
		public CircleTool circle;

		public CadMarkingCommand cadMarkingCommand_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return cadMarkingCommand_0.IsMatching(unitPoint_0, circle.CircleParam.CenterPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class966
	{
		public CadMarkingCommand cadMarkingCommand_0;

		public CircleTool circle;

		public bool method_0(PointTool pointTool_0)
		{
			return cadMarkingCommand_0.IsMatching(pointTool_0.PointParam.Point, circle.CircleParam.CenterPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class967
	{
		public CadMarkingCommand cadMarkingCommand_0;

		public CircleTool circle;

		public bool method_0(LineTool lineTool_0)
		{
			return cadMarkingCommand_0.IsLineBelongToCircle(lineTool_0, circle);
		}
	}

	[CompilerGenerated]
	private static Func<CircleTool, double> func_0;

	public CadMarkingCommand(MarkingCommandArgs markingCommandArgs_0)
		: base(markingCommandArgs_0)
	{
	}

	protected List<CircleTool> GetDistinctCircles(List<CircleTool> list_0)
	{
		List<CircleTool> list = new List<CircleTool>();
		List<UnitPoint> list2 = new List<UnitPoint>();
		using IEnumerator<CircleTool> enumerator = list_0.OrderByDescending((CircleTool circleTool_0) => circleTool_0.CircleParam.Radius).GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<UnitPoint, bool> func = null;
			CircleTool circle = enumerator.Current;
			func = (UnitPoint unitPoint_0) => IsMatching(unitPoint_0, circle.CircleParam.CenterPoint);
			if (!list2.Any(func))
			{
				list.Add(circle);
				list2.Add(circle.CircleParam.CenterPoint);
			}
		}
		return list;
	}

	protected PointTool CheckMarkingWithCircle(CircleTool circleTool_0, List<PointTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		return list_0.FirstOrDefault((PointTool pointTool_0) => IsMatching(pointTool_0.PointParam.Point, circleTool_0.CircleParam.CenterPoint));
	}

	protected List<LineTool> GetCrossLinesOnCircle(CircleTool circleTool_0, List<LineTool> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		_ = circleTool_0.CircleParam.Radius;
		return list_0.Where((LineTool lineTool_0) => IsLineBelongToCircle(lineTool_0, circleTool_0)).ToList();
	}

	protected bool IsLineBelongToCircle(LineTool lineTool_1, CircleTool circleTool_0)
	{
		double double_ = circleTool_0.CircleParam.Radius * 2.0;
		if (!IsMatching(lineTool_1.LineParam.Length, double_))
		{
			return false;
		}
		UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		return IsMatching(unitPoint_, circleTool_0.CircleParam.CenterPoint);
	}

	protected bool IsSmallerThan(double double_0, double double_1)
	{
		return double_0.LessThanInPrecision(double_1, 2);
	}

	protected bool IsMatching(double double_0, double double_1)
	{
		return double_0.EqualsInPrecision(double_1, 2.0);
	}

	protected bool IsMatching(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		return unitPoint_1.IsConnected(unitPoint_2, 0.001);
	}

	public override List<IDrawObject> AddMark(IDrawObject drawObject)
	{
		throw new NotImplementedException();
	}

	[CompilerGenerated]
	private static double smethod_0(CircleTool circleTool_0)
	{
		return circleTool_0.CircleParam.Radius;
	}
}
