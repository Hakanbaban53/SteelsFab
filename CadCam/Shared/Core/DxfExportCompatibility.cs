using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

namespace SteelsCAM.CadCam;

internal static class DxfExportCompatibility
{
	private sealed class EntityData
	{
		internal string Comment;
		internal Vector3? DefinitionPoint;
		internal Vector3? ArcDefinitionPoint;
		internal readonly Vector3[] Steps = new Vector3[3];
	}

	private static readonly ConditionalWeakTable<EntityObject, EntityData> ExportData = new();

	internal static Block CreateDimensionBlock(string name) => new Block("STEELSCAM_" + name.TrimStart('*'));

	internal static void AddEntity(this DxfDocument document, EntityObject entity)
	{
		if (entity == null)
		{
			return;
		}
		if (ExportData.TryGetValue(entity, out var data) && data.DefinitionPoint is Vector3 point)
		{
			var position = new Vector2(point.X, point.Y);
			switch (entity)
			{
			case AlignedDimension aligned when aligned.FirstReferencePoint != aligned.SecondReferencePoint:
				aligned.SetDimensionLinePosition(position);
				break;
			case LinearDimension linear when linear.FirstReferencePoint != linear.SecondReferencePoint:
				linear.SetDimensionLinePosition(position);
				break;
			}
		}
		document.Entities.Add(entity);
	}

	internal static void SetDxfComment(this EntityObject entity, string comment)
	{
		if (!string.IsNullOrEmpty(comment))
		{
			ExportData.GetOrCreateValue(entity).Comment = comment;
		}
	}

	internal static string GetDxfComment(EntityObject entity) =>
		ExportData.TryGetValue(entity, out var data) ? data.Comment : null;

	internal static void SetDxfStep(this Dimension dimension, int step, Vector3 point) =>
		ExportData.GetOrCreateValue(dimension).Steps[step - 1] = point;

	internal static void SetDxfDefinitionPoint(this Dimension dimension, Vector3 point)
	{
		ExportData.GetOrCreateValue(dimension).DefinitionPoint = point;
		var position = new Vector2(point.X, point.Y);
		switch (dimension)
		{
		case RadialDimension radial:
			radial.CenterPoint = position;
			break;
		case DiametricDimension diametric:
			diametric.CenterPoint = position;
			break;
		}
	}

	internal static void SetDxfArcDefinitionPoint(this Angular2LineDimension dimension, Vector3 point) =>
		ExportData.GetOrCreateValue(dimension).ArcDefinitionPoint = point;

	internal static void SetDxfMidTextPoint(this Dimension dimension, Vector3 point) =>
		dimension.TextReferencePoint = new Vector2(point.X, point.Y);

	internal static void SetDxfCircumferencePoint(this RadialDimension dimension, Vector3 point) =>
		dimension.ReferencePoint = new Vector2(point.X, point.Y);

	internal static void SetDxfCircumferencePoint(this DiametricDimension dimension, Vector3 point) =>
		dimension.ReferencePoint = new Vector2(point.X, point.Y);

	internal static bool Save(DxfDocument document, string path)
	{
		var records = new Dictionary<string, EntityData>(StringComparer.OrdinalIgnoreCase);
		foreach (var entity in document.Entities.All)
		{
			AddRecord(entity);
		}
		foreach (var block in document.Blocks)
		{
			foreach (var entity in block.Entities)
			{
				AddRecord(entity);
			}
		}
		string temp = path + "." + Guid.NewGuid().ToString("N");
		string rewritten = temp + ".out";
		try
		{
			if (!document.Save(temp))
			{
				return false;
			}
			if (records.Count > 0)
				RewriteAsciiEntities(temp, rewritten, records);
			ReplaceFile(path, records.Count > 0 ? rewritten : temp);
			return true;
		}
		finally
		{
			File.Delete(temp);
			File.Delete(rewritten);
		}

		void AddRecord(EntityObject entity)
		{
			if (entity is Dimension dimension)
			{
				var record = ExportData.GetOrCreateValue(dimension);
				var points = record.Steps;
				record.Comment = FormattableString.Invariant(
					$"Step1:{points[0].X:R},{points[0].Y:R}|Step2:{points[1].X:R},{points[1].Y:R}|Step3:{points[2].X:R},{points[2].Y:R}");
			}
			if (!string.IsNullOrEmpty(entity.Handle) && ExportData.TryGetValue(entity, out var data))
			{
				records[entity.Handle] = data;
			}
		}
	}

	internal static void SaveR12(DXFLibrary.Document document, string path) => SaveFile(path, stream => DXFLibrary.Writer.Write(document, stream));

	internal static void SaveFile(string path, Action<Stream> write)
	{
		string temp = path + "." + Guid.NewGuid().ToString("N");
		try
		{
			using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
				write(stream);
			ReplaceFile(path, temp);
		}
		finally
		{
			File.Delete(temp);
		}
	}

	private static void ReplaceFile(string path, string completed)
	{
		if (File.Exists(path))
			File.Replace(completed, path, null);
		else
			File.Move(completed, path);
	}

	private static void RewriteAsciiEntities(string source, string destination, Dictionary<string, EntityData> records)
	{
		// The package chooses the DXF code page. Latin-1 carries each existing byte through unchanged.
		var bytes = Encoding.GetEncoding(28591);
		using var reader = new StreamReader(source, bytes, detectEncodingFromByteOrderMarks: false);
		using var writer = new StreamWriter(destination, false, bytes);
		EntityData current = null;
		string codeLine;
		while ((codeLine = reader.ReadLine()) != null)
		{
			string value = reader.ReadLine() ?? throw new InvalidDataException("Incomplete DXF group.");
			if (int.TryParse(codeLine, NumberStyles.Integer, CultureInfo.InvariantCulture, out int code))
			{
				if (code == 0)
				{
					if (!string.IsNullOrEmpty(current?.Comment))
					{
						writer.WriteLine("999");
						writer.WriteLine(current.Comment);
					}
					current = null;
				}
				else if (code == 5)
				{
					records.TryGetValue(value.Trim(), out current);
				}
				else if (current != null)
				{
					double? coordinate = code switch
					{
						10 => current.DefinitionPoint?.X,
						20 => current.DefinitionPoint?.Y,
						30 => current.DefinitionPoint?.Z,
						16 => current.ArcDefinitionPoint?.X,
						26 => current.ArcDefinitionPoint?.Y,
						36 => current.ArcDefinitionPoint?.Z,
						_ => null,
					};
					if (coordinate.HasValue)
					{
						value = coordinate.Value.ToString("R", CultureInfo.InvariantCulture);
						// Legacy readers can mistake a whole coordinate for a DXF group code.
						if (value.IndexOf('.') < 0 && value.IndexOf('E') < 0)
						{
							value += ".0";
						}
					}
				}
			}
			writer.WriteLine(codeLine);
			writer.WriteLine(value);
		}
	}
}
