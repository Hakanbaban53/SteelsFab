using System;
using System.Linq;
using System.Reflection;
using SteelsCAM.CadCam.CAM.Nesting.Algorithms;

namespace SteelsCAM.CadCam.CAM.Nesting;

public class NestingAlgorithmHelper
{
	public static IGroupedNestingAlgorithm GetPipeNestingAlgorithm()
	{
		return new PipeQuickFitNestingAlgorithm();
	}

	public static IGroupedNestingAlgorithm GetQuickNestingAlgorithm()
	{
		return new MultiSheetQuickFitNestingAlgorithm();
	}

	public static INestingAlgorithm GetAutoNestingAlgorithm()
	{
		return new MultiSheetBestFitNestingAlgorithm();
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

}
