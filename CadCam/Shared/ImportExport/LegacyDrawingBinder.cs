using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam
{
    internal sealed class LegacyDrawingBinder : SerializationBinder
    {
        internal static readonly LegacyDrawingBinder Instance = new();

        // Binary drawings contain CLR type names. Protobuf retains the original field numbers.
        private static readonly Dictionary<string, Type> RenamedTypes = new(StringComparer.Ordinal)
        {
            ["SteelsCAM.CadCam.DimensionToolV7"] = typeof(CompositeDimensionTool),
            ["SteelsCAM.CadCam.DimensionParameterV7"] = typeof(CompositeDimensionParameter),
            ["SteelsCAM.CadCam.ErrorToolV7"] = typeof(ContourErrorTool),
            ["SteelsCAM.CadCam.ErrorParameterV7"] = typeof(ContourErrorParameter),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoMoveDimensionV7"] = typeof(UndoRedoMoveCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoRotateDimensionV7"] = typeof(UndoRedoRotateCompositeDimension),
            ["SteelsCAM.CadCam.UndoRedo.UndoRedoPropertyEditV2"] = typeof(UndoRedoDrawingPropertyEdit)
        };

        public override Type BindToType(string assemblyName, string typeName)
        {
            if (new AssemblyName(assemblyName).Name is "System.Drawing" or "System.Drawing.Common")
            {
                return typeName switch
                {
                    "System.Drawing.Font" => typeof(LegacyDrawingFont),
                    "System.Drawing.FontStyle" => typeof(CadFontStyle),
                    "System.Drawing.GraphicsUnit" => typeof(LegacyDrawingFont.Unit),
                    // Null asks the formatter to use its default binding. The base
                    // signature is annotated as non-null, so it has to be forced.
                    _ => null!
                };
            }
            if (RenamedTypes.TryGetValue(typeName, out Type? replacement))
            {
                return replacement;
            }

            string updated = typeName;
            foreach ((string previous, Type current) in RenamedTypes)
            {
                updated = updated.Replace(previous, current.FullName, StringComparison.Ordinal);
            }

            return updated == typeName ? null! : Type.GetType($"{updated}, {assemblyName}", throwOnError: false)!;
        }
    }

    [Serializable]
    internal sealed class LegacyDrawingFont : ISerializable
    {
        internal enum Unit { World, Display, Pixel, Point, Inch, Document, Millimeter }

        internal CadFont Font { get; }
        private readonly Unit unit;

        private LegacyDrawingFont(SerializationInfo info, StreamingContext context)
        {
            object? styleValue = info.GetValue("Style", typeof(CadFontStyle));
            if (styleValue is not CadFontStyle style || info.GetValue("Unit", typeof(Unit)) is not Unit fontUnit)
            {
                throw new SerializationException();
            }

            Font = new CadFont(info.GetString("Name"), info.GetSingle("Size"), style);
            unit = fontUnit;
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Name", Font.FamilyName);
            info.AddValue("Size", Font.Size);
            info.AddValue("Style", Font.Style);
            info.AddValue("Unit", unit);
        }
    }
}
