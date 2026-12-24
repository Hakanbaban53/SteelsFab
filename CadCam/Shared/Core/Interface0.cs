using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Threading;

internal interface IInterface0
{
    CancellationToken CancellationToken_0 { get; set; }

    List<IDrawObject> Open(string FileName);

    List<IDrawObject> Open(string[] FileName);

    bool Save(List<IDrawObject> lstObjects, string FileName);
}
