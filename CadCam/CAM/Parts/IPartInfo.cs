using System;
using System.Collections.Generic;
#if WINDOWS
using System.Windows.Media;
#endif
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts;

[ProtoContract(AsReferenceDefault = true)]
public interface IPartInfo
#if WINDOWS
	: ICloneable
#endif
{
	bool IsVisible { get; set; }

	string Title { get; set; }

	int TotalParts { get; set; }

	int NestedParts { get; set; }

	int RemainingParts { get; }

	IDrawObject Part { get; set; }

	string DrawingFillColor { get; set; }

	string Data { get; set; }

#if WINDOWS
	Brush Background { get; set; }
#endif

	Dictionary<IPartInfo, int> ParentParts { get; set; }

	HashSet<IPartInfo> DependentParts { get; set; }

	bool Exclude { get; set; }

	void UpdateNestedPartQuantity(int quantity, int sheetRepeatCount);

	void Inflect(int inflectQuantity);

	void UpdateTotalPartsQuantity();
}
