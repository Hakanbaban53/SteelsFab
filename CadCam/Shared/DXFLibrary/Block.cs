using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace DXFLibrary
{
    public class Block : Element
    {
        [field: CompilerGenerated]
        public string BlockName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal UnitPoint BasePoint => new(Convert.ToDouble(method_10(10).data, CultureInfo.InvariantCulture), Convert.ToDouble(method_10(20).data, CultureInfo.InvariantCulture));
        internal double Elevation => Convert.ToDouble(method_10(30).data, CultureInfo.InvariantCulture);

        public Block()
        {
            dataAcceptanceList.AddRange(new int[14]
            {
                0, 5, 102, 330, 100, 8, 70, 10, 20, 30,
                3, 1, 4, 2
            });
            data_0 = new Data(0, CommonEnums.eDXFSections.BLOCK.ToString());
        }

        public Block(string string3)
            : base(string3)
        {
        }

        public void AddEntity(Entity entity0)
        {
            if (data.Count == 0)
            {
                _ = elements.Add(entity0);
            }
            else
            {
                elements.Insert(elements.Count - 1, entity0);
            }
        }

        public void SetLayer(string string3)
        {
            LayerName = string3;
            int num = method_9(8);
            if (num > -1)
            {
                data.RemoveAt(num);
                data.Insert(num, new Data(8, string3));
            }
            else
            {
                _ = data.Add(new Data(8, string3));
            }
        }

        public void SetName(string string3)
        {
            BlockName = string3;
            AddReplace(2, string3);
        }

        public void SetHandle(string string3)
        {
            AddReplace(5, string3);
        }

        public static Block ReadBlock(Block block, Reader reader)
        {
            block = new Block();
            ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "2":
                    case "3":
                        block.SetName(value.Trim());
                        break;
                    case "5":
                        block.SetHandle(value.Trim());
                        break;
                    case "8":
                        block.SetLayer(value.Trim());
                        break;
                    case "10":
                    case "20":
                    case "30":
                        int code = int.Parse(reader.CurrentLineString, CultureInfo.InvariantCulture);
                        block.AddReplace(code, reader.ReadFiniteCoordinate("BLOCK", value));
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            while (true)
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                if (reader.IsStartElement())
                {
                    string type = reader.NextLineString.Trim();
                    if (type == "ENDBLK")
                    {
                        return block;
                    }

                    if (type is "ENDSEC" or "BLOCK")
                    {
                        break;
                    }

                    Entity entity = Entity.ReadEntity(reader);
                    if (entity != null)
                    {
                        _ = block.method_0(entity);
                    }
                }
                else
                {
                    if (reader.IsEndSection())
                    {
                        break;
                    }

                    reader.IncreaseCurrentLineNumberBy1();
                }
            }
            throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture,
                LocalizedText.Get("DxfImport.BlockDefinition"), block.BlockName));
        }
    }
}
