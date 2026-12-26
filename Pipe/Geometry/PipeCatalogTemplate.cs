using System.Globalization;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Geometry
{
    internal sealed class PipeCatalogTemplate(string name, string title, bool isConnection,
        int drawing, PipeConnection.Template? connectionTemplate = null)
    {
        internal static readonly PipeCatalogTemplate[] All =
        [
            new("Cylinder", "Cylinder", false, 2),
            new("Cone", "Cone", false, 12),
            new("TwoPipeElbow", "TwoPieceElbow", false, 1),
            new("MultiplePipeElbow", "MultiPieceElbow", false, 3),
            new("FlatSurface", "PipeOnFlatSurface", true, 7),
            new("RightAngle", "RightAngleConnection", true, 6),
            new("YConnection", "YConnection", true, 4),
            new("AngleWithOffset", "AngledOffsetConnection", true, 5),
            new("RadialVessel", "VesselWithRadialBranches", true, 9),
            new("AxialPipes", "AxialConnection", true, 0, PipeConnection.Template.Axial),
            new("RadialPipes", "RadialConnection", true, 0, PipeConnection.Template.Radial),
            new("ExpertConnections", "MultiPipeConnection", true, 0, PipeConnection.Template.Expert),
            new("PlanePipes", "PlaneConnection", true, 0, PipeConnection.Template.Plane)
        ];

        /// <summary>A vessel that starts with one branch, for the user to shape; it is not listed among the templates.</summary>
        internal static readonly PipeCatalogTemplate Custom = new("CustomPipe", "CustomPipe", false, 9);

        internal string Name => name;
        internal string Title => PipeText(title);
        internal bool IsConnection => isConnection;
        internal int Drawing => drawing;
        internal PipeConnection.Template? ConnectionTemplate => connectionTemplate;

        internal PipePreviewPart[] BuildModel()
        {
            return ConnectionTemplate is { } connection
            ? PipeConnection.BuildDefaultModel(connection)
            : PipeCatalogArt.Drawing(Drawing);
        }

        internal static bool Matches(string title, bool connection, string query, int category)
        {
            return (category <= 0 || connection == (category == 2)) &&
            (query.Length == 0 || CultureInfo.CurrentUICulture.CompareInfo.IndexOf(title, query,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
        }
    }
}
