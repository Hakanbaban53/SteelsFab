using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class QuadrantMatrixHelper
{
	[CompilerGenerated]
	private sealed class Class1188
	{
		public Quadrant[] quadrant_0;

		public QuadrantDrawingObject quadrantDrawingObject_0;

		public List<Quadrant> list_0;

		public void method_0(int int_0)
		{
			Quadrant quadrant = list_0[int_0];
			RectangleF boundingBox = quadrant.GetBoundingBox();
			if (smethod_3(boundingBox, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair.StartPoint) || smethod_3(boundingBox, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair.EndPoint))
			{
				quadrant_0[int_0] = quadrant;
			}
		}
	}

	private const double double_0 = 100.0;

	private const double double_1 = 0.1;

	public static QuadrantMatrix DistributeDrawingObjects(double double_2, List<QuadrantDrawingObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return null;
		}
		RectangleF rectangleF_ = smethod_5(list_0);
		if (rectangleF_.IsEmpty)
		{
			return null;
		}
		QuadrantMatrix quadrantMatrix = smethod_0(rectangleF_);
		if (quadrantMatrix.Quadrants.IsNullOrEmpty())
		{
			return null;
		}
		smethod_1(double_2, quadrantMatrix.Quadrants, list_0);
		return quadrantMatrix;
	}

	public static Dictionary<string, Quadrant> GetSurroundingQuadrants(Quadrant quadrant_0, QuadrantMatrix quadrantMatrix_0)
	{
		Dictionary<string, Quadrant> dictionary = new Dictionary<string, Quadrant>();
		List<string> locationKeysOfSurroundingQuadrants = quadrant_0.Location.GetLocationKeysOfSurroundingQuadrants(quadrantMatrix_0.TotalRows, quadrantMatrix_0.TotalColumns);
		foreach (string item in locationKeysOfSurroundingQuadrants)
		{
			Quadrant value = null;
			if (quadrantMatrix_0.Quadrants.TryGetValue(item, out value))
			{
				dictionary.Add(item, value);
			}
		}
		return dictionary;
	}

	public static List<QuadrantDrawingObject> GetSurroundingQuadrantDrawingObjects(Dictionary<string, Quadrant> dictionary_0, Dictionary<string, object> dictionary_1)
	{
		List<QuadrantDrawingObject> list = new List<QuadrantDrawingObject>();
		foreach (Quadrant value in dictionary_0.Values)
		{
			if (value.IsProcessed || value.QuadrantDrawingObjects.IsNullOrEmpty())
			{
				continue;
			}
			foreach (QuadrantDrawingObject value2 in value.QuadrantDrawingObjects.Values)
			{
				if (!value2.CloseShapeData.IsLeftOverObject && !dictionary_1.ContainsKey(value2.Id))
				{
					dictionary_1.Add(value2.Id, null);
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public static List<QuadrantDrawingObject> GetSharedQuadrantDrawingObjects(Quadrant quadrant_0, QuadrantDrawingObject quadrantDrawingObject_0, Dictionary<string, object> dictionary_0)
	{
		if (quadrantDrawingObject_0.Quadrants.Count < 2)
		{
			return new List<QuadrantDrawingObject>();
		}
		Dictionary<string, QuadrantDrawingObject> dictionary = new Dictionary<string, QuadrantDrawingObject>();
		foreach (Quadrant quadrant in quadrantDrawingObject_0.Quadrants)
		{
			if (quadrant.IsProcessed || quadrant.QuadrantDrawingObjects.IsNullOrEmpty() || object.ReferenceEquals(quadrant, quadrant_0))
			{
				continue;
			}
			foreach (QuadrantDrawingObject value in quadrant.QuadrantDrawingObjects.Values)
			{
				if (!value.CloseShapeData.IsLeftOverObject && !dictionary_0.ContainsKey(value.Id) && !dictionary.ContainsKey(value.Id))
				{
					dictionary.Add(value.Id, value);
				}
			}
		}
		return dictionary.Values.ToList();
	}

	private static QuadrantMatrix smethod_0(RectangleF rectangleF_0)
	{
		Dictionary<string, Quadrant> dictionary = new Dictionary<string, Quadrant>();
		SizeF sizeF_ = smethod_6(rectangleF_0);
		int num = Convert.ToInt32(Math.Ceiling(rectangleF_0.Height / sizeF_.Height));
		int num2 = Convert.ToInt32(Math.Ceiling(rectangleF_0.Width / sizeF_.Width));
		double x = rectangleF_0.Location.X;
		double y = rectangleF_0.Location.Y;
		for (int i = 0; i < num; i++)
		{
			double double_ = y + (double)i * sizeF_.Height;
			for (int j = 0; j < num2; j++)
			{
				double double_2 = x + (double)j * sizeF_.Width;
				RectangleF rectangleF_1 = smethod_4(double_2, double_, sizeF_);
				Quadrant quadrant = new Quadrant(i, j, rectangleF_1);
				dictionary.Add(quadrant.Location.Key, quadrant);
			}
		}
		return new QuadrantMatrix(num, num2, dictionary);
	}

	private static void smethod_1(double double_2, Dictionary<string, Quadrant> dictionary_0, List<QuadrantDrawingObject> list_0)
	{
		List<Quadrant> list_1 = dictionary_0.Values.ToList();
		foreach (QuadrantDrawingObject item in list_0)
		{
			smethod_2(double_2, item, list_1);
		}
	}

	private static void smethod_2(double double_2, QuadrantDrawingObject quadrantDrawingObject_0, List<Quadrant> list_0)
	{
		Quadrant[] quadrant_0 = new Quadrant[list_0.Count];
		Parallel.For(0, list_0.Count, (int int_0) =>
		{
			Quadrant quadrant2 = list_0[int_0];
			RectangleF boundingBox = quadrant2.GetBoundingBox();
			if (smethod_3(boundingBox, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair.StartPoint) || smethod_3(boundingBox, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair.EndPoint))
			{
				quadrant_0[int_0] = quadrant2;
			}
		});
		bool flag = false;
		Quadrant[] array = quadrant_0;
		foreach (Quadrant quadrant in array)
		{
			if (quadrant != null)
			{
				flag = true;
				quadrant.AddObject(quadrantDrawingObject_0);
				quadrantDrawingObject_0.Quadrants.Add(quadrant);
			}
		}
		if (!flag)
		{
			throw new QuadrantDistributionException("Invalid - No quadrant is associated with this object.");
		}
	}

	private static bool smethod_3(RectangleF rectangleF_0, UnitPoint unitPoint_0)
	{
		return rectangleF_0.Contains(new PointF(unitPoint_0.XWhole, unitPoint_0.YWhole));
	}

	private static RectangleF smethod_4(double double_2, double double_3, SizeF sizeF_0)
	{
		return new RectangleF(double_2, double_3, sizeF_0.Width, sizeF_0.Height);
	}

	private static RectangleF smethod_5(List<QuadrantDrawingObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return RectangleF.Empty;
		}
		RectangleF rectangleF = list_0.First().BoundingBox;
		for (int i = 1; i < list_0.Count; i++)
		{
			RectangleF boundingBox = list_0[i].BoundingBox;
			if (!boundingBox.IsNaN)
			{
				rectangleF = RectangleF.Union(rectangleF, boundingBox);
			}
		}
		if (rectangleF.Width.EqualsInPrecision4(0.0))
		{
			rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, 100.0 * CommonConstants.MMScan, rectangleF.Height);
		}
		if (rectangleF.Height.EqualsInPrecision4(0.0))
		{
			rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, rectangleF.Width, 100.0 * CommonConstants.MMScan);
		}
		return rectangleF;
	}

	private static SizeF smethod_6(RectangleF rectangleF_0)
	{
		if (rectangleF_0.IsEmpty)
		{
			double num = 100.0 * CommonConstants.MMScan;
			return new SizeF(num, num);
		}
		double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
		double num2 = rectangleF_0.Height * 0.1;
		if (num2 < toleranceValue)
		{
			num2 = toleranceValue;
		}
		double num3 = rectangleF_0.Width * 0.1;
		if (num3 < toleranceValue)
		{
			num3 = toleranceValue;
		}
		return new SizeF(num3, num2);
	}
}
