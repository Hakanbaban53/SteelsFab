namespace SteelsFab.CadCam.CAM.Parts
{
    internal class ExtraInfo
    {
        // Empty text is not stored.
        internal void RestoreEmptyText()
        {
            Note ??= string.Empty;
            Note1 ??= string.Empty;
        }

        public string? Note { get; set; }

        public string? Note1 { get; set; }
    }
}
