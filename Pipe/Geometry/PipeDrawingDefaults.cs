namespace SteelsCAM.Pipe.Geometry
{
    internal static class PipeDrawingDefaults
    {
        // The template uses the same 1-based parameter numbers as the editor.
        internal static double[] Dimensions(int template)
        {
            return template switch
            {
                1 => [0, 90, 90, 170, 150],
                2 => [0, 110, 250],
                3 => [0, 75, 90, 3, 85, 80, 125],
                4 => [0, 75, 150, 135, 135, 125, 125],
                5 => [0, 110, 60, 150, 125, 150, 55, 15],
                6 => [0, 110, 70, 135, 140, 140],
                7 => [0, 85, 155, 25],
                9 => [0, 120, 330],
                12 => [0, 50, 180, 145],
                _ => []
            };
        }

        internal static VesselRadialPipes[] VesselBranches()
        {
            return
        [
            new VesselRadialPipes(65, 85, 105, 0, 90),
            new VesselRadialPipes(55, 70, 225, 110, 80)
        ];
        }
    }
}
