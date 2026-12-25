internal class ProgressReport(double percent, string message, string detail)
{
    public double Percent { get; set; } = percent;

    public string Message { get; set; } = message;

    public string Detail { get; set; } = detail;
}
