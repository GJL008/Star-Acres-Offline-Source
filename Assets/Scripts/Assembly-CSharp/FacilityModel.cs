using System;
using System.Collections.Generic;

[Serializable]
public class FacilityModel
{
	public List<string> time = new List<string>();

	public List<string> item = new List<string>();

	public List<string> completion_item = new List<string>();

	public int[] frame_count = new int[27];
}
