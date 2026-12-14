using System;
using System.Collections.Generic;
using System.IO;
using System.Printing;
using System.Xml;

namespace SteelsCAM.Printing.Utils;

public static class XpsPrinterUtils
{
	public static Dictionary<string, string> GetInputBins(PrintQueue printQueue)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		MemoryStream printCapabilitiesAsXml = printQueue.GetPrintCapabilitiesAsXml();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(printCapabilitiesAsXml);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace(xmlDocument.DocumentElement.Prefix, xmlDocument.DocumentElement.NamespaceURI);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//psf:Feature[@name='psk:JobInputBin']/psf:Option", xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			dictionary.Add(item.LastChild.InnerText, item.Attributes["name"].Value);
		}
		return dictionary;
	}

	public static PrintTicket ModifyPrintTicket(PrintTicket ticket, string featureName, string newValue)
	{
		if (ticket == null)
		{
			throw new ArgumentNullException("ticket");
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(ticket.GetXmlStream());
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace(xmlDocument.DocumentElement.Prefix, xmlDocument.DocumentElement.NamespaceURI);
		const string xpath = "//psf:Feature[contains(@name, 'InputBin')]/psf:Option";
		XmlNode xmlNode = xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager);
		if (xmlNode != null)
		{
			xmlNode.Attributes["name"].Value = newValue;
		}
		MemoryStream memoryStream = new MemoryStream();
		xmlDocument.Save(memoryStream);
		memoryStream.Position = 0L;
		return new PrintTicket(memoryStream);
	}
}
