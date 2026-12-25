namespace SteelsFab.Pipe.Geometry
{
    internal class ExpertPipes
    {
        public int pipeno;

        public double pipelength;

        public double pipediameter;

        public double zaxisangleW;

        public double radialangleVz;

        public double offsetlengthK;

        public ExpertPipes()
        {
        }

        public ExpertPipes(int PipeNo, double PipeLength, double PipeDiameter, double ZaxisAngleW, double RadialAngleVz, double OffsetLengthK)
        {
            pipeno = PipeNo;
            pipelength = PipeLength;
            pipediameter = PipeDiameter;
            zaxisangleW = ZaxisAngleW;
            radialangleVz = RadialAngleVz;
            offsetlengthK = OffsetLengthK;
        }
    }
}
