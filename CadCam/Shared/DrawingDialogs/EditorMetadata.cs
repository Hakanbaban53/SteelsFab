using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    // Contracts are registered at the generic dialog entry point, where the linker
    // knows the concrete input type. Direct and interface-typed callers are here.
    internal static class EditorMetadata
    {
        private static readonly Dictionary<Type, MemberInfo[]> Members = [];

        [UnconditionalSuppressMessage("AOT", "IL3050",
            Justification = "Each enum registration calls RegisterEnum<T>, which statically creates T[] with Enum.GetValues<T>(). Therefore TypeDescriptor's non-generic Enum.GetValues(Type) has its exact array code available. The native probe checks standard values and conversion for all five enums. ILC attributes its intrinsic RegisterType diagnostic to this constructor, not the helper.")]
        static EditorMetadata()
        {
            TypeDescriptor.RegisterType<string>();
            TypeDescriptor.RegisterType<int>();
            TypeDescriptor.RegisterType<double>();
            TypeDescriptor.RegisterType<bool>();
            TypeDescriptor.RegisterType<float>();
            // PropertyDescriptor uses each property's declared type for its
            // converter, including interface-typed, read-only shape metadata.
            TypeDescriptor.RegisterType<IBevel>();
            TypeDescriptor.RegisterType<CutEdgeNotCutEdgeInfo>();
            TypeDescriptor.RegisterType<CadFont>();
            RegisterEnum<CadFontStyle>();
            RegisterEnum<CommonEnums.EArc3PDirection>();
            RegisterEnum<CommonEnums.EArc3Type>();
            RegisterEnum<CommonEnums.EMeasurementUnit>();
            TypeDescriptor.RegisterType<ICanvasLayer>();
            TypeDescriptor.RegisterType<UnitPoint>();
            RegisterEnum<VectorTextParam.VectorType>();
            Register<Rotation>();
            Register<TextString>();
            Register<ScaleInputParam>();
            Register<NewSheetInputParam>();
            // The dimension command passes these through their shared interface.
            Register<ShapeDimensionCommand.LineToolDimension>();
            Register<ShapeDimensionCommand.RectangleToolDimension>();
            Register<ShapeDimensionCommand.CircleToolDimension>();
            Register<ShapeDimensionCommand.PolygonToolDimension>();
            Register<ShapeDimensionCommand.ArcToolDimension>();
            Register<ShapeDimensionCommand.EllipseToolDimension>();
        }

        private static void RegisterEnum<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>() where T : struct, Enum
        {
            // Root the exact array type before TypeDescriptor's enum registration.
            _ = Enum.GetValues<T>();
            TypeDescriptor.RegisterType<T>();
        }

        internal static void Register<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>()
        {
            TypeDescriptor.RegisterType<T>();
            Members[typeof(T)] = [.. typeof(T).GetProperties(),
                .. typeof(T).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)];
        }

        internal static MemberInfo[] GetMembers(object input)
        {
            return Members.TryGetValue(input.GetType(), out MemberInfo[]? members)
                ? members : throw new InvalidOperationException($"Unregistered input type: {input.GetType()}.");
        }

        internal static void EnsureRegistered()
        {
            // Calling this method initializes the primitive and direct contracts.
        }
    }
}
