using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract(SkipConstructor = true)]
    internal class CloseShapeCuttingSequence
    {
        private static readonly List<BevelCuttingType> defaultCuttingDequence = [BevelCuttingType.Side];

        [field: ProtoMember(1)]
        [LegacyName("mBevelCuttingSequence")]
        public IEnumerable<BevelCuttingType> BevelCuttingSequence { get; private set; } = defaultCuttingDequence;

        private CloseShapeCuttingSequence(IEnumerable<BevelCuttingType> ienumerable_0)
        {
            BevelCuttingSequence = ienumerable_0;
        }

        private void SetBevelCuttingSequence(IEnumerable<BevelCuttingType> ienumerable_0)
        {
            BevelCuttingSequence = ienumerable_0;
        }

        public CloseShapeCuttingSequence Clone()
        {
            return new CloseShapeCuttingSequence([.. BevelCuttingSequence]);
        }

        public override string ToString()
        {
            string text;
            if (BevelCuttingSequence.Any())
            {
                text = BevelCuttingSequence.ElementAt(0).ToString();
                foreach (BevelCuttingType item in BevelCuttingSequence.Skip(1))
                {
                    text = text + " | " + item;
                }
            }
            else
            {
                text = "Not Defined";
            }
            return text;
        }

        public static bool IsNullOrEmpty([NotNullWhen(false)] CloseShapeCuttingSequence? closeShapeCuttingSequence0)
        {
            return closeShapeCuttingSequence0 == null || closeShapeCuttingSequence0.BevelCuttingSequence == null || !closeShapeCuttingSequence0.BevelCuttingSequence.Any();
        }

        public static List<BevelCuttingType> GetDefaultBevelCuttingSequence()
        {
            return [.. defaultCuttingDequence];
        }

        public static List<BevelCuttingType> GetBevelCuttingSequence(CloseShapeCuttingSequence? closeShapeCuttingSequence0)
        {
            return IsNullOrEmpty(closeShapeCuttingSequence0)
                ? GetDefaultBevelCuttingSequence()
                : [.. closeShapeCuttingSequence0.BevelCuttingSequence];
        }

        public static void SetCloseShapeCuttingSequence(CloseShapeTool? closeShapeTool0, IEnumerable<BevelCuttingType> ienumerable0)
        {
            if (closeShapeTool0 != null)
            {
                if (closeShapeTool0.CloseShapeCuttingSequence == null)
                {
                    closeShapeTool0.CloseShapeCuttingSequence = new CloseShapeCuttingSequence(ienumerable0);
                }
                else
                {
                    closeShapeTool0.CloseShapeCuttingSequence.SetBevelCuttingSequence(ienumerable0);
                }
            }
        }

        public static void SetCloseShapeCuttingSequence(CAMShapeTool? camshapeTool0, IEnumerable<BevelCuttingType> ienumerable0)
        {
            if (camshapeTool0 != null)
            {
                SetCloseShapeCuttingSequence(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, ienumerable0);
                camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    SetCloseShapeCuttingSequence(closeShapeTool_0, ienumerable0);
                });
            }
        }
    }
}
