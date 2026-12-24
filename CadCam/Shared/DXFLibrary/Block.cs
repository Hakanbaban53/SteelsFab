using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Block : Element
    {
        private static readonly int[] SupportedGroupCodes =
        [
            0, 5, 102, 330, 100, 8, 70, 10, 20, 30,
            3, 1, 4, 2
        ];

        [field: CompilerGenerated]
        public string BlockName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        internal UnitPoint BasePoint => new(Convert.ToDouble(FindGroup(10).Value, CultureInfo.InvariantCulture), Convert.ToDouble(FindGroup(20).Value, CultureInfo.InvariantCulture));
        internal double Elevation => Convert.ToDouble(FindGroup(30).Value, CultureInfo.InvariantCulture);

        public Block()
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            data_0 = new DxfGroup(0, CommonEnums.EDXFSections.BLOCK.ToString());
        }

        public Block(string string3)
            : base(string3)
        {
        }

        public void AddEntity(Entity entity0)
        {
            if (GroupValues.Count == 0)
            {
                _ = ChildElements.Add(entity0);
            }
            else
            {
                ChildElements.Insert(ChildElements.Count - 1, entity0);
            }
        }

        public void SetLayer(string string3)
        {
            LayerName = string3;
            int num = IndexOfGroup(8);
            if (num > -1)
            {
                GroupValues.RemoveAt(num);
                GroupValues.Insert(num, new DxfGroup(8, string3));
            }
            else
            {
                _ = GroupValues.Add(new DxfGroup(8, string3));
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

        public static Block ReadBlock(Reader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            Block block = new();
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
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
                        int code = int.Parse(reader.ReadCurrentLine(), CultureInfo.InvariantCulture);
                        block.AddReplace(code, reader.ReadFiniteCoordinate("BLOCK", value));
                        break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            while (true)
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                if (reader.IsStartElement())
                {
                    string type = reader.ReadNextLine().Trim();
                    if (type == "ENDBLK")
                    {
                        return block;
                    }

                    if (type is "ENDSEC" or "BLOCK")
                    {
                        break;
                    }

                    Entity? entity = Entity.ReadEntity(reader);
                    if (entity != null)
                    {
                        _ = block.AddChild(entity);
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
                LocalizedText.GetRequired("DxfImport.BlockDefinition"), block.BlockName));
        }
    }
}
