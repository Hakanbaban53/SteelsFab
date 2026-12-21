using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public abstract class Element
    {
        internal Data data_0 = new(-10, 0);

        internal Data data_1 = new(-10, 0);

        protected ArrayList GroupValues { get; } = [];

        protected ArrayList ChildElements { get; } = [];

        protected HashSet<int> AcceptedGroupCodes { get; } = [];

        internal string? string_0;

        public bool IsVariable { get; set; }

        [field: CompilerGenerated]
        public string? LayerName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string Name => FindGroup(2).data.ToString() ?? string.Empty;

        protected Element()
        {
        }

        protected Element(string string2) : this()
        {
            string_0 = string2;
        }

        internal int AddChild(Element? element)
        {
            return element is null ? -1 : ChildElements.Add(element);
        }

        internal void InsertChild(int int_0, Element element_0)
        {
            ChildElements.Insert(int_0, element_0);
        }

        internal Element? GetChildAt(int int_0)
        {
            return (Element?)ChildElements[int_0];
        }

        internal int GetChildCount()
        {
            return ChildElements.Count;
        }

        internal int AddGroup(Data data_2)
        {
            return !IsAccepted(data_2) ? throw new Exception0() : GroupValues.Add(data_2);
        }

        internal void InsertGroup(int int_0, Data data_2)
        {
            if (!IsAccepted(data_2))
            {
                throw new Exception0();
            }
            GroupValues.Insert(int_0, data_2);
        }

        internal Data GetGroupAt(int int_0)
        {
            return GroupValues[int_0] is Data value ? value : throw new Exception0();
        }

        internal int IndexOfGroup(int int_0)
        {
            foreach (Data datum in GroupValues)
            {
                if (datum.code == int_0)
                {
                    return GroupValues.IndexOf(datum);
                }
            }
            return -1;
        }

        internal Data FindGroup(int int_0)
        {
            foreach (Data datum in GroupValues)
            {
                if (datum.code == int_0)
                {
                    return datum;
                }
            }
            return new Data(-10, 0);
        }

        internal int GetGroupCount()
        {
            return GroupValues.Count;
        }

        protected bool IsAccepted(Data data2)
        {
            return AcceptedGroupCodes.Contains(data2.code) && IsValidGroupValue(data2);
        }

        protected static bool IsValidGroupValue(Data data2)
        {
            if (data2.code is >= 290 and <= 299)
            {
                return data2.data.GetType().ToString() == "System.Boolean";
            }
            return data2.code is (>= 60 and <= 79) or (>= 270 and <= 289) or (>= 370 and <= 389) or (>= 170 and <= 179)
                ? data2.data.GetType().ToString() == "System.Int16"
                : data2.code is (>= 90 and <= 99) or 1071
                ? data2.data.GetType().ToString() == "System.Int32"
                : data2.code is (>= 10 and <= 59) or (>= 110 and <= 149) or (>= 210 and <= 239) or (>= 1010 and <= 1059)
                ? data2.data.GetType().ToString() is "System.Double" or "System.Single"
                : data2.code is not 100 and not 102 and not 105 and not 999 and (< 300 or > 369) and (< 390 or > 399) and (< 410 or > 419)
                ? data2.code is (>= 0 and <= 9) or (>= 1000 and <= 1009) && data2.data.GetType().ToString() == "System.String"
                : data2.data.GetType().ToString() == "System.String" && ((string)data2.data).Length <= 255;
        }

        public void AddReplace(int int0, object object0)
        {
            int num = IndexOfGroup(int0);
            if (num == -1)
            {
                _ = AddGroup(new Data(int0, object0));
                return;
            }
            GroupValues.RemoveAt(num);
            InsertGroup(num, new Data(int0, object0));
        }

        public void AddData(int int0, object object0)
        {
            _ = AddGroup(new Data(int0, object0));
        }

        internal ArrayList GetChildren()
        {
            return ChildElements;
        }
    }
}
