using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class NestingReport
    {
        [field: CompilerGenerated]
        public NestingReportHeader Header
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<NestingReportHeader> Headers
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<NestingReportSheet> Content
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
