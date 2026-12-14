using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ExceptionHandling;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public class Utils
{
	public class PerimeterDetail
	{
		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private double double_1;

		[CompilerGenerated]
		private double double_2;

		[CompilerGenerated]
		private double double_3;

		public double CuttingPerimeter
		{
			[CompilerGenerated]
			get
			{
				return double_0;
			}
			[CompilerGenerated]
			set
			{
				double_0 = value;
			}
		}

		public double MarkingPerimeter
		{
			[CompilerGenerated]
			get
			{
				return double_1;
			}
			[CompilerGenerated]
			set
			{
				double_1 = value;
			}
		}

		public double OpenPerimeter
		{
			[CompilerGenerated]
			get
			{
				return double_2;
			}
			[CompilerGenerated]
			set
			{
				double_2 = value;
			}
		}

		public double ExtraPerimeter
		{
			[CompilerGenerated]
			get
			{
				return double_3;
			}
			[CompilerGenerated]
			set
			{
				double_3 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2580
	{
		public Dictionary<string, RectangleF> dictionary_0;

		public double method_0(CloseShapeTool closeShapeTool_0)
		{
			return dictionary_0[closeShapeTool_0.Id].Area();
		}
	}

	[CompilerGenerated]
	private sealed class Class2581
	{
		public Dictionary<string, RectangleF> dictionary_0;

		public double method_0(CloseShapeTool closeShapeTool_0)
		{
			return dictionary_0[closeShapeTool_0.Id].Area();
		}
	}

	[CompilerGenerated]
	private sealed class Class2582
	{
		public List<CloseShapeTool> list_0;

		public CAMShapeToolOptions camshapeToolOptions_0;
	}

	[CompilerGenerated]
	private sealed class Class2583
	{
		public Class2582 class2582_0;

		public CloseShapeTool closeShapeTool_0;

		public void method_0(int int_0, ParallelLoopState parallelLoopState_0)
		{
			CloseShapeTool closeShapeTool = class2582_0.list_0[int_0];
			if (!closeShapeTool_0.CurrentLocation.IntersectsWith(closeShapeTool.CurrentLocation))
			{
				return;
			}
			try
			{
				if (closeShapeTool_0.IsIntersectWithAndSetParent(closeShapeTool, bool_0: true, class2582_0.camshapeToolOptions_0))
				{
					parallelLoopState_0.Stop();
				}
			}
			catch
			{
				parallelLoopState_0.Stop();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2584
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !closeShapeTool_0.IsPointInside(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2585
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.Id == camshapeTool_0.Id;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2586
	{
		public Class2585 class2585_0;

		public LeadPoint leadPoint_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}

		public bool method_2(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2587
	{
		public Class2586 class2586_0;

		public Class2585 class2585_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2588
	{
		public Class2586 class2586_0;

		public Class2585 class2585_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2589
	{
		public List<LeadPoint> list_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!list_0.Contains(leadPoint_0) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.Id == camshapeTool_0.Id;
			}
			return false;
		}

		public bool method_1(IPartInfo ipartInfo_0)
		{
			if (ipartInfo_0 is SinglePartInfo)
			{
				return ipartInfo_0.Part.FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString());
			}
			return false;
		}

		public bool method_2(KeyValuePair<string, int> keyValuePair_0)
		{
			return keyValuePair_0.Key == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2590
	{
		public Class2589 class2589_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.OriginalDrawObject.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture);
		}
	}

	[CompilerGenerated]
	private sealed class Class2591
	{
		public Class2589 class2589_0;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2592
	{
		public double double_0;
	}

	[CompilerGenerated]
	private sealed class Class2593
	{
		public Class2592 class2592_0;

		public IDrawObject idrawObject_0;

		public void method_0(IDrawObject idrawObject_1)
		{
			class2592_0.double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2594
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			if (ipartInfo_0 is SinglePartInfo)
			{
				return ipartInfo_0.Part.FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString());
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2595
	{
		public Class2594 class2594_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2596
	{
		public Class2595 class2595_0;

		public Class2594 class2594_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}

		public bool method_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Part.Id == camshapeTool_0.Id;
		}

		public bool method_2(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2597
	{
		public Class2596 class2596_0;

		public Class2595 class2595_0;

		public Class2594 class2594_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2598
	{
		public Class2596 class2596_0;

		public Class2595 class2595_0;

		public Class2594 class2594_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(KeyValuePair<IPartInfo, int> keyValuePair_0)
		{
			return keyValuePair_0.Key.Part == camshapeTool_0;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2599
	{
		public Class2598 class2598_0;

		public Class2596 class2596_0;

		public Class2595 class2595_0;

		public Class2594 class2594_0;

		public CloseShapeTool closeShapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.OriginalDrawObject.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture);
		}

		public bool method_1(CloseShapeTool closeShapeTool_1)
		{
			return closeShapeTool_1.FamilyId.Equals(closeShapeTool_0.FamilyId);
		}
	}

	[CompilerGenerated]
	private sealed class Class2600
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2601
	{
		public Class2600 class2600_0;

		public LeadPoint leadPoint_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}

		public bool method_2(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2602
	{
		public Class2601 class2601_0;

		public Class2600 class2600_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2603
	{
		public Class2601 class2601_0;

		public Class2600 class2600_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2604
	{
		public Class2601 class2601_0;

		public Class2600 class2600_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2605
	{
		public Class2601 class2601_0;

		public Class2600 class2600_0;

		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2606
	{
		public List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}

		public bool method_1(LeadPoint leadPoint_0)
		{
			return !list_0.Contains(leadPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2607
	{
		public Class2606 class2606_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}

		public bool method_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			if (autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null)
			{
				return autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(camshapeTool_0.UniqueID);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2608
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}

		public bool method_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Part.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2609
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2610
	{
		public Class2609 class2609_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}

		public bool method_1(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Part.Id == camshapeTool_0.Id;
		}
	}

	[CompilerGenerated]
	private sealed class Class2611
	{
		public double double_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			double_0 += CalculatePerimeter(idrawObject_0);
		}
	}

	private static long long_0 = DateTime.Now.Ticks;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_1;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_2;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_0;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_3;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_4;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_5;

	[CompilerGenerated]
	private static Func<LeadPoint, double> func_6;

	[CompilerGenerated]
	private static Func<LeadPoint, double> func_7;

	[CompilerGenerated]
	private static Func<LeadPoint, string> func_8;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_9;

	[CompilerGenerated]
	private static Func<LeadPoint, IEnumerable<IDrawObject>> func_10;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_11;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_12;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_13;

	[CompilerGenerated]
	private static Func<LeadPoint, double> func_14;

	[CompilerGenerated]
	private static Func<LeadPoint, double> func_15;

	[CompilerGenerated]
	private static Func<LeadPoint, string> func_16;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IEnumerable<IDrawObject>> func_17;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_18;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_19;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_20;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_21;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_22;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_23;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_24;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_25;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_26;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_27;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_28;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_29;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_30;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_31;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_32;

	[CompilerGenerated]
	private static Func<IPartInfo, bool> func_33;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_34;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_35;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_36;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_37;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_38;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_39;

	public static string GenerateNewID()
	{
		return Convert.ToBase64String(BitConverter.GetBytes(Interlocked.Increment(ref long_0)));
	}

	public static bool IsEqual(double double_0, double double_1, double double_2)
	{
		return Math.Abs(double_0 - double_1) <= double_2;
	}

	[Obsolete("not used anymore")]
	public static void CheckInsterSectionAndSetParent(List<CloseShapeTool> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			int num = 0;
			for (num = 0; num < list_0.Count; num++)
			{
				if (i != num && list_0[i].BoundingBox.IntersectsWith(list_0[num].BoundingBox) && list_0[i].IsIntersectWithAndSetParent(list_0[num], bool_0: true))
				{
					Tracing.WriteLine(101, "++++++++++++ Interscation found for follwing");
					Tracing.WriteLine(101, list_0[i].GetInfoAsString());
					Tracing.WriteLine(101, list_0[num].GetInfoAsString());
					Tracing.WriteLine(101, "++++++++++++++++");
					List<IDrawObject> list = new List<IDrawObject>();
					list.Add(list_0[i]);
					list.Add(list_0[num]);
					List<IDrawObject> list_1 = list;
					CCException.ThrowException("PROBLEM_IN_CREATING_CAM_SHAPE", list_1);
				}
			}
		}
	}

	[Obsolete("not used anymore")]
	public static void CheckInsterSectionAndSetParentExtended(List<CloseShapeTool> list_0)
	{
		if (list_0.Count <= 500)
		{
			CheckInsterSectionAndSetParentExtended_Heuristically(list_0);
		}
		else
		{
			CheckInsterSectionAndSetParentExtended_NearestNeighbour(list_0);
		}
	}

	[Obsolete("not used anymore")]
	public static void CheckInsterSectionAndSetParentExtended_Heuristically(List<CloseShapeTool> list_0)
	{
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.ClearParentObjects();
		});
		if (list_0.Count == 1)
		{
			return;
		}
		Dictionary<string, RectangleF> dictionary_0 = new Dictionary<string, RectangleF>();
		foreach (CloseShapeTool item in list_0)
		{
			dictionary_0.Add(item.Id, item.BoundingBox);
		}
		list_0 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => dictionary_0[closeShapeTool_0.Id].Area()).ToList();
		int count = list_0.Count;
		for (int num = 0; num < count; num++)
		{
			CloseShapeTool closeShapeTool = list_0[num];
			for (int num2 = num + 1; num2 < count; num2++)
			{
				CloseShapeTool closeShapeTool2 = list_0[num2];
				if (dictionary_0[closeShapeTool.Id].IntersectsWith(dictionary_0[closeShapeTool2.Id]) && closeShapeTool.IsIntersectWithAndSetParent(closeShapeTool2, bool_0: true))
				{
					Tracing.WriteLine(101, "++++++++++++ Intersection found for following");
					Tracing.WriteLine(101, closeShapeTool.GetInfoAsString());
					Tracing.WriteLine(101, closeShapeTool2.GetInfoAsString());
					Tracing.WriteLine(101, "++++++++++++++++");
					List<IDrawObject> list = new List<IDrawObject>();
					list.Add(closeShapeTool);
					list.Add(closeShapeTool2);
					List<IDrawObject> list_1 = list;
					CCException.ThrowException("PROBLEM_IN_CREATING_CAM_SHAPE", list_1);
				}
			}
		}
	}

	[Obsolete("not used anymore")]
	public static void CheckInsterSectionAndSetParentExtended_NearestNeighbour(List<CloseShapeTool> list_0)
	{
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.ClearParentObjects();
		});
		if (list_0.Count == 1)
		{
			return;
		}
		Dictionary<string, RectangleF> dictionary_0 = new Dictionary<string, RectangleF>();
		double num = 0.0001;
		RTreeNode[] array = new RTreeNode[list_0.Count];
		for (int num2 = 0; num2 < list_0.Count; num2++)
		{
			CloseShapeTool closeShapeTool = list_0[num2];
			RectangleF boundingBox = closeShapeTool.BoundingBox;
			RTreeNode rTreeNode = new RTreeNode(closeShapeTool, new Envelope(Math.Floor(boundingBox.Left / num), Math.Floor(boundingBox.Top / num), Math.Floor(boundingBox.Right / num), Math.Floor(boundingBox.Bottom / num)));
			array[num2] = rTreeNode;
			dictionary_0.Add(closeShapeTool.Id, boundingBox);
		}
		RTree rTree = new RTree();
		rTree.Insert(array);
		list_0 = list_0.OrderByDescending((CloseShapeTool closeShapeTool_0) => dictionary_0[closeShapeTool_0.Id].Area()).ToList();
		for (int num3 = 0; num3 < list_0.Count; num3++)
		{
			CloseShapeTool closeShapeTool2 = list_0[num3];
			List<RTreeNode> list = rTree.SearchIntersecting(closeShapeTool2.RTreeNode.Envelope).ToList();
			if (list.Count <= 0)
			{
				continue;
			}
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				CloseShapeTool closeShapeTool3 = list_0[num4];
				if (!(closeShapeTool2.Id == closeShapeTool3.Id) && closeShapeTool2.IsIntersectWithAndSetParent(closeShapeTool3, bool_0: true))
				{
					Tracing.WriteLine(101, "++++++++++++ Intersection found for following");
					Tracing.WriteLine(101, closeShapeTool2.GetInfoAsString());
					Tracing.WriteLine(101, closeShapeTool3.GetInfoAsString());
					Tracing.WriteLine(101, "++++++++++++++++");
					List<IDrawObject> list2 = new List<IDrawObject>();
					list2.Add(closeShapeTool2);
					list2.Add(closeShapeTool3);
					List<IDrawObject> list_1 = list2;
					CCException.ThrowException("PROBLEM_IN_CREATING_CAM_SHAPE", list_1);
				}
			}
		}
		list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.RTreeNode = null;
		});
	}

	public static void CheckInsterSectionAndSetParentQuick(List<CloseShapeTool> list_0, CAMShapeToolOptions camshapeToolOptions_0 = null)
	{
		list_0 = list_0.OrderByDescending((CloseShapeTool closeShapeTool) => closeShapeTool.BoundingBox.Area()).ToList();
		list_0.ForEach((CloseShapeTool closeShapeTool) =>
		{
			closeShapeTool.ClearParentObjects();
		});
		int count = list_0.Count;
		for (int num = 0; num < count; num++)
		{
			CloseShapeTool closeShapeTool_0 = list_0[num];
			Parallel.For(num + 1, count, (int int_0, ParallelLoopState parallelLoopState_0) =>
			{
				CloseShapeTool closeShapeTool = list_0[int_0];
				if (!closeShapeTool_0.CurrentLocation.IntersectsWith(closeShapeTool.CurrentLocation))
				{
					return;
				}
				try
				{
					if (closeShapeTool_0.IsIntersectWithAndSetParent(closeShapeTool, bool_0: true, camshapeToolOptions_0))
					{
						parallelLoopState_0.Stop();
					}
				}
				catch
				{
					parallelLoopState_0.Stop();
				}
			});
		}
	}

	[Obsolete("not used anymore")]
	public static void CheckInsterSectionAndSetParentExtendedQuickly(List<CloseShapeTool> list_0)
	{
		int num = list_0.Count - 1;
		for (int i = 0; i < num; i++)
		{
			CloseShapeTool closeShapeTool = list_0[i];
			for (int j = i + 1; j <= num; j++)
			{
				CloseShapeTool closeShapeTool2 = list_0[j];
				if (closeShapeTool.CurrentLocation.IntersectsWith(closeShapeTool2.CurrentLocation) && closeShapeTool.IsIntersectWithAndSetParent(closeShapeTool2, bool_0: true))
				{
					Tracing.WriteLine(101, "++++++++++++ Interscation found for follwing");
					Tracing.WriteLine(101, closeShapeTool.GetInfoAsString());
					Tracing.WriteLine(101, closeShapeTool2.GetInfoAsString());
					Tracing.WriteLine(101, "++++++++++++++++");
					List<IDrawObject> list = new List<IDrawObject>();
					list.Add(closeShapeTool);
					list.Add(closeShapeTool2);
					List<IDrawObject> list_1 = list;
					CCException.ThrowException("PROBLEM_IN_CREATING_CAM_SHAPE", list_1);
				}
			}
		}
	}

	public static CommonEnums.eIntersectionResult IsIntersect(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
	{
		double num = 0.0;
		UnitPoint unitPoint = default;
		UnitPoint unitPoint2 = default;
		bool flag = false;
		bool flag2 = false;
		PolyLineTool polyLine = closeShapeTool_1.GetPolyLine();
		UnitPoint[] points = polyLine.ShapeParam.Points;
		PolyLineTool polyLine2 = closeShapeTool_0.GetPolyLine();
		UnitPoint[] points2 = polyLine2.ShapeParam.Points;
		int num2 = 0;
		while (true)
		{
			if (num2 < points2.Length)
			{
				UnitPoint unitPoint3 = points2[num2];
				num = 0.0;
				for (int i = 0; i < points.Length; i++)
				{
					unitPoint.X = points[i].X - unitPoint3.X;
					unitPoint.Y = points[i].Y - unitPoint3.Y;
					unitPoint2.X = points[(i + 1) % points.Length].X - unitPoint3.X;
					unitPoint2.Y = points[(i + 1) % points.Length].Y - unitPoint3.Y;
					num += HitUtil.Angle2D(unitPoint.X, unitPoint.Y, unitPoint2.X, unitPoint2.Y);
				}
				if (Math.Abs(num) < Math.PI)
				{
					flag2 = true;
					if (flag)
					{
						return CommonEnums.eIntersectionResult.IsIntersect;
					}
				}
				else
				{
					flag = true;
					if (flag2)
					{
						break;
					}
				}
				num2++;
				continue;
			}
			if (flag && flag2)
			{
				return CommonEnums.eIntersectionResult.IsIntersect;
			}
			if (flag)
			{
				return CommonEnums.eIntersectionResult.IsInSide;
			}
			if (flag2)
			{
				return CommonEnums.eIntersectionResult.NotIntersect;
			}
			return CommonEnums.eIntersectionResult.NotIntersect;
		}
		return CommonEnums.eIntersectionResult.IsIntersect;
	}

	public static bool IsShapeInsideSheet(IDrawObject idrawObject_0, WPFCamCanvas wpfcamCanvas_0)
	{
		RectangleF canvasRect = wpfcamCanvas_0.CanvasRect;
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(canvasRect.X + wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin, canvasRect.Y + wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin), new UnitPoint(canvasRect.X + canvasRect.Width - wpfcamCanvas_0.ConfigurationSettings.SheetRightMargin, canvasRect.Y + canvasRect.Height - wpfcamCanvas_0.ConfigurationSettings.SheetTopMargin)));
		return rectangle.GetRectangle().Contains(idrawObject_0.GetBoundingBox());
	}

	public static bool IsShapeOutOfSheet(IDrawObject idrawObject_0, WPFCamCanvas wpfcamCanvas_0)
	{
		RectangleF canvasRect = wpfcamCanvas_0.CanvasRect;
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(canvasRect.X + wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin, canvasRect.Y + wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin), new UnitPoint(canvasRect.X + canvasRect.Width - wpfcamCanvas_0.ConfigurationSettings.SheetRightMargin, canvasRect.Y + canvasRect.Height - wpfcamCanvas_0.ConfigurationSettings.SheetTopMargin)));
		CloseShapeTool closeShapeTool_0 = CloseShapeTool.GetClosedShape(new CloseShapeParameter(rectangle));
		UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
		return polylinePoints.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointInside(unitPoint_0));
	}

	public static bool IsPartOutOfSheet(CloseShapeTool closeShapeTool_0, WPFCamCanvas wpfcamCanvas_0)
	{
		RectangleF rectangleF = new RectangleF(wpfcamCanvas_0.CanvasRect.X + wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin, wpfcamCanvas_0.CanvasRect.Y + wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin, wpfcamCanvas_0.CanvasRect.X + wpfcamCanvas_0.CanvasRect.Width - wpfcamCanvas_0.ConfigurationSettings.SheetRightMargin, wpfcamCanvas_0.CanvasRect.Y + wpfcamCanvas_0.CanvasRect.Height - wpfcamCanvas_0.ConfigurationSettings.SheetTopMargin);
		RectangleF boundingBox = closeShapeTool_0.BoundingBox;
		boundingBox.Inflate(0.0 - WPFManualNesting.DistanceBetweenShapes, 0.0 - WPFManualNesting.DistanceBetweenShapes);
		return !rectangleF.Contains(boundingBox);
	}

	public static bool IsPartOutOfSheet(RectangleF rectangleF_0, WPFCamCanvas wpfcamCanvas_0)
	{
		double double_ = wpfcamCanvas_0.CanvasRect.X + wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin;
		double double_2 = wpfcamCanvas_0.CanvasRect.Y + wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin;
		double double_3 = wpfcamCanvas_0.CanvasRect.Width - wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin - wpfcamCanvas_0.ConfigurationSettings.SheetRightMargin;
		double double_4 = wpfcamCanvas_0.CanvasRect.Height - wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin - wpfcamCanvas_0.ConfigurationSettings.SheetTopMargin;
		return !new RectangleF(double_, double_2, double_3, double_4).ContainsIn4Precision(rectangleF_0);
	}

	public static bool IsInsideSheet(RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
	{
		return rectangleLight_1.ContainsIn4Precision(ref rectangleLight_0);
	}

	public static bool IsXValueInsideCanvas(WPFCamCanvas wpfcamCanvas_0, double double_0)
	{
		double num = wpfcamCanvas_0.CanvasRect.X + wpfcamCanvas_0.ConfigurationSettings.SheetLeftMargin;
		double num2 = wpfcamCanvas_0.CanvasRect.X + wpfcamCanvas_0.CanvasRect.Width - wpfcamCanvas_0.ConfigurationSettings.SheetRightMargin;
		if (double_0 >= num)
		{
			return double_0 <= num2;
		}
		return false;
	}

	public static bool IsYValueInsideCanvas(WPFCamCanvas wpfcamCanvas_0, double double_0)
	{
		double num = wpfcamCanvas_0.CanvasRect.Y + wpfcamCanvas_0.ConfigurationSettings.SheetTopMargin;
		double num2 = wpfcamCanvas_0.CanvasRect.Y + wpfcamCanvas_0.CanvasRect.Height - wpfcamCanvas_0.ConfigurationSettings.SheetBottomMargin;
		if (double_0 >= num)
		{
			return double_0 <= num2;
		}
		return false;
	}

	public static bool IsPointOutOfSheet(UnitPoint unitPoint_0)
	{
		RectangleF rectangleF = new RectangleF(new PointF(0.0, 0.0), new SizeF(Configuration.GetConfiguration().SheetWidth, Configuration.GetConfiguration().SheetHeight));
		RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF.X, rectangleF.Y), new UnitPoint(rectangleF.X + rectangleF.Width, rectangleF.Y + rectangleF.Height)));
		CloseShapeTool closedShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(rectangle));
		return closedShape.IsPointInside(unitPoint_0);
	}

	public static bool IsInsideCAMshapes()
	{
		return false;
	}

	public static CommonEnums.eRotationDirection VerticesDirection(PolyLineTool polyLineTool_0)
	{
		UnitPoint[] points = polyLineTool_0.PolyLineParam.Points;
		int num = points.Length;
		UnitPoint[] array = new UnitPoint[num];
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			ref UnitPoint reference = ref array[i];
			reference = points[i];
		}
		for (int j = 0; j < array.Length; j++)
		{
			double x = array[j].X;
			double y = array[j].Y;
			int num3 = ((array.Length - 1 != j) ? (j + 1) : 0);
			double x2 = array[num3].X;
			double y2 = array[num3].Y;
			num2 = num2 + x * y2 - y * x2;
		}
		if (num2 < 0.0)
		{
			return CommonEnums.eRotationDirection.CW;
		}
		return CommonEnums.eRotationDirection.CCW;
	}

	public static double GetMinX(UnitPoint[] unitPoint_0)
	{
		double x = unitPoint_0[0].X;
		for (int i = 1; i < unitPoint_0.Length; i++)
		{
			if (x > unitPoint_0[i].X)
			{
				x = unitPoint_0[i].X;
			}
		}
		return x;
	}

	public static double GetMaxX(UnitPoint[] unitPoint_0)
	{
		double x = unitPoint_0[0].X;
		for (int i = 1; i < unitPoint_0.Length; i++)
		{
			if (x < unitPoint_0[i].X)
			{
				x = unitPoint_0[i].X;
			}
		}
		return x;
	}

	public static double GetMinY(UnitPoint[] unitPoint_0)
	{
		double y = unitPoint_0[0].Y;
		for (int i = 1; i < unitPoint_0.Length; i++)
		{
			if (y > unitPoint_0[i].Y)
			{
				y = unitPoint_0[i].Y;
			}
		}
		return y;
	}

	public static double GetMaxY(UnitPoint[] unitPoint_0)
	{
		double y = unitPoint_0[0].Y;
		for (int i = 1; i < unitPoint_0.Length; i++)
		{
			if (y < unitPoint_0[i].Y)
			{
				y = unitPoint_0[i].Y;
			}
		}
		return y;
	}

	public static IDrawObject FindObjectTypeInList(IDrawObject idrawObject_0, List<IDrawObject> list_0, Type type_0)
	{
		foreach (IDrawObject item in list_0)
		{
			if (!object.ReferenceEquals(idrawObject_0, item) && item.GetType() == type_0)
			{
				return item;
			}
		}
		return null;
	}

	public static List<UnitPoint> GetPolyBezierCurvePoints(List<UnitPoint> list_0, bool bool_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		if (list_0.Count < 2)
		{
			return list;
		}
		List<UnitPoint> list2 = new List<UnitPoint>();
		for (int i = 0; i < list_0.Count; i++)
		{
			list2.Add(list_0[i]);
		}
		double[] array = new double[list2.Count];
		double[] array2 = new double[list2.Count];
		int num = list2.Count - 1;
		int num2 = 0;
		for (int j = 0; j <= num; j++)
		{
			num2 = num - j;
			array[j] = list2[j].X * (double)smethod_0(num) / (double)(smethod_0(j) * smethod_0(num2));
			array2[j] = list2[j].Y * (double)smethod_0(num) / (double)(smethod_0(j) * smethod_0(num2));
		}
		double num3 = list2[0].X - 1.0;
		double num4 = list2[0].Y - 1.0;
		double num5 = 0.0;
		double num6 = 1.0;
		_ = list2[0].X;
		_ = list2[0].Y;
		double num7 = 0.0;
		double num8 = 1.1;
		for (; num5 <= 1.0; num5 += num6)
		{
			double num9 = 0.0;
			double num10 = 0.0;
			for (int k = 0; k <= num; k++)
			{
				num7 = Math.Pow(1.0 - num5, num - k) * Math.Pow(num5, k);
				num9 += array[k] * num7;
				num10 += array2[k] * num7;
			}
			num9 = Math.Round(num9);
			num10 = Math.Round(num10);
			if (num9 == num3 && num10 == num4)
			{
				num5 -= num6;
				num6 *= num8;
			}
			else if (!(num9 - num3 > 1.0) && !(num10 - num4 > 1.0) && !(num3 - num9 > 1.0) && num4 - num10 <= 1.0)
			{
				list.Add(new UnitPoint(num9, num10));
				num3 = num9;
				num4 = num10;
			}
			else
			{
				num5 -= num6;
				num6 /= num8;
			}
		}
		if (bool_0)
		{
			List<int> list3 = new List<int>();
			for (int l = 0; l < list.Count; l++)
			{
				if (l != 0 && l + 1 < list.Count && Math.Abs(list[l - 1].X - list[l + 1].X) == 1.0 && Math.Abs(list[l - 1].Y - list[l + 1].Y) == 1.0 && (list3.Count == 0 || list3[list3.Count - 1] != l - 1))
				{
					list3.Add(l);
				}
			}
			for (int num11 = list3.Count - 1; num11 >= 0; num11--)
			{
				list.RemoveAt(list3[num11]);
			}
		}
		return list;
	}

	private static int smethod_0(int int_0)
	{
		int num = 1;
		for (int num2 = int_0; num2 > 0; num2--)
		{
			num *= num2;
		}
		return num;
	}

	public static string GetCurrentTimeStamp()
	{
		return DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-ffff");
	}

	private static void smethod_1(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref PerimeterDetail perimeterDetail_0)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint) => !(leadPoint is OriginLeadPoint) && leadPoint.CamShape != null && leadPoint.CamShape.Id == camshapeTool_0.Id).ToList();
		foreach (LeadPoint leadPoint_0 in list)
		{
			if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
			{
				double num = 0.0;
				AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
				foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
				{
					num += autoOrderedCommonCutLeadPoint.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
				}
				perimeterDetail_0.CuttingPerimeter += num;
			}
			else if (leadPoint_0 is OuterCloseShapeLeadPoint)
			{
				if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
				{
					double double_0 = 0.0;
					leadPoint_0.DrawObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
					{
						double_0 += CalculatePerimeter(idrawObject_0);
					});
					perimeterDetail_0.CuttingPerimeter += double_0;
				}
			}
			else if (leadPoint_0 is InnerCloseShapeLeadPoint)
			{
				CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool != null)
				{
					perimeterDetail_0.CuttingPerimeter += CalculatePerimeter(closeShapeTool);
				}
			}
			else if (leadPoint_0 is OpenShapeLeadPoint)
			{
				CloseShapeTool closeShapeTool2 = camshapeTool_0.CAMShapeParam.OpenShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool2 != null)
				{
					perimeterDetail_0.OpenPerimeter += CalculatePerimeter(closeShapeTool2);
				}
			}
			else if (leadPoint_0 is MarkingShapeLeadPoint)
			{
				CloseShapeTool closeShapeTool3 = camshapeTool_0.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool3 != null)
				{
					perimeterDetail_0.MarkingPerimeter += CalculatePerimeter(closeShapeTool3);
				}
			}
			else
			{
				if (!(leadPoint_0 is MicroJointCloseShapeLeadPoint))
				{
					continue;
				}
				List<IDrawObject> list2 = new List<IDrawObject>();
				if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
				{
					list2.AddRange(leadPoint_0.DrawObjects);
				}
				if (list2 == null || list2.Count == 0)
				{
					foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
					{
						if (closedShapeInnerObject.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
						{
							list2.AddRange(leadPoint_0.DrawObjects);
							break;
						}
					}
				}
				if (list2 != null && list2.Count != 0)
				{
					double double_1 = 0.0;
					list2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
					{
						double_1 += CalculatePerimeter(idrawObject_0);
					});
					perimeterDetail_0.CuttingPerimeter += double_1;
				}
			}
		}
	}

	public static PerimeterDetail CalculatePerimeterRealParts(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0 = null)
	{
		PerimeterDetail perimeterDetail_ = new PerimeterDetail();
		smethod_2(wpfcamCanvas_0, camshapeTool_0, ref perimeterDetail_);
		if (list_0 != null && list_0.Count > 0)
		{
			foreach (CAMShapeTool item in list_0)
			{
				smethod_4(wpfcamCanvas_0, item, ref perimeterDetail_);
			}
		}
		List<CAMShapeTool> list = smethod_5(wpfcamCanvas_0, camshapeTool_0);
		if (list != null && list.Count > 0)
		{
			smethod_3(wpfcamCanvas_0, camshapeTool_0, list, ref perimeterDetail_);
		}
		return perimeterDetail_;
	}

	private static void smethod_2(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref PerimeterDetail perimeterDetail_0)
	{
		List<LeadPoint> source = wpfcamCanvas_0.ToolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint)).ToList();
		List<LeadPoint> list_0 = source.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
		List<LeadPoint> source2 = source.Where((LeadPoint leadPoint_0) => !list_0.Contains(leadPoint_0) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.Id == camshapeTool_0.Id).ToList();
		CAMShapeTool cAMShapeTool = (wpfcamCanvas_0.PartsCollection.First((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo && ipartInfo_0.Part.FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString())) as SinglePartInfo).RealPart as CAMShapeTool;
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
		list.AddRange(cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects);
		list.AddRange(cAMShapeTool.CAMShapeParam.OpenShapes);
		list.AddRange(cAMShapeTool.CAMShapeParam.MarkingShapes);
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		list2.Add(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
		list2.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
		list2.AddRange(camshapeTool_0.CAMShapeParam.OpenShapes);
		list2.AddRange(camshapeTool_0.CAMShapeParam.MarkingShapes);
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		using (List<CloseShapeTool>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<LeadPoint, bool> func = null;
				CloseShapeTool closeShapeTool_0 = enumerator.Current;
				func = (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture);
				List<LeadPoint> list3 = source2.Where(func).ToList();
				if (list3.Count == 0)
				{
					continue;
				}
				if (list3.First() is OpenShapeLeadPoint)
				{
					num4 += list3.Sum((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
					continue;
				}
				if (list3.First() is MarkingShapeLeadPoint)
				{
					num3 += list3.Sum((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
					continue;
				}
				IEnumerable<string> source3 = list3.Select((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id).Distinct();
				double num5 = CalculatePerimeter(closeShapeTool_0) * (double)source3.Count();
				num += num5;
				IEnumerable<IDrawObject> ienumerable_ = list3.Where((LeadPoint leadPoint_0) => !leadPoint_0.DrawObjects.IsNullOrEmpty()).SelectMany((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects);
				num2 += CalculateExtraPerimeter(ienumerable_);
			}
		}
		if (list_0 != null && list_0.Count > 0)
		{
			IEnumerable<CAMShapeTool> camShapes = wpfcamCanvas_0.GetCamShapes();
			foreach (LeadPoint item in list_0)
			{
				if (!(item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint) || (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails != null && !autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any((KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Key == camshapeTool_0.Id)))
				{
					continue;
				}
				int int_0 = autoOrderedCommonCutCloseShapeLeadPoint.CamShape.CommoncutGroupId;
				List<CAMShapeTool> list4 = camShapes.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CommoncutGroupId == int_0).ToList();
				if (list4 == null || list4.Count == 0)
				{
					continue;
				}
				foreach (CAMShapeTool item2 in list4)
				{
					string text = ((camshapeTool_0.Data == null) ? string.Empty : (camshapeTool_0.Data as string));
					string value = ((item2.Data == null) ? string.Empty : (item2.Data as string));
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value) && text.Equals(value, StringComparison.InvariantCultureIgnoreCase))
					{
						CloseShapeTool closedShapeOuterLayer = item2.CAMShapeParam.ClosedShapeOuterLayer;
						CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
						if (closedShapeOuterLayer2 != null)
						{
							double num6 = CalculatePerimeter(closedShapeOuterLayer2);
							num += num6;
							List<IDrawObject> ienumerable_2 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
							num2 += CalculateExtraPerimeter(ienumerable_2);
						}
					}
				}
			}
		}
		perimeterDetail_0.CuttingPerimeter = num;
		perimeterDetail_0.ExtraPerimeter = num2;
		perimeterDetail_0.MarkingPerimeter = num3;
		perimeterDetail_0.OpenPerimeter = num4;
	}

	public static double CalculateExtraPerimeter(IEnumerable<IDrawObject> ienumerable_0)
	{
		if (ienumerable_0.IsNullOrEmpty())
		{
			return 0.0;
		}
		double double_0 = 0.0;
		for (int i = 0; i < ienumerable_0.Count(); i++)
		{
			IDrawObject idrawObject_0 = ienumerable_0.ElementAt(i);
			switch (idrawObject_0.OperationMode.Mode)
			{
			case CommonEnums.eOperationMode.Loop:
			{
				List<IDrawObject> list = new List<IDrawObject>();
				for (int j = i; j < ienumerable_0.Count(); j++)
				{
					IDrawObject drawObject = ienumerable_0.ElementAt(j);
					if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						break;
					}
					list.Add(drawObject);
					i = j;
				}
				if (list.Count == 5)
				{
					list.Remove(list.Last());
					list.Remove(list.First());
				}
				list.ForEach((IDrawObject drawObject2) =>
				{
					double_0 += CalculatePerimeter(idrawObject_0);
				});
				break;
			}
			case CommonEnums.eOperationMode.MicroJoint:
			case CommonEnums.eOperationMode.CommoncutIgnore:
				double_0 -= CalculatePerimeter(idrawObject_0);
				break;
			}
		}
		return double_0;
	}

	private static void smethod_3(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, ref PerimeterDetail perimeterDetail_0)
	{
		if (list_0 == null)
		{
			return;
		}
		List<IPartInfo> source = wpfcamCanvas_0.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is ConnectedPartInfo).ToList();
		using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<CAMShapeTool, bool> func = null;
			CAMShapeTool camshapeTool_1 = enumerator.Current;
			List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
			func = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_1.Id;
			List<CAMShapeTool> list = currentCamShapes.Where(func).ToList();
			using List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				Func<LeadPoint, bool> func2 = null;
				CAMShapeTool camshapeTool_2 = enumerator2.Current;
				ToolPath toolPath = wpfcamCanvas_0.ToolPath;
				func2 = (LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_2.UniqueID;
				if (!toolPath.Any(func2))
				{
					continue;
				}
				IPartInfo partInfo = source.Where((IPartInfo ipartInfo_0) => ipartInfo_0.Part.Id == camshapeTool_2.Id).FirstOrDefault();
				if (partInfo == null || partInfo.ParentParts == null)
				{
					continue;
				}
				List<CAMShapeTool> list2 = new List<CAMShapeTool>();
				foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.ParentParts)
				{
					if (parentPart.Key is SinglePartInfo)
					{
						list2.Add(parentPart.Key.Part as CAMShapeTool);
					}
				}
				List<CAMShapeTool> list3 = new List<CAMShapeTool>();
				using (List<CAMShapeTool>.Enumerator enumerator4 = list2.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						Predicate<CAMShapeTool> predicate = null;
						CAMShapeTool camshapeTool_3 = enumerator4.Current;
						predicate = (CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_3.Id;
						if (!list3.Exists(predicate) && camshapeTool_3.Id == camshapeTool_0.Id)
						{
							list3.Add(camshapeTool_3);
						}
					}
				}
				foreach (CAMShapeTool camshapeTool_4 in list3)
				{
					ToolPath toolPath2 = wpfcamCanvas_0.ToolPath;
					List<LeadPoint> source2 = toolPath2.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_2.UniqueID).ToList();
					CAMShapeTool cAMShapeTool = (wpfcamCanvas_0.PartsCollection.First((IPartInfo ipartInfo_0) => ipartInfo_0 is SinglePartInfo && ipartInfo_0.Part.FamilyId.ToString().Equals(camshapeTool_0.FamilyId.ToString())) as SinglePartInfo).RealPart as CAMShapeTool;
					List<CloseShapeTool> list4 = new List<CloseShapeTool>();
					list4.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
					list4.AddRange(cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects);
					list4.AddRange(cAMShapeTool.CAMShapeParam.OpenShapes);
					list4.AddRange(cAMShapeTool.CAMShapeParam.MarkingShapes);
					List<CloseShapeTool> list5 = new List<CloseShapeTool>();
					list5.Add(camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer);
					list5.AddRange(camshapeTool_4.CAMShapeParam.ClosedShapeInnerObjects);
					list5.AddRange(camshapeTool_4.CAMShapeParam.OpenShapes);
					list5.AddRange(camshapeTool_4.CAMShapeParam.MarkingShapes);
					double num = 0.0;
					double num2 = 0.0;
					double num3 = 0.0;
					double num4 = 0.0;
					using (List<CloseShapeTool>.Enumerator enumerator6 = list4.GetEnumerator())
					{
						while (enumerator6.MoveNext())
						{
							Func<LeadPoint, bool> func3 = null;
							CloseShapeTool closeShapeTool_0 = enumerator6.Current;
							func3 = (LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.FamilyId.Equals(closeShapeTool_0.FamilyId, StringComparison.InvariantCulture);
							List<LeadPoint> list6 = source2.Where(func3).ToList();
							if (list6.Count == 0)
							{
								continue;
							}
							if (list6.First() is MarkingShapeLeadPoint)
							{
								num3 += list6.Sum((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
								continue;
							}
							if (list6.First() is OpenShapeLeadPoint)
							{
								num4 += list6.Sum((LeadPoint leadPoint_0) => leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
								continue;
							}
							IEnumerable<string> source3 = list6.Select((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id).Distinct();
							double num5 = CalculatePerimeter(closeShapeTool_0) * (double)source3.Count();
							num += num5;
							CloseShapeTool closeShapeTool = list5.Find((CloseShapeTool closeShapeTool2) => closeShapeTool2.FamilyId.Equals(closeShapeTool_0.FamilyId));
							num2 += CalculateExtraPerimeter(closeShapeTool.CloseShapeParam.DrawingObjects);
						}
					}
					KeyValuePair<IPartInfo, int> keyValuePair = partInfo.ParentParts.FirstOrDefault((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Part == camshapeTool_4);
					if (keyValuePair.Key != null)
					{
						int value = keyValuePair.Value;
						num += CalculatePerimeter(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) * (double)value;
						IEnumerable<IDrawObject> ienumerable_ = list2.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.Id == camshapeTool_4.Id).SelectMany((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
						num2 += CalculateExtraPerimeter(ienumerable_);
						perimeterDetail_0.CuttingPerimeter += num;
						perimeterDetail_0.ExtraPerimeter += num2;
						perimeterDetail_0.MarkingPerimeter += num3;
						perimeterDetail_0.OpenPerimeter += num4;
					}
				}
			}
		}
	}

	public static PerimeterDetail GetCamShapePerimeter(CAMShapeTool camshapeTool_0)
	{
		PerimeterDetail perimeterDetail = new PerimeterDetail();
		perimeterDetail.MarkingPerimeter = camshapeTool_0.CAMShapeParam.MarkingShapes.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
		perimeterDetail.OpenPerimeter = camshapeTool_0.CAMShapeParam.OpenShapes.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
		perimeterDetail.CuttingPerimeter = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)));
		perimeterDetail.CuttingPerimeter += camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
		return perimeterDetail;
	}

	private static void smethod_4(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref PerimeterDetail perimeterDetail_0)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<LeadPoint> list = toolPath.Where((LeadPoint leadPoint) => !(leadPoint is OriginLeadPoint) && leadPoint.CamShape != null && leadPoint.CamShape.UniqueID == camshapeTool_0.UniqueID).ToList();
		foreach (LeadPoint leadPoint_0 in list)
		{
			if (leadPoint_0 is OuterCloseShapeLeadPoint && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
			{
				double double_0 = 0.0;
				leadPoint_0.DrawObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
				{
					double_0 += CalculatePerimeter(idrawObject_0);
				});
				perimeterDetail_0.CuttingPerimeter += double_0;
			}
			if (leadPoint_0 is InnerCloseShapeLeadPoint)
			{
				CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool == null)
				{
					continue;
				}
				perimeterDetail_0.CuttingPerimeter += CalculatePerimeter(closeShapeTool);
			}
			if (leadPoint_0 is MarkingShapeLeadPoint && !(leadPoint_0 is OpenShapeLeadPoint))
			{
				CloseShapeTool closeShapeTool2 = camshapeTool_0.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool2 == null)
				{
					continue;
				}
				perimeterDetail_0.MarkingPerimeter += CalculatePerimeter(closeShapeTool2);
			}
			if (leadPoint_0 is OpenShapeLeadPoint)
			{
				CloseShapeTool closeShapeTool3 = camshapeTool_0.CAMShapeParam.OpenShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId).FirstOrDefault();
				if (closeShapeTool3 == null)
				{
					continue;
				}
				perimeterDetail_0.OpenPerimeter += CalculatePerimeter(closeShapeTool3);
			}
			if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
			{
				List<IDrawObject> list2 = new List<IDrawObject>();
				if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
				{
					list2.AddRange(leadPoint_0.DrawObjects);
				}
				if (list2 == null || list2.Count == 0)
				{
					foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
					{
						if (closedShapeInnerObject.FamilyId == leadPoint_0.OriginalDrawObject.FamilyId)
						{
							list2.AddRange(leadPoint_0.DrawObjects);
							break;
						}
					}
				}
				if (list2 == null || list2.Count == 0)
				{
					continue;
				}
				double double_1 = 0.0;
				list2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList().ForEach((IDrawObject idrawObject_0) =>
				{
					double_1 += CalculatePerimeter(idrawObject_0);
				});
				perimeterDetail_0.CuttingPerimeter += double_1;
			}
			if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
			{
				double double_2 = 0.0;
				leadPoint_0.DrawObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					double_2 += CalculatePerimeter(idrawObject_0);
				});
				perimeterDetail_0.CuttingPerimeter += double_2;
			}
			if (leadPoint_0 is ManualCommonCutLeadPoint)
			{
				double double_3 = 0.0;
				leadPoint_0.DrawObjects.ForEach((IDrawObject idrawObject_0) =>
				{
					double_3 += CalculatePerimeter(idrawObject_0);
				});
				perimeterDetail_0.CuttingPerimeter += double_3;
			}
		}
	}

	private static List<CAMShapeTool> smethod_5(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
	{
		List<IPartInfo> list = wpfcamCanvas_0.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is ConnectedPartInfo).ToList();
		if (list != null && list.Count != 0)
		{
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			{
				foreach (IPartInfo item in list)
				{
					foreach (IPartInfo item2 in item.ParentParts.Keys.ToList())
					{
						if (item2 is SinglePartInfo && (item2 as SinglePartInfo).Part.Id == camshapeTool_0.Id)
						{
							list2.Add(item.Part as CAMShapeTool);
						}
					}
				}
				return list2;
			}
		}
		return null;
	}

	public static int CalculateQuantity(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0 = null)
	{
		int int_ = 0;
		smethod_6(wpfcamCanvas_0, camshapeTool_0, ref int_);
		smethod_7(wpfcamCanvas_0, list_0, ref int_);
		List<CAMShapeTool> list_1 = smethod_5(wpfcamCanvas_0, camshapeTool_0);
		smethod_8(wpfcamCanvas_0, camshapeTool_0, list_1, ref int_);
		return int_;
	}

	private static void smethod_6(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, ref int int_0)
	{
		List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_0.GetCurrentCamShapes()
			where cAMShapeTool.Id == camshapeTool_0.Id
			select cAMShapeTool).ToList();
		IEnumerable<LeadPoint> source = wpfcamCanvas_0.ToolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint));
		List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0 = source.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
		List<LeadPoint> source2 = source.Where((LeadPoint leadPoint_0) => !list_0.Contains(leadPoint_0)).ToList();
		using List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<LeadPoint, bool> func = null;
			CAMShapeTool camshapeTool_1 = enumerator.Current;
			func = (LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_1.UniqueID;
			bool flag;
			if (flag = source2.Any(func))
			{
				int_0++;
			}
			if (!flag && (flag = list_0.Any((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds != null && autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(camshapeTool_1.UniqueID))))
			{
				int_0++;
			}
		}
	}

	private static void smethod_7(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0, ref int int_0)
	{
		if (list_0 == null)
		{
			return;
		}
		List<IPartInfo> source = wpfcamCanvas_0.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is CommonCutPartInfo).ToList();
		using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<LeadPoint, bool> func = null;
			CAMShapeTool camshapeTool_0 = enumerator.Current;
			ToolPath toolPath = wpfcamCanvas_0.ToolPath;
			func = (LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			if (toolPath.Any(func))
			{
				IPartInfo partInfo = source.Where((IPartInfo ipartInfo_0) => ipartInfo_0.Part.Id == camshapeTool_0.Id).FirstOrDefault();
				if (partInfo != null && partInfo.ParentParts != null && partInfo.ParentParts.Count > 0)
				{
					int_0 += partInfo.ParentParts.FirstOrDefault().Value;
				}
			}
		}
	}

	private static void smethod_8(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, ref int int_0)
	{
		if (list_0 == null)
		{
			return;
		}
		List<IPartInfo> source = wpfcamCanvas_0.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is CommonCutPartInfo).ToList();
		using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<CAMShapeTool, bool> func = null;
			CAMShapeTool camshapeTool_1 = enumerator.Current;
			List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
			func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.Id == camshapeTool_1.Id;
			List<CAMShapeTool> list = currentCamShapes.Where(func).ToList();
			using List<CAMShapeTool>.Enumerator enumerator2 = list.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				Func<LeadPoint, bool> func2 = null;
				CAMShapeTool camshapeTool_2 = enumerator2.Current;
				ToolPath toolPath = wpfcamCanvas_0.ToolPath;
				func2 = (LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_2.UniqueID;
				if (!toolPath.Any(func2))
				{
					continue;
				}
				IPartInfo partInfo = source.Where((IPartInfo ipartInfo_0) => ipartInfo_0.Part.Id == camshapeTool_2.Id).FirstOrDefault();
				if (partInfo == null || partInfo.ParentParts == null)
				{
					continue;
				}
				foreach (IPartInfo item in partInfo.ParentParts.Keys.ToList())
				{
					if (item.Part.Id == camshapeTool_0.Id)
					{
						int_0 += partInfo.ParentParts[item];
					}
				}
			}
		}
	}

	public static double CalculatePerimeter(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0)) + camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0))) + camshapeTool_0.CAMShapeParam.OpenShapes.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0))) + camshapeTool_0.CAMShapeParam.CommonCutObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	public static double CalculatePerimeter(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 == null)
		{
			return 0.0;
		}
		double num = 0.0;
		switch (idrawObject_0.ObjectType)
		{
		default:
		{
			UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
			for (int i = 1; i < polylinePoints.Length; i++)
			{
				num += PointHelper.Distance(polylinePoints[i - 1], polylinePoints[i]);
			}
			break;
		}
		case CommonEnums.eShape.Curve:
		{
			CurveTool curveTool = (CurveTool)idrawObject_0;
			num = Math.Abs(curveTool.CurveParam.SweepAngle) / 360.0 * 2.0 * Math.PI * curveTool.CurveParam.Radius;
			break;
		}
		case CommonEnums.eShape.Line:
			num = PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]);
			break;
		case CommonEnums.eShape.Circle:
			num = Math.PI * 2.0 * ((CircleTool)idrawObject_0).CircleParam.Radius;
			break;
		case CommonEnums.eShape.Arc:
		{
			ArcTool arcTool = (ArcTool)idrawObject_0;
			num = arcTool.ArcParam.SweepAngle / 360.0 * 2.0 * Math.PI * arcTool.ArcParam.Radius;
			break;
		}
		}
		if (double.IsNaN(num))
		{
			num = 0.0;
		}
		return num;
	}

	public static double CalculatePerimeter(List<IDrawObject> list_0, CommonEnums.eOperationMode eOperationMode_0)
	{
		double double_0 = 0.0;
		if (list_0 != null && list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject.OperationMode.Mode != eOperationMode_0)
				{
					continue;
				}
				if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
				{
					List<IDrawObject> list = new List<IDrawObject>();
					for (int j = i; j < list_0.Count && list_0[j].OperationMode.Mode == CommonEnums.eOperationMode.Loop; j++)
					{
						list.Add(list_0[j]);
						i = j;
					}
					if (list.Count == 5)
					{
						list.Remove(list.Last());
						list.Remove(list.First());
					}
					list.ForEach((IDrawObject idrawObject_0) =>
					{
						double_0 += CalculatePerimeter(idrawObject_0);
					});
				}
				else
				{
					double_0 += CalculatePerimeter(drawObject);
				}
			}
			return double_0;
		}
		return double_0;
	}

	public static double CalculateNotCutEdgesPerimeter(List<IDrawObject> list_0)
	{
		double num = 0.0;
		if (list_0 != null && list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
				{
					num += CalculatePerimeter(drawObject);
				}
			}
			return num;
		}
		return num;
	}

	public static double CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, CommonEnums.eOperationMode eOperationMode_0, List<IDrawObject> list_0)
	{
		double num = 0.0;
		if (list_0 != null && list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == cutEdgeNotCutEdgeMode_0 && drawObject.OperationMode.Mode == eOperationMode_0)
				{
					num += CalculatePerimeter(drawObject);
				}
			}
			return num;
		}
		return num;
	}

	public static string WrapLargeWord(string string_0, int int_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string_0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (int_0 < 1)
		{
			return string_0;
		}
		int i = 0;
		while (i < string_0.Length)
		{
			int num = string_0.IndexOf(Environment.NewLine, i);
			int num2 = ((num != -1) ? (num + Environment.NewLine.Length) : (num = string_0.Length));
			if (num > i)
			{
				do
				{
					int num3 = num - i;
					if (num3 > int_0)
					{
						num3 = smethod_9(string_0, i, int_0);
					}
					stringBuilder.Append(string_0, i, num3);
					stringBuilder.Append(Environment.NewLine);
					for (i += num3; i < num && char.IsWhiteSpace(string_0[i]); i++)
					{
					}
				}
				while (num > i);
			}
			else
			{
				stringBuilder.Append(Environment.NewLine);
			}
			i = num2;
		}
		return stringBuilder.ToString();
	}

	private static int smethod_9(string string_0, int int_0, int int_1)
	{
		int num = int_1;
		while (num >= 0 && !char.IsWhiteSpace(string_0[int_0 + num]))
		{
			num--;
		}
		if (num < 0)
		{
			return int_1;
		}
		while (num >= 0 && char.IsWhiteSpace(string_0[int_0 + num]))
		{
			num--;
		}
		return num + 1;
	}

	public static bool IsDirectoryExists(string string_0)
	{
		if (ValidateAndFormatPath(ref string_0))
		{
			return Directory.Exists(string_0);
		}
		return false;
	}

	public static bool IsFileExists(string string_0)
	{
		if (ValidateAndFormatPath(ref string_0))
		{
			return File.Exists(string_0);
		}
		return false;
	}

	public static bool ValidateAndFormatPath(ref string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		char c = string_0[0];
		if (c == ':')
		{
			return false;
		}
		if (string_0.StartsWith("\\\\"))
		{
			string_0 = string_0.Replace("\\\\\\\\", "\\\\");
			string[] array = string_0.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 2)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsNetworkPath(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		return string_0[0] == '\\';
	}

	public static bool IsStringASCII(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				if (string_0[num] > '\u007f')
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static void DeleteFiles(List<string> list_0)
	{
		try
		{
			if (list_0.IsNullOrEmpty())
			{
				return;
			}
			foreach (string item in list_0)
			{
				if (!string.IsNullOrEmpty(item) && File.Exists(item))
				{
					File.Delete(item);
					continue;
				}
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	[CompilerGenerated]
	private static void smethod_10(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ClearParentObjects();
	}

	[CompilerGenerated]
	private static void smethod_11(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ClearParentObjects();
	}

	[CompilerGenerated]
	private static void smethod_12(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.RTreeNode = null;
	}

	[CompilerGenerated]
	private static double smethod_13(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingBox.Area();
	}

	[CompilerGenerated]
	private static void smethod_14(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ClearParentObjects();
	}

	[CompilerGenerated]
	private static double smethod_15(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_17(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_18(LeadPoint leadPoint_0)
	{
		return !(leadPoint_0 is OriginLeadPoint);
	}

	[CompilerGenerated]
	private static bool smethod_19(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static double smethod_20(LeadPoint leadPoint_0)
	{
		return leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_21(LeadPoint leadPoint_0)
	{
		return leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static string smethod_22(LeadPoint leadPoint_0)
	{
		return leadPoint_0.OriginalDrawObject.Id;
	}

	[CompilerGenerated]
	private static bool smethod_23(LeadPoint leadPoint_0)
	{
		return !leadPoint_0.DrawObjects.IsNullOrEmpty();
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_24(LeadPoint leadPoint_0)
	{
		return leadPoint_0.DrawObjects;
	}

	[CompilerGenerated]
	private static double smethod_25(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_26(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_27(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is ConnectedPartInfo;
	}

	[CompilerGenerated]
	private static double smethod_28(LeadPoint leadPoint_0)
	{
		return leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_29(LeadPoint leadPoint_0)
	{
		return leadPoint_0.DrawObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static string smethod_30(LeadPoint leadPoint_0)
	{
		return leadPoint_0.OriginalDrawObject.Id;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_31(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static double smethod_32(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_33(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_34(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_35(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_36(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_37(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_38(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_39(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_40(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static bool smethod_41(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_42(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_43(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is ConnectedPartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_44(LeadPoint leadPoint_0)
	{
		return !(leadPoint_0 is OriginLeadPoint);
	}

	[CompilerGenerated]
	private static bool smethod_45(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_46(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is CommonCutPartInfo;
	}

	[CompilerGenerated]
	private static bool smethod_47(IPartInfo ipartInfo_0)
	{
		return ipartInfo_0 is CommonCutPartInfo;
	}

	[CompilerGenerated]
	private static double smethod_48(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_49(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_50(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => CalculatePerimeter(idrawObject_0));
	}

	[CompilerGenerated]
	private static double smethod_51(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_52(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}

	[CompilerGenerated]
	private static double smethod_53(IDrawObject idrawObject_0)
	{
		return CalculatePerimeter(idrawObject_0);
	}
}
