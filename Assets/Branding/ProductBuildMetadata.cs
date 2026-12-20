using System.Linq;
using System.Reflection;

namespace SteelsCAM.Branding
{
    internal static class ProductBuildMetadata
    {
        internal static string Get(string name)
        {
            return typeof(ProductBuildMetadata).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attribute => attribute.Key == name)?.Value ?? string.Empty;
        }
    }
}
