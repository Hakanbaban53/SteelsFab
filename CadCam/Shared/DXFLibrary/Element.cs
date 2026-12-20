using System.Collections;
using System.Runtime.CompilerServices;

namespace DXFLibrary
{
    public abstract class Element
    {
        internal Data data_0 = new(-10, 0);

        internal Data data_1 = new(-10, 0);

        protected ArrayList data;

        protected ArrayList elements;

        protected ArrayList dataAcceptanceList;

        protected ArrayList elementAcceptanceList;

        internal string string_0;

        public bool IsVariable;

        [field: CompilerGenerated]
        public string LayerName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string Name => method_10(2).data.ToString();

        protected Element()
        {
            data = [];
            elements = [];
            dataAcceptanceList = [];
            elementAcceptanceList = [];
        }

        public Element(string string_2)
        {
            string_0 = string_2;
        }

        internal int method_0(Element element_0)
        {
            return !IsAccepted() ? throw new Exception0() : elements.Add(element_0);
        }

        internal void method_1(int int_0, Element element_0)
        {
            if (!IsAccepted())
            {
                throw new Exception0();
            }
            elements.Insert(int_0, element_0);
        }

        internal Element method_3(int int_0)
        {
            return (Element)elements[int_0];
        }

        internal int method_4()
        {
            return elements.Count;
        }

        internal int method_5(Data data_2)
        {
            return !IsAccepted(data_2) ? throw new Exception0() : data.Add(data_2);
        }

        internal void method_6(int int_0, Data data_2)
        {
            if (!IsAccepted(data_2))
            {
                throw new Exception0();
            }
            data.Insert(int_0, data_2);
        }

        internal Data method_8(int int_0)
        {
            return (Data)data[int_0];
        }

        internal int method_9(int int_0)
        {
            foreach (Data datum in data)
            {
                if (datum.code == int_0)
                {
                    return data.IndexOf(datum);
                }
            }
            return -1;
        }

        internal Data method_10(int int_0)
        {
            foreach (Data datum in data)
            {
                if (datum.code == int_0)
                {
                    return datum;
                }
            }
            return new Data(-10, 0);
        }

        internal int method_11()
        {
            return data == null ? 0 : data.Count;
        }

        protected bool IsAccepted(Data data_2)
        {
            return dataAcceptanceList.Contains(data_2.code) && isCorectData(data_2);
        }

        protected bool IsAccepted()
        {
            return true;
        }

        protected bool isCorectData(Data data_2)
        {
            if (data_2.code is >= 290 and <= 299)
            {
                return data_2.data.GetType().ToString() == "System.Boolean";
            }
            if (data_2.code is >= 60 and <= 79 or >= 270 and <= 289 or >= 370 and <= 389 or >= 170 and <= 179)
            {
                return data_2.data.GetType().ToString() == "System.Int16";
            }
            if (data_2.code is >= 90 and <= 99 or 1071)
            {
                return data_2.data.GetType().ToString() == "System.Int32";
            }
            if (data_2.code is >= 10 and <= 59 or >= 110 and <= 149 or >= 210 and <= 239 or >= 1010 and <= 1059)
            {
                return data_2.data.GetType().ToString() == "System.Double" || data_2.data.GetType().ToString() == "System.Single";
            }
            if (data_2.code is not 100 and not 102 and not 105 and not 999 and (< 300 or > 369) and (< 390 or > 399) and (< 410 or > 419))
            {
                if (data_2.code is >= 0 and <= 9 or >= 1000 and <= 1009)
                {
                    return data_2.data.GetType().ToString() == "System.String";
                }
                return false;
            }
            return data_2.data.GetType().ToString() == "System.String" && ((string)data_2.data).Length <= 255;
        }

        public void AddReplace(int int_0, object object_0)
        {
            int num = method_9(int_0);
            if (num == -1)
            {
                _ = method_5(new Data(int_0, object_0));
                return;
            }
            data.RemoveAt(num);
            method_6(num, new Data(int_0, object_0));
        }

        public void AddData(int int_0, object object_0)
        {
            _ = method_5(new Data(int_0, object_0));
        }

        internal ArrayList method_12()
        {
            return elements ?? [];
        }
    }
}
