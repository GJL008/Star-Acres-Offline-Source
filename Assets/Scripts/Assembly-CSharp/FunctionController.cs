using System.Collections;
using System.Collections.Generic;
using Nyanko;
using UnityEngine;

public class FunctionController : EL_Singleton<FunctionController>
{
	public FunctionNoteSaveModel m_FunctionNoteSaveData;

	private int m_LatestVersion;

	private int m_CachedVersion;

	private Dictionary<string, bool> m_CacheFunctionNote = new Dictionary<string, bool>();

	public static FunctionController I
	{
		get
		{
			return EL_Singleton<FunctionController>.GetInstance();
		}
	}

	protected override void Initialize()
	{
	}

	public bool IsFunctionUnlocked(FunctionType type)
	{
		return type == FunctionType.NONE || m_FunctionNoteSaveData.data.ContainsKey(type.ToString());
	}

	public void OnSaveDataLoaded()
	{
		ExplorerController.sInstance.OnFunctionInfoLoaded();
		FisheryController.sInstance.OnFunctionInfoLoaded();
		GameController.sInstance.m_ItemList.OnFunctionInfoLoaded();
	}

	public void OnFriendSaveDataLoaded()
	{
		ExplorerController.sInstance.OnFriendFunctionInfoLoaded();
		FisheryController.sInstance.OnFriendFunctionInfoLoaded();
	}

	public void AddUnlockedFunction(FunctionType type)
	{
		if (m_FunctionNoteSaveData.data.ContainsKey(type.ToString()))
		{
			m_FunctionNoteSaveData.data[type.ToString()] = true;
		}
		else
		{
			m_FunctionNoteSaveData.data.Add(type.ToString(), true);
		}
	}

	public bool HasPrefsAccessorFunction(FunctionType type)
	{
		string key = type.ToString();
		if (m_LatestVersion != m_CachedVersion)
		{
			string functionNote = PrefsAccessor.GetFunctionNote();
			if (!string.IsNullOrEmpty(functionNote))
			{
				m_CacheFunctionNote = new Dictionary<string, bool>();
				FunctionNotePrefsModel functionNotePrefsModel = JsonToElement(functionNote);
				foreach (KeyValuePair<string, bool> datum in functionNotePrefsModel.data)
				{
					m_CacheFunctionNote.Add(datum.Key, datum.Value);
				}
			}
		}
		if (m_CacheFunctionNote.ContainsKey(key) && m_CacheFunctionNote[key])
		{
			return true;
		}
		return false;
	}

	private void Start()
	{
		FunctionCheckState.m_HasServerParamLoaded = true;
		FunctionCheckState.m_IsServerRequestSuccess = false;
	}

	private string ElementToJSon(List<FunctionNoteElementModel> elements)
	{
		FunctionNotePrefsModel model = new FunctionNotePrefsModel();
		elements.ForEach((FunctionNoteElementModel obj) =>
		{
			model.data.Add(obj.functionKey, obj.isEnable);
		});
		return Nyanko.JSONSerializer.Serialize(model);
	}

	private FunctionNotePrefsModel JsonToElement(string jsonData)
	{
		return Nyanko.JSONSerializer.Deserialize<FunctionNotePrefsModel>(jsonData);
	}
}
