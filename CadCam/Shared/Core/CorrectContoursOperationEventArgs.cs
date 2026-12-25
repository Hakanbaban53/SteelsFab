namespace SteelsFab.CadCam.Shared.Core
{
    internal class CorrectContoursOperationEventArgs : CanvasOperationArgs
    {
        public CorrectContoursOperationData Data { get; set; }

        public CorrectContoursOperationEventArgs()
        {
            Data = new CorrectContoursOperationData();
        }
    }
}
