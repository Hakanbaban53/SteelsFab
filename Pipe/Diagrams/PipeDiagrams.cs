using System;
using Avalonia.Controls;

namespace SteelsFab.Pipe.Diagrams
{
    /// <summary>Creates the dimension diagrams by the names the pipe templates use.</summary>
    internal static class PipeDiagrams
    {
        public static Viewbox Create(string name)
        {
            return name switch
            {
                "AngledOffsetConnection" => new AngledOffsetConnectionDiagram(),
                "AngledOffsetConnectionEndView" => new AngledOffsetConnectionEndViewDiagram(),
                "AxialConnection" => new AxialConnectionDiagram(),
                "Cone" => new ConeDiagram(),
                "Cylinder" => new CylinderDiagram(),
                "ExpertConnection" => new ExpertConnectionDiagram(),
                "MultiPieceElbow" => new MultiPieceElbowDiagram(),
                "PipeOnFlatSurface" => new PipeOnFlatSurfaceDiagram(),
                "PlaneConnection" => new PlaneConnectionDiagram(),
                "RadialConnection" => new RadialConnectionDiagram(),
                "RightAngleConnection" => new RightAngleConnectionDiagram(),
                "TwoPieceElbow" => new TwoPieceElbowDiagram(),
                "VesselFrontView" => new VesselFrontViewDiagram(),
                "VesselRadialBranchAngles" => new VesselRadialBranchAnglesDiagram(),
                "VesselSideView" => new VesselSideViewDiagram(),
                "YConnection" => new YConnectionDiagram(),
                _ => throw new ArgumentOutOfRangeException(nameof(name), name, null)
            };
        }
    }
}
