using System;
using System.Collections.Generic;

[Serializable]
public class PresentListModel : BaseModel<PresentListModel>
{
	public int pageNum;

	public bool hasNext;

	public List<PresentDetailModel> list;

	public PresentAcceptModel acceptList;

	public MyModel my;
}
