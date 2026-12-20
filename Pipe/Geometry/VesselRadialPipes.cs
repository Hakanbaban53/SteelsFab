namespace SteelsCAM.Pipe
{
    public class VesselRadialPipes
    {
        public int indexNo = 0;

        public double B = 0.0;

        public double C = 0.0;

        public double D = 0.0;

        public double Vz = 0.0;

        public double Ang = 0.0;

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
