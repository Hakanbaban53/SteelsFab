namespace SteelsCAM.Pipe
{
    public class ExpertPipes
    {
        public int pipeno = 0;

        public double pipelength = 0.0;

        public double pipediameter = 0.0;

        public double zaxisangleW = 0.0;

        public double radialangleVz = 0.0;

        public double offsetlengthK = 0.0;

        public ExpertPipes()
        {
        }

        public ExpertPipes(int Pipe_No, double Pipe_Length, double Pipe_Diameter, double Zaxis_AngleW, double Radial_AngleVz, double Offset_LengthK)
        {
            pipeno = Pipe_No;
            pipelength = Pipe_Length;
            pipediameter = Pipe_Diameter;
            zaxisangleW = Zaxis_AngleW;
            radialangleVz = Radial_AngleVz;
            offsetlengthK = Offset_LengthK;
        }
    }
}
