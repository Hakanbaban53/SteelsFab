using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class TextMarkParameters : IShapeParameter
{
	[ProtoMember(1, AsReference = true)]
	private List<CloseShapeTool> mCloseShapes = new List<CloseShapeTool>();

	[ProtoMember(2)]
	private UnitPoint _location = new UnitPoint(0.0, 0.0);

	[ProtoMember(3, AsReference = true)]
	private RemnantTextInputParam _textInputparam = new RemnantTextInputParam();

	public List<CloseShapeTool> TextMarkCloseShapes
	{
		get
		{
			return mCloseShapes;
		}
		set
		{
			mCloseShapes = value;
		}
	}

	public UnitPoint Location
	{
		get
		{
			return _location;
		}
		set
		{
			_location = value;
		}
	}

	public RemnantTextInputParam TextInputParameter
	{
		get
		{
			return _textInputparam;
		}
		set
		{
			_textInputparam = value;
		}
	}

	public override UnitPoint[] Points
	{
		get
		{
			List<UnitPoint> list = new List<UnitPoint>();
			list.AddRange(TextMarkCloseShapes.First().ShapeParam.Points);
			return list.ToArray();
		}
		set
		{
			throw new Exception("The method or operation is not implemented.");
		}
	}

	public TextMarkParameters(List<CloseShapeTool> markingCloseShapes, RemnantTextInputParam textInputParameter, UnitPoint locationPoint)
	{
		mCloseShapes = markingCloseShapes;
		_textInputparam = textInputParameter;
		_location = locationPoint;
	}

	public override void ChangeParameterOrder()
	{
		throw new NotImplementedException();
	}

	public override void SetPoint(int pointToChange, UnitPoint point)
	{
		throw new NotImplementedException();
	}

	public override void AddOffset(UnitPoint offset)
	{
		TextMarkCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.CloseShapeParam.AddOffset(offset);
		});
	}

	public override IShapeParameter CloneParameter()
	{
		List<CloseShapeTool> cloneShapes = new List<CloseShapeTool>();
		mCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			cloneShapes.Add(closeShapeTool_0.CloneWithSameId());
		});
		return new TextMarkParameters(cloneShapes, TextInputParameter, Location);
	}

	private List<CloseShapeTool> GetClonedCloseShapes(List<CloseShapeTool> closeShapes)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		if (closeShapes.IsNullOrEmpty())
		{
			return list;
		}
		foreach (CloseShapeTool closeShape in closeShapes)
		{
			list.Add(closeShape.Clone() as CloseShapeTool);
		}
		return list;
	}
}
