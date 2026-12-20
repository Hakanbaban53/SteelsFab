using System.Threading;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public interface ICanvas
    {
        CommonEnums.CanvasType Type { get; }

        CommonEnums.eCommandType CommandType { get; }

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
