using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.ExceptionHandling;

public class CCException
{
	public static void ThrowException(Exception exception_0)
	{
		throw exception_0;
	}

	public static void ThrowException(string string_0)
	{
		throw new Exception(string_0);
	}

	public static void ThrowException(string string_0, List<IDrawObject> list_0)
	{
		throw new CustomException(string_0, list_0);
	}
}
