using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    [ProtoContract(AsReferenceDefault = true)]
    internal interface IPartInfo
        : ICloneable
    {
        bool IsVisible { get; set; }

        string? Title { get; set; }

        int TotalParts { get; set; }

        int NestedParts { get; set; }

        int RemainingParts { get; }

        IDrawObject? Part { get; set; }

        string? DrawingFillColor { get; set; }

        string? Data { get; set; }

        Dictionary<IPartInfo, int>? ParentParts { get; set; }

        HashSet<IPartInfo>? DependentParts { get; set; }

        bool Exclude { get; set; }

        void UpdateNestedPartQuantity(int quantity, int sheetRepeatCount);

        void Inflect(int inflectQuantity);

        void UpdateTotalPartsQuantity();
    }
}
