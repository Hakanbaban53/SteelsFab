namespace SteelsFab.CadCam.Shared.Core
{
    internal class MeasureDimensionOperationEventArgs : CanvasOperationArgs
    {
        public MeasureDimensionOperationData Data { get; set; }

        public MeasureDimensionOperationEventArgs()
        {
            Data = new MeasureDimensionOperationData();
        }
    }
}
