using System.Collections.Generic;

namespace SteelsCAM.CadCam;

public class CAMShapeToolDataComparer : IEqualityComparer<CAMShapeTool>
{
	public bool Equals(CAMShapeTool x, CAMShapeTool y)
	{
		if (object.ReferenceEquals(x, y))
		{
			return true;
		}
		if (!object.ReferenceEquals(x, null) && !object.ReferenceEquals(y, null))
		{
			return x.Data.ToString() == y.Data.ToString();
		}
		return false;
	}

	public int GetHashCode(CAMShapeTool obj)
	{
		if (!object.ReferenceEquals(obj, null))
		{
			return obj.Data.GetHashCode();
		}
		return 0;
	}
}
