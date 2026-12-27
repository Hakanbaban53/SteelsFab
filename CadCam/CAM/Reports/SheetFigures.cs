namespace SteelsFab.CadCam.CAM.Reports
{
    /// <summary>Utilization from 0 to 1, pierce count (null without a toolpath) and cut length in drawing units.</summary>
    internal readonly record struct SheetFigures(double Utilization, int? Piercings, double CutLength);
}
