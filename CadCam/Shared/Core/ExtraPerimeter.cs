namespace SteelsFab.CadCam.Shared.Core
{
    internal class ExtraPerimeter
    {
        public double CutEdgeCommonCutConsiderLinesPerimeter { get; set; }

        public double NotCutEdgesPerimeter { get; set; }

        public double LoopsPerimeter { get; set; }

        public double MicroJointPerimeter { get; set; }

        public double CommonIgnoreLinesPerimeter { get; set; }

        public double CommonConsiderLinesPerimeter { get; set; }

        public double MarkingPerimeter { get; set; }

        /// <summary>What the toolpath changes in the sum of the part outlines.</summary>
        internal double CuttingLengthAdjustment => LoopsPerimeter - NotCutEdgesPerimeter - MicroJointPerimeter - CommonIgnoreLinesPerimeter;
    }
}
