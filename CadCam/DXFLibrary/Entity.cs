using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public abstract class Entity : Element
{
	[CompilerGenerated]
	private string string_2;

	public string Comment
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public string layer
	{
		get
		{
			return (string)method_10(8).data;
		}
		set
		{
			AddReplace(8, string_0);
		}
	}

	public Entity(string string_3, string string_4)
	{
		dataAcceptanceList.AddRange(new int[17]
		{
			0, 5, 102, 330, 360, 100, 67, 410, 8, 6,
			62, 370, 48, 60, 92, 310, 999
		});
		data_0 = new Data(0, string_3);
		method_5(new Data(8, string_4));
	}

	public Entity()
	{
	}

	public static Entity ReadEntity(Reader reader_0)
	{
		reader_0.IncreaseCurrentLineNumberBy1();
		while (true)
		{
			if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LINE))
			{
				if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ARC))
				{
					if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.CIRCLE))
					{
						if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.TEXT))
						{
							if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.SOLID))
							{
								if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.SPLINE))
								{
									if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.POLYLINE))
									{
										if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.LWPOLYLINE))
										{
											if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ELLIPSE))
											{
												if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.INSERT))
												{
													if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.DIMENSION))
													{
														if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.MTEXT))
														{
															if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.POINT))
															{
																if (reader_0.IsEndSection())
																{
																	break;
																}
																reader_0.ThrowExceptionIfEOFBeforeExpected();
																reader_0.IncreaseCurrentLineNumberBy1();
																continue;
															}
															reader_0.IncreaseCurrentLineNumberBy1();
															return Point.DxfPointRead(reader_0);
														}
														reader_0.IncreaseCurrentLineNumberBy1();
														return MText.DxfTextRead(reader_0);
													}
													reader_0.IncreaseCurrentLineNumberBy1();
													return Dimension.DxfDimensionRead(reader_0);
												}
												reader_0.IncreaseCurrentLineNumberBy1();
												return Insert.DxfInsertRead(reader_0);
											}
											reader_0.IncreaseCurrentLineNumberBy1();
											return Ellipse.DxfEllipseRead(reader_0);
										}
										reader_0.IncreaseCurrentLineNumberBy1();
										return LWPolyLine.DxfLWPolyLineRead(reader_0);
									}
									reader_0.IncreaseCurrentLineNumberBy1();
									return PolyLine.DxfPolyLineRead(reader_0);
								}
								reader_0.IncreaseCurrentLineNumberBy1();
								return SpLine.DxfSpLineRead(reader_0);
							}
							reader_0.IncreaseCurrentLineNumberBy1();
							return null;
						}
						reader_0.IncreaseCurrentLineNumberBy1();
						return Text.DxfTextRead(reader_0);
					}
					reader_0.IncreaseCurrentLineNumberBy1();
					return Circle.DxfCircleRead(reader_0);
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				return Arc.DxfArcRead(reader_0);
			}
			reader_0.IncreaseCurrentLineNumberBy1();
			return Line.DxfLineRead(reader_0);
		}
		return null;
	}
}
