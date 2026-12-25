using System;
using System.Collections.Generic;

[Serializable]
public class NyankoModel
{
	[Serializable]
	public class Option
	{
		public int[] ac = new int[0];

		public Option()
		{
		}

		public Option(int[] _accessories)
		{
			ac = _accessories;
		}
	}

	public Option[] options = new Option[0];

	public Dictionary<string, int> workInfoTable = new Dictionary<string, int>();
}
