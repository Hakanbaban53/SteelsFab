using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Objects : Entity
    {
        public Objects(string string_3)
            : base(CommonEnums.eDXFSections.OBJECTS.ToString(), string_3)
        {
            dataAcceptanceList.AddRange(new int[2] { 5, 102 });
        }

        public static Objects ReadObjects(Reader reader_0, Objects objects_0)
        {
            while (true)
            {
                _ = reader_0.IsStartElement();
                if (reader_0.IsEndSection())
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return objects_0;
        }
    }
}
