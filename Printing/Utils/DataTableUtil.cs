using System;
using System.Data;

namespace SteelsCAM.Printing.Utils;

internal class DataTableUtil
{
	public static void Validate(DataTable dataTable)
	{
		bool flag = true;
		foreach (DataColumn column in dataTable.Columns)
		{
			if (column.ExtendedProperties.ContainsKey("Width"))
			{
				throw new FormatException($"Column Width not Defined for column : '{column.ColumnName}'");
			}
		}
	}
}
