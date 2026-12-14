using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Nesting.Algorithms;

namespace SteelsCAM.CadCam.CAM.Nesting;

public class NestingAlgorithmHelper
{
	[CompilerGenerated]
	private sealed class Class1840
	{
		public string string_0;

		public bool method_0(Type type_0)
		{
			return type_0.Name.Equals(string_0);
		}
	}

	[CompilerGenerated]
	private static Func<Assembly, IEnumerable<Type>> func_0;

	public static INestingAlgorithmV6 GetPipeNestingAlgorithmV6()
	{
		return new MultiSheetQuickFitTestAlgoWithBottomLeftV6_5_ForPipe();
	}

	public static INestingAlgorithmV6 GetQuickNestingAlgorithmV6()
	{
		return new MultiSheetQuickFitTestAlgoWithBottomLeftV6_5();
	}

	public static INestingAlgorithm GetQuickNestingAlgorithm()
	{
		return GetQuickNestingAlgorithmV6();
	}

	public static INestingAlgorithm GetAutoNestingAlgorithm()
	{
		return new MultiSheetBestFittingHelperExtendedV4X1();
	}

	public static INestingAlgorithm GetNestingAlgorithmByName(string string_0)
	{
		Type type = (from type_0 in AppDomain.CurrentDomain.GetAssemblies().ToList().SelectMany((Assembly assembly_0) => assembly_0.GetTypes())
			where type_0.Name.Equals(string_0)
			select type_0).FirstOrDefault();
		if (type != null)
		{
			return Activator.CreateInstance(type) as INestingAlgorithm;
		}
		return null;
	}

	[CompilerGenerated]
	private static IEnumerable<Type> smethod_0(Assembly assembly_0)
	{
		return assembly_0.GetTypes();
	}
}
