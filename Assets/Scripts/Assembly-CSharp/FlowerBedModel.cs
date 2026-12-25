using System;
using System.Collections.Generic;

[Serializable]
public class FlowerBedModel
{
	[Serializable]
	public class FlowerRecord
	{
		public int count;
	}

	public List<int> map_id = new List<int>();

	public List<string> time = new List<string>();

	public List<int> item = new List<int>();

	public List<int> rese = new List<int>();

	public Dictionary<int, FlowerRecord> record = new Dictionary<int, FlowerRecord>();

	public Dictionary<string, FlowerRecord> n_record = new Dictionary<string, FlowerRecord>();
}
