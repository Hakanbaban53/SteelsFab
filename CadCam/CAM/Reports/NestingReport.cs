using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class NestingReport
    {
        [CompilerGenerated]
        private NestingReportHeader nestingReportHeader_0;

        [CompilerGenerated]
        private List<NestingReportHeader> list_0;

        [CompilerGenerated]
        private List<NestingReportSheet> list_1;

        public NestingReportHeader Header
        {
            [CompilerGenerated]
            get
            {
                return nestingReportHeader_0;
            }
            [CompilerGenerated]
            set
            {
                nestingReportHeader_0 = value;
            }
        }

        public List<NestingReportHeader> Headers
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

        public List<NestingReportSheet> Content
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }
    }
}
