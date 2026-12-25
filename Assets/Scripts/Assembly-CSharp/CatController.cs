using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CatController : MonoBehaviour
{
	private class DistanceCompare : Comparer<KeyValuePair<float, Character>>
	{
		public override int Compare(KeyValuePair<float, Character> x, KeyValuePair<float, Character> y)
		{
			return x.Key.CompareTo(y.Key);
		}
	}

	private static CatController sInstance;

	private Transform characterBox;

	[SerializeField]
	private GameObject characterPrefab;

	[SerializeField]
	private Transform m_WorkingBox;

	[SerializeField]
	private Transform m_FreeBox;

	private Dictionary<object, Character> workingCharaList = new Dictionary<object, Character>();

	private Dictionary<Character, object> character2workingParam = new Dictionary<Character, object>();

	public static bool EnabledSE = true;

	private static List<Character> m_workingList = new List<Character>();

	private Dictionary<string, int> m_WorkInfoTable = new Dictionary<string, int>();

	private Dictionary<Character, string> m_CharaToWorkInfo = new Dictionary<Character, string>();

	private NyankoModel.Option[] m_Options;

	public static void Farm(Vector3 startPosition, ItemList type)
	{
		sInstance._Work(CharacterState.Farming, startPosition, type, true);
	}

	public static void FlowerBedGrow(Vector3 startPosition, ItemList type)
	{
		sInstance._Work(CharacterState.FlowerBedGrow, startPosition, type, true);
	}

	public static void TreeGrow(Vector3 startPosition, ItemList type)
	{
		sInstance._Work(CharacterState.TreeGrow, startPosition, type, true);
	}

	public static void RockDestroy(GameObject rock)
	{
		sInstance._Work(CharacterState.RockDestroy, rock.transform.localPosition, rock, false);
	}

	public static void TreeDestroy(GameObject tree)
	{
		sInstance._Work(CharacterState.TreeDestroy, tree.transform.localPosition, tree, false);
	}

	public static void CareAnimal(GameObject coop)
	{
		sInstance._Work(CharacterState.CareAnimal, coop.transform.localPosition, coop, true);
	}

	public static void Facility(GameObject facility)
	{
		sInstance._Work(CharacterState.Facility, facility.transform.localPosition, facility, true);
	}

	public static void Amuse(GameObject amuse, Character chara)
	{
		sInstance._Work(chara, CharacterState.AccessoryShop, amuse, false, false);
	}

	public static void Build(GameObject facility)
	{
		sInstance._Work(CharacterState.Build, facility.transform.localPosition, facility, false);
	}

	public static Character Fishing(FishingPoint point)
	{
		return sInstance._Work(CharacterState.Fishing2, point.GetPosition(), point, false);
	}

	public static Character RodBox(FishingRodBox rodbox)
	{
		return sInstance._Work(CharacterState.RodBox, rodbox.transform.parent.parent.localPosition, rodbox, true);
	}

	public static Character Explorer(ExplorerManager explorer)
	{
		return sInstance._Work(CharacterState.Explorer, explorer.transform.localPosition, explorer, true);
	}

	public static Character Fishery(FisheryBoat.CompleteRouteParam fishery)
	{
		return sInstance._Work(CharacterState.Fishery, FisheryManager.sInstance.transform.localPosition, fishery, true);
	}

	public static Character BoatRepair(FisheryManager fishery)
	{
		return sInstance._Work(CharacterState.BoatRepair, FisheryManager.sInstance.transform.localPosition, fishery, true);
	}

	public static IEnumerable<CharacterAccessoryManager> GetCharacterAccessory(bool includeInactive)
	{
		CharacterAccessoryManager[] componentsInChildren = sInstance.m_FreeBox.GetComponentsInChildren<CharacterAccessoryManager>(includeInactive);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			yield return componentsInChildren[i];
		}
		CharacterAccessoryManager[] componentsInChildren2 = sInstance.m_WorkingBox.GetComponentsInChildren<CharacterAccessoryManager>(includeInactive);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			yield return componentsInChildren2[j];
		}
	}

	public static void WatchFishing(Character chara, CharacterState_WatchFishing.Param param)
	{
		chara.ChangeState(CharacterState.WatchFishing, param);
	}

	public static void WatchFishery(Character chara, CharacterState_WatchFishery.Param param)
	{
		chara.ChangeState(CharacterState.WatchFishery, param);
	}

	private Character _Work(CharacterState state, Vector3 position, object param, bool isEnableSameParamWork)
	{
		Character character = _GetNearFreeCat(position);
		_Work(character, state, param, isEnableSameParamWork, false);
		return character;
	}

	private void _Work(Character chara, CharacterState state, object param, bool isEnableSameParamWork, bool resume)
	{
		if (!isEnableSameParamWork || !workingCharaList.ContainsKey(param))
		{
			bool flag = false;
			if (state == CharacterState.AccessoryShop)
			{
				flag = true;
			}
			if (flag)
			{
				workingCharaList.Add(chara, chara);
				character2workingParam.Add(chara, chara);
			}
			else
			{
				workingCharaList.Add(param, chara);
				character2workingParam.Add(chara, param);
			}
			if (resume)
			{
				chara.Resume(state, param);
			}
			else
			{
				chara.ChangeState(state, param);
			}
		}
	}

	public static Character ResumeBuild(GameObject facility)
	{
		return sInstance._Resume(CharacterState.Build, facility);
	}

	public static Character ResumeFacility(GameObject facility)
	{
		return sInstance._Resume(CharacterState.Facility, facility);
	}

	public static Character ResumeAnimal(GameObject coop)
	{
		return sInstance._Resume(CharacterState.CareAnimal, coop);
	}

	public static Character ResumeFarmCare(ItemList type)
	{
		return sInstance._Resume(CharacterState.Farming, type, true);
	}

	public static Character ResumeFlowerBedGrow(ItemList type)
	{
		return sInstance._Resume(CharacterState.FlowerBedGrow, type, true);
	}

	public static Character ResumeTreeGrow(ItemList type)
	{
		return sInstance._Resume(CharacterState.TreeGrow, type, true);
	}

	public static Character ResumeRodBox(FishingRodBox rodbox)
	{
		return sInstance._Resume(CharacterState.RodBox, rodbox, true);
	}

	public static Character ResumeExplorer(ExplorerManager explorer)
	{
		return sInstance._Resume(CharacterState.Explorer, explorer, true);
	}

	public static Character ResumeFishery(FisheryBoat.CompleteRouteParam fishery)
	{
		return sInstance._Resume(CharacterState.Fishery, fishery, true);
	}

	public static Character ResumeBoatRepair(FisheryManager fishery)
	{
		return sInstance._Resume(CharacterState.BoatRepair, fishery, true);
	}

	private Character _Resume(CharacterState state, object param, bool checkAlreadyWorking = false)
	{
		Vector3 vector = Vector3.zero;
		if (param is GameObject)
		{
			vector = ((GameObject)param).transform.position;
		}
		Character character = _CreateCat(vector, _GetCharaId(state, param));
		character.transform.position = vector;
		_Work(character, state, param, checkAlreadyWorking, true);
		return character;
	}

	public static void GotoFreeCatToDecoparts(ObjectManager obj, bool isSetUp = false, int? callCount = null)
	{
		if (obj == null)
		{
			return;
		}
		DecopartsManager component = obj.GetComponent<DecopartsManager>();
		if (component == null || !component.IsTapEnable())
		{
			return;
		}
		component.ResetTapInterval();
		List<KeyValuePair<float, Character>> list = new List<KeyValuePair<float, Character>>();
		Vector3 center = obj.GetCenter();
		Character[] componentsInChildren = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			if (!character.IsPlaying() && character.State != CharacterState.GotoDecoparts && (component.IsWearingEnable() || !(character.m_AccessoryManager != null) || !character.m_AccessoryManager.CanUnset()))
			{
				float sqrMagnitude = (character.transform.localPosition - center).sqrMagnitude;
				list.Add(new KeyValuePair<float, Character>(sqrMagnitude, character));
			}
		}
		list.Sort(new DistanceCompare());
		int a = ((!isSetUp) ? component.attractsWhenCall : component.attracts);
		if (callCount.HasValue)
		{
			a = callCount.Value;
		}
		a = Mathf.Min(a, list.Count);
		for (int j = 0; j < a; j++)
		{
			Character value = list[j].Value;
			value.ChangeState(CharacterState.GotoDecoparts, new CharacterState_GotoDecoparts.Param(obj));
		}
	}

	private void Awake()
	{
		characterBox = base.transform;
		sInstance = this;
	}

	private void Update()
	{
		Character.UpdateInactiveChara();
		_PlayRunningSE();
	}

	private void _PlayRunningSE()
	{
		if (CharacterAnimeManager.PlayRunningSE && CharacterAnimeManager.IsEnabledPlaySE())
		{
			SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
			if (!instance.IsPlayingSE(SoundManager.SE.Running) && EnabledSE)
			{
				instance.PlayLoop(SoundManager.SE.Running);
			}
			CharacterAnimeManager.PlayRunningSE = false;
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().StopSE(SoundManager.SE.Running);
		}
	}

	private static int _CreateNewCharacterID()
	{
		return sInstance.m_WorkingBox.transform.childCount + sInstance.m_FreeBox.transform.childCount;
	}

	private static bool _IsAlreadyWorking(object item, out Character outChara)
	{
		return sInstance.workingCharaList.TryGetValue(item, out outChara);
	}

	private static bool _IsAlreadyWorking(object item)
	{
		Character outChara;
		return _IsAlreadyWorking(item, out outChara);
	}

	public static bool IsAlreadyWorking(GameObject item, out Character outChara)
	{
		return _IsAlreadyWorking(item, out outChara);
	}

	public static bool IsAlreadyWorking(GameObject item)
	{
		return _IsAlreadyWorking(item);
	}

	public static bool IsAlreadyWorking(ItemList item, out Character outChara)
	{
		return _IsAlreadyWorking(item, out outChara);
	}

	public static bool IsAlreadyWorking(ItemList item)
	{
		return _IsAlreadyWorking(item);
	}

	private static Character _GetNearFreeCat(Vector3 position)
	{
		Character result = null;
		float num = float.MaxValue;
		Character[] componentsInChildren = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			float sqrMagnitude = (character.transform.localPosition - position).sqrMagnitude;
			if (!(sqrMagnitude > num))
			{
				num = sqrMagnitude;
				result = character;
			}
		}
		return result;
	}

	public static float _GetFreeCatDistance(Character chara, Vector3 position)
	{
		float num = (chara.transform.localPosition - position).sqrMagnitude;
		if (chara.IsPlaying())
		{
			num += 10000000f;
		}
		if (chara.State == CharacterState.GotoDecoparts)
		{
			num += 100000000f;
		}
		return num;
	}

	public static Character[] GetNearFreeCat(Vector3 position, int maxCount, Character[] excludeCat = null, bool excludeGotoState = false)
	{
		Character[] array = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		if (excludeCat != null && excludeCat.Length > 0)
		{
			array = array.Except(excludeCat).ToArray();
		}
		if (excludeGotoState)
		{
			array = array.Where((Character chara) => chara.State != CharacterState.GotoDecoparts).ToArray();
		}
		Array.Sort(Array.ConvertAll(array, (Character chara) => _GetFreeCatDistance(chara, position)), array);
		int num = ((maxCount >= array.Length) ? array.Length : maxCount);
		Character[] array2 = new Character[num];
		Array.Copy(array, array2, num);
		return array2;
	}

	public static Character[] GetNearFreeWalkCat(Vector3 position, int maxCount, Character[] excludeCat = null, bool excludeGotoState = false)
	{
		Character[] array = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		if (excludeCat != null && excludeCat.Length > 0)
		{
			array = array.Except(excludeCat).ToArray();
		}
		if (excludeGotoState)
		{
			array = array.Where((Character chara) => chara.State != CharacterState.GotoDecoparts).ToArray();
		}
		array = array.Where((Character chara) => chara.State == CharacterState.Walk).ToArray();
		if (array.Length > maxCount)
		{
			Array.Sort(Array.ConvertAll(array, (Character chara) => _GetFreeCatDistance(chara, position)), array);
			Character[] array2 = new Character[maxCount];
			Array.Copy(array, array2, maxCount);
			array = array2;
		}
		return array;
	}

	public static List<Character> GetAllCat()
	{
		List<Character> list = new List<Character>();
		Character[] componentsInChildren = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character item in componentsInChildren)
		{
			list.Add(item);
		}
		Character[] componentsInChildren2 = sInstance.m_WorkingBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character item2 in componentsInChildren2)
		{
			list.Add(item2);
		}
		return list;
	}

	public static void BeginWork(Character chara, CharacterState state, object param, bool resumed)
	{
		Debug.Log("@@@ BeginWork NId[" + chara.m_NId + "]");
		chara.transform.parent = sInstance.m_WorkingBox.transform;
		sInstance.AddToWorkInfo(chara, state, param, resumed);
		if (chara.State != CharacterState.Purchase)
		{
			if (!m_workingList.Contains(chara))
			{
				PlayerController.AddWorkingCatCount(1);
				m_workingList.Add(chara);
			}
			else
			{
				Debug.LogError("Nyanko OverWork... [" + chara.m_NId + " - " + chara.m_NName + "]");
			}
		}
		UIController.SetCatCount();
	}

	public static void EndWork(Character chara)
	{
		chara.transform.parent = sInstance.m_FreeBox.transform;
		sInstance.RemoveFromWorkInfo(chara);
		if (sInstance.character2workingParam.ContainsKey(chara))
		{
			object key = sInstance.character2workingParam[chara];
			sInstance.character2workingParam.Remove(chara);
			sInstance.workingCharaList.Remove(key);
		}
		if (m_workingList.Contains(chara) || chara.State == CharacterState.Purchase)
		{
			PlayerController.AddWorkingCatCount(-1);
			m_workingList.Remove(chara);
		}
		else
		{
			Debug.LogError("Lazy Nyanko... [" + chara.m_NId + " - " + chara.m_NName + "]");
		}
		UIController.SetCatCount();
	}

	public static void JumpFreeCat(int n, Vector3 p)
	{
		if (n == 0)
		{
			return;
		}
		p = CharacterStateBase.NormalizePosition(p);
		Character[] componentsInChildren = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			if (!character.RequestingAbort())
			{
				character.ForceChangeState(CharacterState.DebugJump, p);
				if (--n == 0)
				{
					break;
				}
			}
		}
	}

	public static void CreateFreeCats(int nyankoCount)
	{
		List<int> list = new List<int>();
		MapGridController[] mapGrid = MapController.m_MapGrid;
		bool[] array = new bool[mapGrid.Length];
		Queue<int> queue = new Queue<int>();
		queue.Enqueue(194);
		if (MapController.sInstance.m_BrokenStaircase.HasOpenedStaircase())
		{
			queue.Enqueue(1005);
		}
		int[] array2 = new int[4] { 1, -1, 30, -30 };
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			if (array[num])
			{
				continue;
			}
			array[num] = true;
			list.Add(num);
			int[] array3 = array2;
			foreach (int num2 in array3)
			{
				int num3 = num + num2;
				bool jump;
				bool higtcost;
				if ((uint)num3 < array.Length && !array[num3] && MapController.IsMovable(num, num3, out jump, out higtcost))
				{
					queue.Enqueue(num3);
				}
			}
		}
		int[] array4 = new int[nyankoCount];
		HashSet<int> hashSet = new HashSet<int>();
		Character[] componentsInChildren = sInstance.characterBox.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			hashSet.Add(character.m_NId);
		}
		int num4 = 0;
		int num5 = 0;
		while (num5 < array4.Length)
		{
			if (hashSet.Contains(num4))
			{
				num4++;
				continue;
			}
			array4[num5] = num4;
			num4++;
			num5++;
		}
		for (int k = 0; k < nyankoCount; k++)
		{
			int mapid = list[UnityEngine.Random.Range(0, list.Count)];
			Character character2 = _CreateCat(MapController.GetCharaWalkPositionByMapID(mapid), array4[k]);
			character2.transform.parent = sInstance.m_FreeBox;
		}
	}

	public static Vector3 GetShopPosition()
	{
		return MapController.GetCharaWalkPositionByMapID(164);
	}

	public static Character PurchaseNewCat()
	{
		PlayerController.AddAllCatCount(1);
		PlayerController.AddWorkingCatCount(1);
		Vector3 shopPosition = GetShopPosition();
		Character character = _CreateCat(shopPosition);
		character.SetStartState(CharacterState.Purchase);
		character.transform.parent = sInstance.m_WorkingBox;
		TutorialController.OnPurchaseNewCat(character);
		return character;
	}

	private static Character _CreateCat(Vector3 pos, int id = -1)
	{
		CatController catController = sInstance;
		GameObject gameObject = UnityEngine.Object.Instantiate(catController.characterPrefab);
		gameObject.transform.parent = catController.characterBox;
		Character component = gameObject.GetComponent<Character>();
		component.transform.localPosition = pos;
		component.m_NId = ((id != -1) ? id : _CreateNewCharacterID());
		component.m_NName = string.Empty;
		sInstance._LoadAccessory(component, component.GetComponent<CharacterAccessoryManager>());
		return component;
	}

	public static void DebugRemoveNeetCat()
	{
		Character[] componentsInChildren = sInstance.m_FreeBox.gameObject.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			UnityEngine.Object.Destroy(character.gameObject);
			PlayerController.AddAllCatCount(-1);
		}
	}

	public static NyankoModel CreateSaveData()
	{
		NyankoModel nyankoModel = new NyankoModel();
		nyankoModel.options = _CreateOptionList();
		nyankoModel.workInfoTable = sInstance.m_WorkInfoTable;
		return nyankoModel;
	}

	public static void ReductionCharaId()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Character[] componentsInChildren = sInstance.m_WorkingBox.GetComponentsInChildren<Character>();
		foreach (Character character in componentsInChildren)
		{
			hashSet.Add(character.m_NId);
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (KeyValuePair<string, int> item in sInstance.m_WorkInfoTable)
		{
			if (!hashSet.Contains(item.Value))
			{
				hashSet2.Add(item.Key);
			}
		}
		foreach (string item2 in hashSet2)
		{
			sInstance.m_WorkInfoTable.Remove(item2);
		}
	}

	private static NyankoModel.Option[] _CreateOptionList()
	{
		NyankoModel.Option[] array = new NyankoModel.Option[sInstance.m_FreeBox.childCount + sInstance.m_WorkingBox.childCount];
		Character[] componentsInChildren = sInstance.m_FreeBox.GetComponentsInChildren<Character>(true);
		foreach (Character character in componentsInChildren)
		{
			array[character.m_NId] = new NyankoModel.Option(character.GetComponent<CharacterAccessoryManager>().GetWearAccessoryInfoIds());
		}
		Character[] componentsInChildren2 = sInstance.m_WorkingBox.GetComponentsInChildren<Character>(true);
		foreach (Character character2 in componentsInChildren2)
		{
			array[character2.m_NId] = new NyankoModel.Option(character2.GetComponent<CharacterAccessoryManager>().GetWearAccessoryInfoIds());
		}
		return array;
	}

	private static NyankoNameModel _CreateNameList()
	{
		NyankoNameModel nyankoNameModel = new NyankoNameModel();
		nyankoNameModel.names = new string[sInstance.m_FreeBox.childCount + sInstance.m_WorkingBox.childCount];
		Character[] componentsInChildren = sInstance.m_FreeBox.GetComponentsInChildren<Character>(true);
		foreach (Character character in componentsInChildren)
		{
			nyankoNameModel.names[character.m_NId] = character.m_NName;
		}
		Character[] componentsInChildren2 = sInstance.m_WorkingBox.GetComponentsInChildren<Character>(true);
		foreach (Character character2 in componentsInChildren2)
		{
			nyankoNameModel.names[character2.m_NId] = character2.m_NName;
		}
		return nyankoNameModel;
	}

	private string _CreateWorkInfo(CharacterState state, object param)
	{
		string empty = string.Empty;
		switch (state)
		{
		case CharacterState.Build:
		case CharacterState.Facility:
		{
			GameObject gameObject2 = param as GameObject;
			return gameObject2.name;
		}
		case CharacterState.Fishery:
		{
			FisheryBoat.CompleteRouteParam completeRouteParam = (FisheryBoat.CompleteRouteParam)param;
			return "Boat" + completeRouteParam.number;
		}
		case CharacterState.BoatRepair:
			return "BoatR";
		case CharacterState.Explorer:
			return "Explorer";
		case CharacterState.Farming:
		case CharacterState.TreeGrow:
		case CharacterState.FlowerBedGrow:
		{
			ItemList itemList = (ItemList)(int)param;
			return itemList.ToString();
		}
		case CharacterState.CareAnimal:
		{
			GameObject gameObject = param as GameObject;
			DomesticAnimalManager component = gameObject.GetComponent<DomesticAnimalManager>();
			return component.m_AnimalType.ToString() + component.m_DomesticAnimalProperId;
		}
		case CharacterState.RodBox:
		{
			FishingRodBox fishingRodBox = param as FishingRodBox;
			return fishingRodBox.name;
		}
		default:
			return null;
		}
	}

	private void AddToWorkInfo(Character chara, CharacterState state, object param, bool resumed)
	{
		string text = _CreateWorkInfo(state, param);
		if (text != null)
		{
			Debug.Log("@@@@ AddToWorkInfo ContainsKey NID[" + chara.m_NId + "] ItemList[" + text + "]");
			if (!m_WorkInfoTable.ContainsKey(text))
			{
				Debug.Log("@@@@ AddToWorkInfo Add NID[" + chara.m_NId + "] ItemList[" + text + "]");
				m_WorkInfoTable.Add(text, chara.m_NId);
			}
			if (m_CharaToWorkInfo.ContainsKey(chara))
			{
				m_CharaToWorkInfo.Remove(chara);
			}
			m_CharaToWorkInfo.Add(chara, text);
		}
	}

	private void RemoveFromWorkInfo(Character chara)
	{
		if (m_CharaToWorkInfo.ContainsKey(chara))
		{
			string text = m_CharaToWorkInfo[chara];
			Debug.Log("@@@@ Remove from NID[" + chara.m_NId + "] ItemList[" + text + "]");
			m_WorkInfoTable.Remove(text);
			m_CharaToWorkInfo.Remove(chara);
			AutoSave.SaveWhenNextFrame();
		}
	}

	public static void Load(NyankoModel model)
	{
		sInstance.m_WorkInfoTable = new Dictionary<string, int>(model.workInfoTable);
		sInstance.m_Options = model.options;
	}

	private int _GetCharaId(CharacterState state, object param)
	{
		string text = _CreateWorkInfo(state, param);
		if (text == null)
		{
			Debug.LogError("Invalid NyankoModel.WorkInfo.");
			return -1;
		}
		if (m_WorkInfoTable.ContainsKey(text))
		{
			return m_WorkInfoTable[text];
		}
		Debug.LogWarning("Not found info in WorkInfoTable.");
		return -1;
	}

	private void _LoadAccessory(Character chara, CharacterAccessoryManager accessoryManager)
	{
		int nId = chara.m_NId;
		if (nId < 0)
		{
			Debug.LogError("@@@ Invalid nyanko id " + nId);
		}
		if (m_Options == null || m_Options.Length <= nId || m_Options[nId] == null)
		{
			Debug.Log("@@@ No option");
			return;
		}
		if (m_Options[nId].ac == null)
		{
			Debug.LogError("@@@ Invalid save data. Nyanko id is " + nId);
			return;
		}
		for (int i = 0; i < m_Options[nId].ac.Count(); i++)
		{
			ItemList itemList = (ItemList)(m_Options[nId].ac[i] + AccessoryUtil.BEGIN_ITEM_ID);
			accessoryManager.SetWearAccessory(itemList.ToString());
		}
	}
}
