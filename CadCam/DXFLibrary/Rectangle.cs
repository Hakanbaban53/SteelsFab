using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Rectangle : Entity
{
	public Rectangle(string string_3, double double_0, double double_1, double double_2)
		: this(string_3)
	{
		method_5(new Data(210, double_0));
		method_5(new Data(220, double_1));
		method_5(new Data(230, double_2));
	}

	public Rectangle(string string_3)
		: base(CommonEnums.eDXFSections.RECTANGLE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[9] { 39, 10, 20, 30, 40, 41, 210, 220, 230 });
		method_0(new SeqEnd(string_3));
	}

	public void AddVertex(Vertex vertex_0)
	{
		method_1(method_4() - 1, vertex_0);
	}

	public void AddVertex(double double_0, double double_1)
	{
		AddVertex(new Vertex(double_0, double_1, layer));
	}
}
