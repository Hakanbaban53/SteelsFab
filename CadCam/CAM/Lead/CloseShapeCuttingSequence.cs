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

        private CloseShapeCuttingSequence(IEnumerable<BevelCuttingType> bevelCuttingTypes)
        {
            BevelCuttingSequence = bevelCuttingTypes;
        }

        private void SetBevelCuttingSequence(IEnumerable<BevelCuttingType> bevelCuttingSequence)
        {
            BevelCuttingSequence = bevelCuttingSequence;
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

        public static bool IsNullOrEmpty([NotNullWhen(false)] CloseShapeCuttingSequence? closeShapeCuttingSequence)
        {
            return closeShapeCuttingSequence == null || closeShapeCuttingSequence.BevelCuttingSequence == null || !closeShapeCuttingSequence.BevelCuttingSequence.Any();
        }

        public static List<BevelCuttingType> GetDefaultBevelCuttingSequence()
        {
            return [.. defaultCuttingDequence];
        }

        public static List<BevelCuttingType> GetBevelCuttingSequence(CloseShapeCuttingSequence? closeShapeCuttingSequence)
        {
            return IsNullOrEmpty(closeShapeCuttingSequence)
                ? GetDefaultBevelCuttingSequence()
                : [.. closeShapeCuttingSequence.BevelCuttingSequence];
        }

        public static void SetCloseShapeCuttingSequence(CloseShapeTool? closeShape, IEnumerable<BevelCuttingType> items)
        {
            if (closeShape != null)
            {
                if (closeShape.CloseShapeCuttingSequence == null)
                {
                    closeShape.CloseShapeCuttingSequence = new CloseShapeCuttingSequence(items);
                }
                else
                {
                    closeShape.CloseShapeCuttingSequence.SetBevelCuttingSequence(items);
                }
            }
        }

        public static void SetCloseShapeCuttingSequence(CAMShapeTool? camShapeTool, IEnumerable<BevelCuttingType> items)
        {
            if (camShapeTool != null)
            {
                SetCloseShapeCuttingSequence(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer, items);
                camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
                {
                    SetCloseShapeCuttingSequence(closeShape, items);
                });
            }
        }
    }
}
