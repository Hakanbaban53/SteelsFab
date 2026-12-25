namespace SteelsFab.Pipe.Geometry
{
    internal class VesselRadialPipes
    {
        public int indexNo;

        public double B;

        public double C;

        public double D;

        public double Vz;

        public double Ang;

        public VesselRadialPipes()
        {
        }

        public VesselRadialPipes(double Bp, double Cp, double Dp, double Vzp, double Angp)
        {
            B = Bp;
            C = Cp;
            D = Dp;
            Vz = Vzp;
            Ang = Angp;
        }
    }
}
