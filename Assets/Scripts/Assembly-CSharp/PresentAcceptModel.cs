using System;
using System.Collections.Generic;

[Serializable]
public class PresentAcceptModel
{
	public List<int> acceptedIds;

	public List<AcceptItemNumModel> typeAcceptedNumMap;

	public List<int> acceptClientIds;

	public List<AcceptItemNumModel> typeAcceptClientNumMap;

	public List<string> errorMap;

	public List<PresentDetailModel> nextPresents;

	public bool hasNext;
}
