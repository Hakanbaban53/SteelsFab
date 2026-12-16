#if !FULL_CADCAM
using System.Collections.Generic;
using System.IO;
#endif

namespace SteelsCAM.CadCam;

public abstract partial class IDrawObject
{
	public virtual void Move(UnitPoint offSet)
	{
#if FULL_CADCAM
		ShapeParam.AddOffset(offSet);
#else
		ShapeParam.Translate(offSet);
#endif
	}
}

public partial class CAMShapeTool
{
	public override void Move(UnitPoint offSet)
	{
		_drawingOffset += offSet;
		var shape = CAMShapeParam;
		shape.ClosedShapeOuterLayer?.Move(offSet);
		foreach (var contour in shape.ClosedShapeInnerObjects)
			contour.Move(offSet);
		foreach (var contour in shape.MarkingShapes)
			contour.Move(offSet);
		foreach (var contour in shape.OpenShapes)
			contour.Move(offSet);
		foreach (var commonCut in shape.CommonCutObjects)
			commonCut.Move(offSet);
		shape.ClosedShapeOuterLayer?.MoveBevelContours(offSet);
		foreach (var contour in shape.ClosedShapeInnerObjects)
			contour.MoveBevelContours(offSet);
	}
}

public partial class CloseShapeTool
{
	public override void Move(UnitPoint offSet)
	{
		GeometryOffset += offSet;
	}

	internal void MoveBevelContours(UnitPoint offset)
	{
#if FULL_CADCAM
		TopBevelCloseShape?.Move(offset);
		BottomBevelCloseShape?.Move(offset);
#else
		mTopBevelCloseShape?.Move(offset);
		mBottomBevelCloseShape?.Move(offset);
#endif
	}

#if !FULL_CADCAM
	internal IEnumerable<CloseShapeTool> StoredBevelContours()
	{
		if (mTopBevelCloseShape != null)
			yield return mTopBevelCloseShape;
		if (mBottomBevelCloseShape != null)
			yield return mBottomBevelCloseShape;
	}
#endif
}

public partial class JoinTool
{
	public override void Move(UnitPoint offset)
	{
#if FULL_CADCAM
		JointToolParameter.AddOffset(offset);
#else
		ShapeParam.Translate(offset);
#endif
	}
}

#if !FULL_CADCAM
public abstract partial class IShapeParameter
{
	internal virtual void Translate(UnitPoint offset) =>
		throw new InvalidDataException("The sheet contains contour parameters that cannot be translated.");
}

public partial class LineParameter
{
	internal override void Translate(UnitPoint offset)
	{
		mStartPoint += offset;
		mEndPoint += offset;
	}
}

public partial class ArcParameter
{
	internal override void Translate(UnitPoint offset)
	{
		mCenterPoint += offset;
		mStartPoint += offset;
		mEndPoint += offset;
	}
}

public partial class Arc3Parameter
{
	internal override void Translate(UnitPoint offset)
	{
		mP1 += offset;
		mP2 += offset;
		mP3 += offset;
		mCenterPoint += offset;
	}
}

public partial class CircleParameter
{
	internal override void Translate(UnitPoint offset) => mCenterPoint += offset;
}

public partial class EllipseParameter
{
	internal override void Translate(UnitPoint offset) => mCenterPoint += offset;
}

public partial class RectangleParameter
{
	internal override void Translate(UnitPoint offset)
	{
		mStartPoint += offset;
		mEndPoint += offset;
		mFirstPoint += offset;
		mSecondPoint += offset;
		PreviousPS += offset;
		PreviousPE += offset;
		PreviousPF += offset;
		PreviousPC += offset;
		if (_LineParameters != null)
			foreach (var line in _LineParameters)
				line.Translate(offset);
	}
}

public partial class PolyLineParameter
{
	internal override void Translate(UnitPoint offset)
	{
		for (int i = 0; i < mlstPolyLinePoints.Count; i++)
			mlstPolyLinePoints[i] += offset;
	}
}

public partial class JointToolParameter
{
	internal override void Translate(UnitPoint offset)
	{
		foreach (var shape in DrawingObjects)
			shape.Move(offset);
	}
}
#endif
