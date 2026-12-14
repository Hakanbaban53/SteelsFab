namespace SteelsCAM.Pipe;

internal static class PipeDrawingDefaults
{
    // The template uses the same 1-based parameter numbers as the editor.
    internal static double[] Dimensions(int template) => template switch
    {
        1 => new double[] { 0, 90, 90, 170, 150 },
        2 => new double[] { 0, 110, 250 },
        3 => new double[] { 0, 75, 90, 3, 85, 80, 125 },
        4 => new double[] { 0, 75, 150, 135, 135, 125, 125 },
        5 => new double[] { 0, 110, 60, 150, 125, 150, 55, 15 },
        6 => new double[] { 0, 110, 70, 135, 140, 140 },
        7 => new double[] { 0, 85, 155, 25 },
        9 => new double[] { 0, 120, 330 },
        12 => new double[] { 0, 50, 180, 145 },
        _ => System.Array.Empty<double>()
    };

    internal static VesselRadialPipes[] VesselBranches() => new[]
    {
        new VesselRadialPipes(65, 85, 105, 0, 90),
        new VesselRadialPipes(55, 70, 225, 110, 80)
    };
}
