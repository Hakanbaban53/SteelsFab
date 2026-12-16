using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class CloseShapeCuttingSequence
{
	[CompilerGenerated]
	private sealed class Class2521
	{
		public IEnumerable<BevelCuttingType> ienumerable_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			SetCloseShapeCuttingSequence(closeShapeTool_0, ienumerable_0);
		}
	}

	private static readonly List<BevelCuttingType> defaultCuttingDequence = new List<BevelCuttingType> { BevelCuttingType.Side };

	[ProtoMember(1)]
	private IEnumerable<BevelCuttingType> mBevelCuttingSequence = defaultCuttingDequence;

	public IEnumerable<BevelCuttingType> BevelCuttingSequence => mBevelCuttingSequence;

	private CloseShapeCuttingSequence(IEnumerable<BevelCuttingType> ienumerable_0)
	{
		mBevelCuttingSequence = ienumerable_0;
	}

	private void method_0(IEnumerable<BevelCuttingType> ienumerable_0)
	{
		mBevelCuttingSequence = ienumerable_0;
	}

	public bool IsEquals(IEnumerable<BevelCuttingType> ienumerable_0)
	{
		if (mBevelCuttingSequence == null && ienumerable_0 == null)
		{
			return true;
		}
		if (mBevelCuttingSequence != null && ienumerable_0 != null)
		{
			if (mBevelCuttingSequence.Count() == ienumerable_0.Count())
			{
				return mBevelCuttingSequence.SequenceEqual(ienumerable_0);
			}
			return false;
		}
		return false;
	}

	public CloseShapeCuttingSequence Clone()
	{
		return new CloseShapeCuttingSequence(BevelCuttingSequence.ToList());
	}

	public override string ToString()
	{
		string text = "";
		if (mBevelCuttingSequence.Count() > 0)
		{
			text = mBevelCuttingSequence.ElementAt(0).ToString();
			foreach (BevelCuttingType item in mBevelCuttingSequence.Skip(1))
			{
				text = text + " | " + item;
			}
		}
		else
		{
			text = "Not Defined";
		}
		return text;
	}

	public static bool IsNullOrEmpty(CloseShapeCuttingSequence closeShapeCuttingSequence_0)
	{
		if (closeShapeCuttingSequence_0 != null && closeShapeCuttingSequence_0.BevelCuttingSequence != null)
		{
			return closeShapeCuttingSequence_0.BevelCuttingSequence.Count() == 0;
		}
		return true;
	}

	public static CloseShapeCuttingSequence CreateDefaultInstance()
	{
		return new CloseShapeCuttingSequence(defaultCuttingDequence.ToList());
	}

	public static List<BevelCuttingType> GetDefaultBevelCuttingSequence()
	{
		return defaultCuttingDequence.ToList();
	}

	public static List<BevelCuttingType> GetBevelCuttingSequence(CloseShapeCuttingSequence closeShapeCuttingSequence_0)
	{
		if (IsNullOrEmpty(closeShapeCuttingSequence_0))
		{
			return GetDefaultBevelCuttingSequence();
		}
		return closeShapeCuttingSequence_0.BevelCuttingSequence.ToList();
	}

	public static void SetCloseShapeCuttingSequence(CloseShapeTool closeShapeTool_0, IEnumerable<BevelCuttingType> ienumerable_0)
	{
		if (closeShapeTool_0 != null)
		{
			if (closeShapeTool_0.CloseShapeCuttingSequence == null)
			{
				closeShapeTool_0.CloseShapeCuttingSequence = new CloseShapeCuttingSequence(ienumerable_0);
			}
			else
			{
				closeShapeTool_0.CloseShapeCuttingSequence.method_0(ienumerable_0);
			}
		}
	}

	public static void SetCloseShapeCuttingSequence(CAMShapeTool camshapeTool_0, IEnumerable<BevelCuttingType> ienumerable_0)
	{
		if (camshapeTool_0 != null)
		{
			SetCloseShapeCuttingSequence(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, ienumerable_0);
			camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				SetCloseShapeCuttingSequence(closeShapeTool_0, ienumerable_0);
			});
		}
	}
}
