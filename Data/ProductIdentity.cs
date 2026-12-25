using System;
using System.Reflection;
using SteelsFab.Branding;

namespace SteelsFab.Data
{
    /// <summary>Exposes the product metadata supplied by the build.</summary>
    public static class ProductIdentity
    {
        private static readonly Assembly ProductAssembly = typeof(ProductIdentity).Assembly;

        /// <summary>Gets the product name.</summary>
        public static string Name { get; } = ProductAssembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? string.Empty;

        /// <summary>Gets the release version.</summary>
        public static string Version { get; } = ProductAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;

        /// <summary>Gets the publisher named in the build metadata.</summary>
        public static string Publisher { get; } = ProductAssembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? string.Empty;

        /// <summary>Gets the product copyright notice.</summary>
        public static string Copyright { get; } = ProductAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;

        /// <summary>Gets the product repository URI, if it is configured.</summary>
        public static Uri? RepositoryUri { get; } = Uri.TryCreate(
            ProductBuildMetadata.Get("ApplicationRepositoryUrl"), UriKind.Absolute, out Uri? repositoryUri) ? repositoryUri : null;

        /// <summary>Gets the packaged executable's base name.</summary>
        public static string ExecutableName { get; } = ProductBuildMetadata.Get("ApplicationExecutableName");

        /// <summary>Gets the application profile's base directory name.</summary>
        public static string ProfileName { get; } = ProductBuildMetadata.Get("ApplicationProfileName");

        /// <summary>Gets the packaged simulator executable name for the current platform.</summary>
        public static string SimulatorExecutable => ExecutableName + (OperatingSystem.IsWindows() ? "Simulator.exe" : "Simulator");
    }
}
