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

        [CompilerGenerated]
        private string string_1;

        public string LayerName
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        public string Name => method_10(2).data.ToString();

        protected Element()
        {
            data = new ArrayList();
            elements = new ArrayList();
            dataAcceptanceList = new ArrayList();
            elementAcceptanceList = new ArrayList();
        }

        public Element(string string_2)
        {
            string_0 = string_2;
        }

        internal int method_0(Element element_0)
        {
            if (!IsAccepted())
            {
                throw new Exception0();
            }
            return elements.Add(element_0);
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
            if (!IsAccepted(data_2))
            {
                throw new Exception0();
            }
            return data.Add(data_2);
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
            foreach (Data datum in this.data)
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
            if (data == null)
            {
                return 0;
            }
            return data.Count;
        }

        protected bool IsAccepted(Data data_2)
        {
            if (dataAcceptanceList.Contains(data_2.code))
            {
                return isCorectData(data_2);
            }
            return false;
        }

        protected bool IsAccepted()
        {
            return true;
        }

        protected bool isCorectData(Data data_2)
        {
            if (data_2.code >= 290 && data_2.code <= 299)
            {
                if (data_2.data.GetType().ToString() == "System.Boolean")
                {
                    return true;
                }
                return false;
            }
            if ((data_2.code >= 60 && data_2.code <= 79) || (data_2.code >= 270 && data_2.code <= 289) || (data_2.code >= 370 && data_2.code <= 389) || (data_2.code >= 170 && data_2.code <= 179))
            {
                if (data_2.data.GetType().ToString() == "System.Int16")
                {
                    return true;
                }
                return false;
            }
            if ((data_2.code >= 90 && data_2.code <= 99) || data_2.code == 1071)
            {
                if (data_2.data.GetType().ToString() == "System.Int32")
                {
                    return true;
                }
                return false;
            }
            if ((data_2.code >= 10 && data_2.code <= 59) || (data_2.code >= 110 && data_2.code <= 149) || (data_2.code >= 210 && data_2.code <= 239) || (data_2.code >= 1010 && data_2.code <= 1059))
            {
                if (!(data_2.data.GetType().ToString() == "System.Double") && !(data_2.data.GetType().ToString() == "System.Single"))
                {
                    return false;
                }
                return true;
            }
            if (data_2.code != 100 && data_2.code != 102 && data_2.code != 105 && data_2.code != 999 && (data_2.code < 300 || data_2.code > 369) && (data_2.code < 390 || data_2.code > 399) && (data_2.code < 410 || data_2.code > 419))
            {
                if ((data_2.code >= 0 && data_2.code <= 9) || (data_2.code >= 1000 && data_2.code <= 1009))
                {
                    if (data_2.data.GetType().ToString() == "System.String")
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            if (data_2.data.GetType().ToString() == "System.String" && ((string)data_2.data).Length <= 255)
            {
                return true;
            }
            return false;
        }

        public void AddReplace(int int_0, object object_0)
        {
            int num = method_9(int_0);
            if (num == -1)
            {
                method_5(new Data(int_0, object_0));
                return;
            }
            data.RemoveAt(num);
            method_6(num, new Data(int_0, object_0));
        }

        public void AddData(int int_0, object object_0)
        {
            method_5(new Data(int_0, object_0));
        }

        internal ArrayList method_12()
        {
            if (elements == null)
            {
                return new ArrayList();
            }
            return elements;
        }
    }
}
