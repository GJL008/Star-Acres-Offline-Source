using System.Collections.Generic;

public class XMLNode
{
	public XMLNode parent;

	public string tag = string.Empty;

	public List<XMLNode> children = new List<XMLNode>();

	public string content = string.Empty;

	public Dictionary<string, string> attributes = new Dictionary<string, string>();

	public XMLNode(string tagArg)
	{
		tag = tagArg;
	}

	public string Serialize(bool newlines, int spacesNumber)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string empty = string.Empty;
		if (newlines)
		{
			empty += "  ";
			for (int i = 0; i < spacesNumber; i++)
			{
				text2 += " ";
			}
			text = "\n";
		}
		string text3 = text2 + "<" + tag;
		string text4;
		foreach (string key in attributes.Keys)
		{
			text4 = text3;
			text3 = text4 + " " + key + "=\"" + attributes[key] + "\"";
		}
		text3 += ">";
		foreach (XMLNode child in children)
		{
			text3 = text3 + text + child.Serialize(newlines, spacesNumber + 2);
		}
		if (content != string.Empty)
		{
			text3 += content;
		}
		text3 += text;
		text4 = text3;
		return text4 + text2 + "</" + tag + ">";
	}

	public void AddChild(XMLNode child)
	{
		child.parent = this;
		children.Add(child);
	}
}
