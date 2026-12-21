using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Objects : Entity
    {
        public Objects(string string3)
            : base(CommonEnums.eDXFSections.OBJECTS.ToString(), string3)
        {
            dataAcceptanceList.AddRange(new int[2] { 5, 102 });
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
