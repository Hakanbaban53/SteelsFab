namespace SteelsFab.CadCam.Shared.Core
{
    internal class RotateCadOperationEventArgs : CanvasOperationArgs
    {
        public RotateCadOperationData Data { get; set; }

        public RotateCadOperationEventArgs()
        {
            Data = new RotateCadOperationData();
        }
    }
}
