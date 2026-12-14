using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SteelsCAM.CadCam;

[Serializable]
public partial class JointToolParameter : IShapeParameter
{
	[CompilerGenerated]
	private sealed class Class1387
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.ShapeParam.AddOffset(unitPoint_0);
		}
	}

	public override UnitPoint[] Points
	{
		get
		{
			List<UnitPoint> list = new List<UnitPoint>();
			for (int i = 0; i < mDrawingObjects.Count; i++)
			{
				list.AddRange(mDrawingObjects[i].ShapeParam.Points);
			}
			return list.ToArray();
		}
		set
		{
		}
	}

	public JointToolParameter()
	{
	}

	public JointToolParameter(IDrawObject idrawObject_0)
	{
		mDrawingObjects.Add(idrawObject_0);
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
	}

	public override void AddOffset(UnitPoint offset)
	{
		Parallel.ForEach(mDrawingObjects, (IDrawObject idrawObject_0) =>
		{
			idrawObject_0.ShapeParam.AddOffset(offset);
		});
		SetDirty(isDirty: true);
	}

	public override IShapeParameter CloneParameter()
	{
		throw new NotImplementedException();
	}

	public override void ChangeParameterOrder()
	{
		for (int i = 0; i < DrawingObjects.Count; i++)
		{
			DrawingObjects[i].ShapeParam.ChangeParameterOrder();
		}
	}
}
