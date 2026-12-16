using System;
using System.Reflection;
using SteelsCAM.Branding;

namespace SteelsCAM.Data;

public static class ProductIdentity
{
    private static readonly Assembly ProductAssembly = typeof(ProductIdentity).Assembly;

    public static string Name { get; } = ProductAssembly.GetCustomAttribute<AssemblyProductAttribute>().Product;

    public static string Version { get; } = ProductAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;

    public static string Publisher { get; } = ProductAssembly.GetCustomAttribute<AssemblyCompanyAttribute>().Company;

    public static string Copyright { get; } = ProductAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;

    public static string RepositoryUrl { get; } = ProductBuildMetadata.Get("ApplicationRepositoryUrl");

    public static string ExecutableName { get; } = ProductBuildMetadata.Get("ApplicationExecutableName");

    public static string ProfileName { get; } = ProductBuildMetadata.Get("ApplicationProfileName");

    public static string SimulatorExecutable => ExecutableName + (OperatingSystem.IsWindows() ? "Simulator.exe" : "Simulator");


    public static string DisplayVersion => $"{Name} {Version}";
}
