using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Threading;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal interface ICanvas
    {
        CommonEnums.CanvasType Type { get; }

        CommonEnums.ECommandType CommandType { get; }

        CoOrdinateHelper CoOrdinateSys { get; }

        IModel DataModel { get; }

        RectangleF CanvasRect { get; }

        Configuration ConfigurationSettings { get; }

        RectangleF ViewPort { get; set; }

        CancellationToken CancellationToken { get; set; }

        int CommandTypeToIgnore();

        void UpdateConfiguration();
    }
}
