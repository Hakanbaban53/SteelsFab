using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace SteelsCAM.CadCam;

public class CamShapeHelper
{
	private static volatile CamShapeHelper camShapeHelper_0;

	private static object object_0 = new object();

	private bool bool_0;

	private Dictionary<string, object> dictionary_0;

	private Dictionary<string, CloseShapeTool> dictionary_1;

	[CompilerGenerated]
	private static Func<QuadrantDrawingObject, double> func_0;

	public static CamShapeHelper Instance
	{
		get
		{
			if (camShapeHelper_0 == null)
			{
				lock (object_0)
				{
					if (camShapeHelper_0 == null)
					{
						camShapeHelper_0 = new CamShapeHelper();
					}
				}
			}
			return camShapeHelper_0;
		}
	}

	private CamShapeHelper()
	{
	}

	public CamShapeTestResult IsCamShape(double double_0, List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, List<CloseShapeTool> list_2)
	{
		CamShapeTestResult camShapeTestResult = new CamShapeTestResult();
		if (list_0.IsNullOrEmpty())
		{
			return camShapeTestResult;
		}
		List<QuadrantDrawingObject> list = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCamShape, list_0.OfType<IDrawObject>().ToList());
		if (list.IsNullOrEmpty())
		{
			return camShapeTestResult;
		}
		list_0.Clear();
		Quadrant quadrant = QuadrantHelper.DistributeDrawingObjectsAccordingToQuadrants(double_0, list);
		if (quadrant == null)
		{
			return camShapeTestResult;
		}
		bool_0 = true;
		dictionary_1 = new Dictionary<string, CloseShapeTool>();
		dictionary_0 = new Dictionary<string, object>();
		method_0(quadrant);
		if (!bool_0)
		{
			return camShapeTestResult;
		}
		CAMShapeTool cAMShapeTool = method_7(dictionary_1.Values.ToList());
		if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			camShapeTestResult.IsPassed = true;
			camShapeTestResult.CamShape = cAMShapeTool;
			quadrant = null;
			dictionary_1 = null;
			dictionary_0 = null;
			return camShapeTestResult;
		}
		return camShapeTestResult;
	}

	private void method_0(Quadrant quadrant_0)
	{
		if (quadrant_0.HasChildQuadrants())
		{
			foreach (Quadrant childQuadrant in quadrant_0.ChildQuadrants)
			{
				if (!bool_0)
				{
					break;
				}
				method_0(childQuadrant);
			}
			return;
		}
		List<QuadrantDrawingObject> list_ = quadrant_0.QuadrantDrawingObjects.Values.OrderByDescending((QuadrantDrawingObject quadrantDrawingObject_0) => quadrantDrawingObject_0.CamShapeData.Area).ToList();
		bool_0 = method_1(list_);
	}

	private bool method_1(List<QuadrantDrawingObject> list_0)
	{
		QuadrantDrawingObject quadrantDrawingObject_;
		do
		{
			if (list_0.Count > 0)
			{
				quadrantDrawingObject_ = list_0[0];
				list_0.RemoveAt(0);
				continue;
			}
			return true;
		}
		while (method_2(quadrantDrawingObject_, list_0));
		return false;
	}

	private bool method_2(QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_0)
	{
		foreach (QuadrantDrawingObject item in list_0)
		{
			if (!method_3(quadrantDrawingObject_0, item))
			{
				return false;
			}
		}
		return true;
	}

	private bool method_3(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
	{
		Class1182 @class = method_6(quadrantDrawingObject_0, quadrantDrawingObject_1);
		if (method_5(@class.String_0) && method_5(@class.String_1))
		{
			if (quadrantDrawingObject_0.BoundingBox.IntersectsWith(quadrantDrawingObject_1.BoundingBox))
			{
				switch (method_4(quadrantDrawingObject_0.CamShapeData.CloseShape.CloseShapeGeometry, quadrantDrawingObject_1.CamShapeData.CloseShape.CloseShapeGeometry))
				{
				case IntersectionDetail.FullyInside:
					if (quadrantDrawingObject_0.CamShapeData.IsParentSet)
					{
						return false;
					}
					quadrantDrawingObject_0.CamShapeData.IsParentSet = true;
					quadrantDrawingObject_0.CamShapeData.CloseShape.SetParentCloseShape(quadrantDrawingObject_1.CamShapeData.CloseShape);
					break;
				case IntersectionDetail.FullyContains:
					if (quadrantDrawingObject_1.CamShapeData.IsParentSet)
					{
						return false;
					}
					quadrantDrawingObject_1.CamShapeData.IsParentSet = true;
					quadrantDrawingObject_1.CamShapeData.CloseShape.SetParentCloseShape(quadrantDrawingObject_0.CamShapeData.CloseShape);
					break;
				case IntersectionDetail.NotCalculated:
				case IntersectionDetail.Empty:
				case IntersectionDetail.Intersects:
					return false;
				}
				if (!dictionary_1.ContainsKey(quadrantDrawingObject_0.Id))
				{
					dictionary_1.Add(quadrantDrawingObject_0.Id, quadrantDrawingObject_0.CamShapeData.CloseShape);
				}
				if (!dictionary_1.ContainsKey(quadrantDrawingObject_1.Id))
				{
					dictionary_1.Add(quadrantDrawingObject_1.Id, quadrantDrawingObject_1.CamShapeData.CloseShape);
				}
			}
			dictionary_0.Add(@class.String_0, null);
			dictionary_0.Add(@class.String_1, null);
			return true;
		}
		return true;
	}

	private IntersectionDetail method_4(Geometry geometry_0, Geometry geometry_1)
	{
		return geometry_0.FillContainsWithDetail(geometry_1);
	}

	private bool method_5(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		if (!dictionary_0.IsNullOrEmpty() && dictionary_0.ContainsKey(string_0))
		{
			return false;
		}
		return true;
	}

	private Class1182 method_6(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1)
	{
		string id = quadrantDrawingObject_0.Id;
		string id2 = quadrantDrawingObject_1.Id;
		return new Class1182($"{id}|{id2}", $"{id2}|{id}");
	}

	private CAMShapeTool method_7(List<CloseShapeTool> list_0)
	{
		bool flag = false;
		CAMShapeTool cAMShapeTool = new CAMShapeTool();
		foreach (CloseShapeTool item in list_0)
		{
			if (item.GetParentCloseShapeCount() == 0)
			{
				if (flag)
				{
					return null;
				}
				flag = true;
				cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = item;
			}
			else
			{
				cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(item);
			}
		}
		return cAMShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_0(QuadrantDrawingObject quadrantDrawingObject_0)
	{
		return quadrantDrawingObject_0.CamShapeData.Area;
	}
}
