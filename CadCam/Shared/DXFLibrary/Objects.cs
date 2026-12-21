namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class Objects : Entity
    {
        private static readonly int[] SupportedGroupCodes = [5, 102];

        public Objects(string string3)
            : base(CommonEnums.eDXFSections.OBJECTS.ToString(), string3)
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
        }

        public static Objects ReadObjects(Reader reader0, Objects objects0)
        {
            while (true)
            {
                System.ArgumentNullException.ThrowIfNull(reader0);
                _ = reader0.IsStartElement();
                if (reader0.IsEndSection())
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            return objects0;
        }
    }
}
