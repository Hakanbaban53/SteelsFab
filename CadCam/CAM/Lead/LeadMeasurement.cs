namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadMeasurement(double length, double radius)
    {
        public double Length { get; set; } = length;

        public double Radius { get; set; } = radius;
    }
}
