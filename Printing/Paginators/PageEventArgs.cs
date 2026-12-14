using System;

namespace SteelsCAM.Printing.Paginators;

public class PageEventArgs : EventArgs
{
	private readonly int _pageNumber;

	public int PageNumber => _pageNumber;

	public PageEventArgs(int pageNumber)
	{
		_pageNumber = pageNumber;
	}
}
