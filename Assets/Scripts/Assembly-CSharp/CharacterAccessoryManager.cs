using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterAccessoryManager : MonoBehaviour
{
	private Dictionary<string, Accessory> m_AccessoryTable = new Dictionary<string, Accessory>();

	private List<Accessory> m_AccessoryList = new List<Accessory>();

	private Dictionary<string, Accessory> m_AccessoryPrefabList = new Dictionary<string, Accessory>();

	private Character m_Character;

	public bool CanUnset()
	{
		return IsAnyWearing();
	}

	public void SetAccessories(List<Accessory> accessories, bool isGameLayer = true)
	{
		foreach (Accessory accessory in accessories)
		{
			SetAccessory(accessory, isGameLayer);
		}
	}

	public void SetAccessory(string name, bool isGameLayer = true)
	{
		if (IsWearing(name))
		{
			Debug.Log("@@@@ IsWearing " + name);
			return;
		}
		GameObject accessoryResource = AccessoryResourceHolder.I.GetAccessoryResource(name);
		Accessory component = accessoryResource.GetComponent<Accessory>();
		if (component == null)
		{
			Debug.LogWarning("@@@@ " + name + " isn't contain the Accessory.");
		}
		else
		{
			SetAccessory(component, isGameLayer);
		}
	}

	public void SetWearAccessory(string name, bool isGameLayer = true)
	{
		GameObject accessoryResource = AccessoryResourceHolder.I.GetAccessoryResource(name);
		WearAccessoryInfo component = accessoryResource.GetComponent<WearAccessoryInfo>();
		if (component == null)
		{
			Debug.LogWarning("@@@@ " + name + " isn't contain the WearAccessoryInfo.");
		}
		else
		{
			SetAccessories(component.AccessoryList, isGameLayer);
		}
	}

	public void SetAccessory(Accessory accessoryPrefab, bool isGameLayer = true)
	{
		if (m_Character == null)
		{
			m_Character = GetComponent<Character>();
		}
		if (IsWearing(accessoryPrefab.name))
		{
			return;
		}
		Accessory accessory = Object.Instantiate(accessoryPrefab);
		accessory.name = accessory.name.Replace("(Clone)", string.Empty);
		Transform transform = accessory.transform;
		transform.parent = m_Character.transform;
		transform.localPosition = Vector3.zero;
		int layer = ((!isGameLayer) ? LayerMask.NameToLayer("Nyanko UI") : LayerMask.NameToLayer("Game"));
		accessory.gameObject.layer = layer;
		foreach (Transform item in TransformUtil.FindChildRecursive(accessory.transform))
		{
			item.gameObject.layer = layer;
		}
		m_AccessoryTable.Add(accessoryPrefab.name, accessory);
		m_AccessoryList.Add(accessory);
		m_AccessoryPrefabList.Add(accessoryPrefab.name, accessoryPrefab);
	}

	public void UnsetAccessory(string name)
	{
		Accessory value;
		if (m_AccessoryTable.TryGetValue(name, out value))
		{
			m_AccessoryList.Remove(value);
			m_AccessoryTable.Remove(name);
			m_AccessoryPrefabList.Remove(name);
			Object.Destroy(value.gameObject);
		}
	}

	public void UnSetAccessoryAll()
	{
		string[] array = new string[m_AccessoryTable.Count];
		int num = 0;
		foreach (string key in m_AccessoryTable.Keys)
		{
			array[num++] = key;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			UnsetAccessory(text);
		}
	}

	public bool IsWearing(string name)
	{
		return m_AccessoryTable.ContainsKey(name);
	}

	public bool HasSpecialMotion()
	{
		foreach (Accessory accessory in m_AccessoryList)
		{
			if (accessory.wearAccessoryInfo.SpecialMotion != CharaAnime.None)
			{
				return true;
			}
		}
		return false;
	}

	public List<WearAccessoryInfo> GetWearAccessoryInfos()
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		foreach (Accessory accessory in m_AccessoryList)
		{
			if (!list.Contains(accessory.wearAccessoryInfo))
			{
				list.Add(accessory.wearAccessoryInfo);
			}
		}
		return list;
	}

	public List<WearAccessoryInfo> GetSpecialMotions()
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		foreach (Accessory accessory in m_AccessoryList)
		{
			if (accessory.wearAccessoryInfo.SpecialMotion != CharaAnime.None && !list.Contains(accessory.wearAccessoryInfo))
			{
				list.Add(accessory.wearAccessoryInfo);
			}
		}
		return list;
	}

	public void ChangeAccessory(Vector3 catpos)
	{
		Accessory accessory = GetAccessoryList().FirstOrDefault((Accessory _) => true);
		if (accessory != null)
		{
			string text = accessory.name.Replace("(Clone)", string.Empty);
			GameController.sInstance.AccessoryReposit(GameController.GetItemNameByName("WEAR" + text), catpos);
			UnsetAccessory(text);
		}
	}

	private bool IsAnyWearing()
	{
		return m_AccessoryTable.Count > 0;
	}

	public List<Accessory> GetAccessoryList()
	{
		return m_AccessoryList;
	}

	public List<Accessory> GetAccessoryPrefabList()
	{
		return m_AccessoryPrefabList.Values.ToList();
	}

	public int[] GetWearAccessoryInfoIds()
	{
		Dictionary<string, WearAccessoryInfo> dictionary = new Dictionary<string, WearAccessoryInfo>();
		foreach (Accessory accessory in m_AccessoryList)
		{
			if (accessory == null)
			{
				Debug.LogError("@@@ accessory is null.");
			}
			Debug.Log("@@@@ " + accessory.name);
			Debug.Log("@@@@@ " + accessory.wearAccessoryInfo);
			Debug.Log("@@@@@@ " + accessory.wearAccessoryInfo.name);
			if (!dictionary.ContainsKey(accessory.wearAccessoryInfo.name))
			{
				dictionary.Add(accessory.wearAccessoryInfo.name, accessory.wearAccessoryInfo);
			}
		}
		int[] array = new int[dictionary.Count];
		int num = 0;
		foreach (WearAccessoryInfo value in dictionary.Values)
		{
			array[num] = (int)(value.ToItemList() - AccessoryUtil.BEGIN_ITEM_ID);
			num++;
		}
		return array;
	}

	public void SetLayer(string layerName)
	{
		int n = LayerMask.NameToLayer(layerName);
		foreach (KeyValuePair<string, Accessory> item in m_AccessoryTable)
		{
			_SetLayer(item.Value.transform, n);
		}
	}

	private void _SetLayer(Transform t, int n)
	{
		foreach (Transform item in t)
		{
			item.gameObject.layer = n;
			_SetLayer(item, n);
		}
	}

	public void UnSetSamePart(WearAccessoryInfo nextWearInfo)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		List<WearAccessoryInfo> wearAccessoryInfos = GetWearAccessoryInfos();
		if (AccessoryPartUtil.IsHeadContain(nextWearInfo.Part))
		{
			foreach (WearAccessoryInfo item in wearAccessoryInfos)
			{
				if (AccessoryPartUtil.IsHeadContain(item.Part))
				{
					list.Add(item);
				}
			}
		}
		if (AccessoryPartUtil.IsEyeContain(nextWearInfo.Part))
		{
			foreach (WearAccessoryInfo item2 in wearAccessoryInfos)
			{
				if (AccessoryPartUtil.IsEyeContain(item2.Part))
				{
					list.Add(item2);
				}
			}
		}
		if (AccessoryPartUtil.IsMouthContain(nextWearInfo.Part))
		{
			foreach (WearAccessoryInfo item3 in wearAccessoryInfos)
			{
				if (AccessoryPartUtil.IsMouthContain(item3.Part))
				{
					list.Add(item3);
				}
			}
		}
		if (AccessoryPartUtil.IsBodyUpContain(nextWearInfo.Part))
		{
			foreach (WearAccessoryInfo item4 in wearAccessoryInfos)
			{
				if (AccessoryPartUtil.IsBodyUpContain(item4.Part))
				{
					list.Add(item4);
				}
			}
		}
		if (AccessoryPartUtil.IsBodyDownContain(nextWearInfo.Part))
		{
			foreach (WearAccessoryInfo item5 in wearAccessoryInfos)
			{
				if (AccessoryPartUtil.IsBodyDownContain(item5.Part))
				{
					list.Add(item5);
				}
			}
		}
		foreach (WearAccessoryInfo item6 in list)
		{
			item6.AccessoryList.ForEach((Accessory gear) =>
			{
				UnsetAccessory(gear.name);
			});
		}
	}
}
