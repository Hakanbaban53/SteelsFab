using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class SaveRemnantInput
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private StockUsedPortionInfo stockUsedPortionInfo_0;

        [CompilerGenerated]
        private List<RemnantTextMarkInfo> list_0;

        public string Code
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public string UserData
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

        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public double Height
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public StockUsedPortionInfo UsedPortionInfo
        {
            [CompilerGenerated]
            get
            {
                return stockUsedPortionInfo_0;
            }
            [CompilerGenerated]
            set
            {
                stockUsedPortionInfo_0 = value;
            }
        }

        public List<RemnantTextMarkInfo> RemnantMarkTextInfos
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }
    }
}
