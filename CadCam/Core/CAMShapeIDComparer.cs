using System.Collections.Generic;

namespace SteelsCAM.CadCam;

public class CAMShapeIDComparer : IEqualityComparer<CAMShapeTool>
{
	public bool Equals(CAMShapeTool x, CAMShapeTool y)
	{
		if (object.ReferenceEquals(x, y))
		{
			return true;
		}
		if (!object.ReferenceEquals(x, null) && !object.ReferenceEquals(y, null))
		{
			return x.Id == y.Id;
		}
		return false;
	}

	public int GetHashCode(CAMShapeTool obj)
	{
		if (!object.ReferenceEquals(obj, null))
		{
			return obj.Id.GetHashCode();
		}
		return 0;
	}
}
