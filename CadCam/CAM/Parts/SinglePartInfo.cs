using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts;

[Serializable]
[ProtoContract]
public class SinglePartInfo : BasePartInfo
{
	[NonSerialized]
	private ExtraInfo mExtraInfo;

	[ProtoMember(1, AsReference = true)]
	public IDrawObject RealPart { get; set; }

	[ProtoMember(2)]
	public new int TotalParts
	{
		get
		{
			return base.TotalParts;
		}
		set
		{
			base.TotalParts = value;
#if WINDOWS
			UpdateTotalPartsQuantity();
#endif
		}
	}

	public ExtraInfo ExtraInfo
	{
		get
		{
			return mExtraInfo;
		}
		set
		{
			mExtraInfo = value;
		}
	}

	public SinglePartInfo()
	{
		mExtraInfo = new ExtraInfo();
	}

#if WINDOWS
	public override void UpdateTotalPartsQuantity()
	{
		PartPanelHelper.UpdateDependentPartsQuantities(this);
	}
#endif
}
