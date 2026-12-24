using SteelsCAM.CadCam.Errors;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal abstract class Element
    {
        internal DxfGroup data_0 = new(-10, 0);

        internal DxfGroup data_1 = new(-10, 0);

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

        public string Name => FindGroup(2).Value.ToString() ?? string.Empty;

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

        internal int AddGroup(DxfGroup data_2)
        {
            return !IsAccepted(data_2) ? throw new DxfElementException() : GroupValues.Add(data_2);
        }

        internal void InsertGroup(int int_0, DxfGroup data_2)
        {
            if (!IsAccepted(data_2))
            {
                throw new DxfElementException();
            }
            GroupValues.Insert(int_0, data_2);
        }

        internal DxfGroup GetGroupAt(int int_0)
        {
            return GroupValues[int_0] is DxfGroup value ? value : throw new DxfElementException();
        }

        internal int IndexOfGroup(int int_0)
        {
            foreach (DxfGroup datum in GroupValues)
            {
                if (datum.Code == int_0)
                {
                    return GroupValues.IndexOf(datum);
                }
            }
            return -1;
        }

        internal DxfGroup FindGroup(int int_0)
        {
            foreach (DxfGroup datum in GroupValues)
            {
                if (datum.Code == int_0)
                {
                    return datum;
                }
            }
            return new DxfGroup(-10, 0);
        }

        internal int GetGroupCount()
        {
            return GroupValues.Count;
        }

        protected bool IsAccepted(DxfGroup data2)
        {
            return AcceptedGroupCodes.Contains(data2.Code) && IsValidGroupValue(data2);
        }

        protected static bool IsValidGroupValue(DxfGroup group)
        {
            return group.Code switch
            {
                >= 290 and <= 299 => group.Value is bool,
                (>= 60 and <= 79) or (>= 170 and <= 179) or (>= 270 and <= 289) or (>= 370 and <= 389) => group.Value is short,
                (>= 90 and <= 99) or 1071 => group.Value is int,
                (>= 10 and <= 59) or (>= 110 and <= 149) or (>= 210 and <= 239) or (>= 1010 and <= 1059) => group.Value is double or float,
                100 or 102 or 105 or 999 or (>= 300 and <= 369) or (>= 390 and <= 399) or (>= 410 and <= 419) => group.Value is string { Length: <= 255 },
                (>= 0 and <= 9) or (>= 1000 and <= 1009) => group.Value is string,
                _ => false
            };
        }

        public void AddReplace(int int0, object object0)
        {
            int num = IndexOfGroup(int0);
            if (num == -1)
            {
                _ = AddGroup(new DxfGroup(int0, object0));
                return;
            }
            GroupValues.RemoveAt(num);
            InsertGroup(num, new DxfGroup(int0, object0));
        }

        public void AddData(int int0, object object0)
        {
            _ = AddGroup(new DxfGroup(int0, object0));
        }

        internal ArrayList GetChildren()
        {
            return ChildElements;
        }
    }
}
