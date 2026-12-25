using System;
using System.Collections.Generic;

[Serializable]
public class FunctionNoteRecvModel : BaseModel<FunctionNoteRecvModel>
{
	public List<FunctionNoteElementModel> elements;
}
