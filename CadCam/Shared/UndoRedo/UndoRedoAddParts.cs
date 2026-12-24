using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal sealed class UndoRedoAddParts : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private List<SinglePartInfo> parts;

        internal UndoRedoAddParts(List<SinglePartInfo> parts)
        {
            this.parts = parts;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (canvas is not CamCanvas cam)
            {
                return false;
            }

            List<SinglePartInfo?> entries = [.. parts.Select(part => cam.PartsCollection.OfType<SinglePartInfo>()
                .SingleOrDefault(current => current.RequirePart().Id == part.RequirePart().Id))];
            if (entries.Any(part => part == null || part.NestedParts != 0 || part.DependentParts is { Count: > 0 }))
            {
                return false;
            }

            parts = [.. entries.OfType<SinglePartInfo>()];
            foreach (SinglePartInfo part in parts)
            {
                _ = cam.PartsCollection.Remove(part);
            }

            cam.IsDirty = true;
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (canvas is not CamCanvas cam || parts.Any(part => cam.PartsCollection.Any(current => current.Part?.Id == part.RequirePart().Id)))
            {
                return false;
            }

            foreach (SinglePartInfo part in parts)
            {
                cam.PartsCollection.Add(part);
            }

            cam.IsDirty = true;
            return true;
        }
    }
}
