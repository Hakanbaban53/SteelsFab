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
        [CompilerGenerated]
        private string string_2;

        public string BlockName
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        internal UnitPoint BasePoint => new(Convert.ToDouble(method_10(10).data), Convert.ToDouble(method_10(20).data));
        internal double Elevation => Convert.ToDouble(method_10(30).data);

        public Block()
        {
            dataAcceptanceList.AddRange(new int[14]
            {
                0, 5, 102, 330, 100, 8, 70, 10, 20, 30,
                3, 1, 4, 2
            });
            data_0 = new Data(0, CommonEnums.eDXFSections.BLOCK.ToString());
        }

        public Block(string string_3)
            : base(string_3)
        {
        }

        public void AddEntity(Entity entity_0)
        {
            if (data.Count == 0)
            {
                elements.Add(entity_0);
            }
            else
            {
                elements.Insert(elements.Count - 1, entity_0);
            }
        }

        public void SetLayer(string string_3)
        {
            LayerName = string_3;
            int num = method_9(8);
            if (num > -1)
            {
                data.RemoveAt(num);
                data.Insert(num, new Data(8, string_3));
            }
            else
            {
                data.Add(new Data(8, string_3));
            }
        }

        public void SetName(string string_3)
        {
            BlockName = string_3;
            AddReplace(2, string_3);
        }

        public void SetHandle(string string_3)
        {
            AddReplace(5, string_3);
        }

        public static Block ReadBlock(Block block, Reader reader)
        {
            block = new Block();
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
                        int code = int.Parse(reader.CurrentLineString);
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
                        block.method_0(entity);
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
