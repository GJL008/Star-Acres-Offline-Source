using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandBox : MonoBehaviour
{
	[SerializeField]
	private Vector3[] islandScale;

	[SerializeField]
	private GameObject islandIconPrefab;

	[SerializeField]
	private Transform islandParent;

	private GameObject[] islandArray;

	private IslandGroup[] groups;

	public int PositionIndex;

	private bool processingVisit;

	[SerializeField]
	private float visitZoom = 3f;

	[SerializeField]
	private float visitZoomTime = 1f;

	private Dictionary<int, GameObject> id2island = new Dictionary<int, GameObject>();

	private Stack<GameObject> cacheIslands = new Stack<GameObject>();

	private IslandGroup _GetGroup(int index)
	{
		if (groups == null)
		{
			groups = base.transform.GetComponentsInChildren<IslandGroup>(true);
		}
		return groups[index];
	}

	public void Visit(FriendIslandIcon icon)
	{
		if (!processingVisit)
		{
			processingVisit = true;
			StartCoroutine(_ZoomRoutine(icon));
		}
	}

	private void _ResetPositionAndScale()
	{
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
	}

	private IEnumerator _ZoomRoutine(FriendIslandIcon icon)
	{
		Vector3 offset = (icon.transform.localPosition + new Vector3(0f, -40f, 0f)) * (0f - visitZoom);
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(visitZoomTime);
		DisableFireworkTrail();
		for (float t = 0f; t < visitZoomTime; t += Time.deltaTime)
		{
			float a = t / visitZoomTime;
			base.transform.localPosition = Vector3.Lerp(Vector3.zero, offset, a);
			Vector3 scale = Vector3.one * Mathf.Lerp(1f, visitZoom, a);
			scale.z = 1f;
			base.transform.localScale = scale;
			yield return null;
		}
		FriendIslandController.MoveIsland(icon.userId.ToString(), icon.DetailInfo);
	}

	private IEnumerable<FriendIslandIcon> _GetIslands()
	{
		foreach (Transform island in islandParent)
		{
			FriendIslandIcon icon = island.GetComponent<FriendIslandIcon>();
			if (icon != null)
			{
				yield return icon;
			}
		}
	}

	public void ShowIslandName(bool show)
	{
		foreach (FriendIslandIcon item in _GetIslands())
		{
			item.ShowName(show);
		}
	}

	public void DisableFireworkTrail()
	{
		foreach (FriendIslandIcon item in _GetIslands())
		{
			item.DisableFireworksTrail();
		}
	}

	public GameObject GetGameObjectFromUserId(int userId)
	{
		for (int i = 0; i < islandArray.Length; i++)
		{
			if (!(islandArray[i] == null))
			{
				FriendIslandIcon component = islandArray[i].GetComponent<FriendIslandIcon>();
				if (component.userId == userId)
				{
					return component.gameObject;
				}
			}
		}
		return null;
	}

	public int SetNewFriendIsland(FriendListInfoModel info, bool delay)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < islandArray.Length; i++)
		{
			if (islandArray[i] == null)
			{
				list.Add(i);
			}
		}
		int num = list[Random.Range(0, list.Count)];
		_SetIsland(info, num, false, delay);
		return num;
	}

	private void _SetIsland(FriendListInfoModel info, int index, bool my, bool openAnimeDelay)
	{
		if (info == null || info.friendDetail == null)
		{
			return;
		}
		int userId = info.friendDetail.userId;
		if (!(islandArray[index] != null))
		{
			GameObject gameObject = _GetIsland();
			FriendIslandIcon component = gameObject.GetComponent<FriendIslandIcon>();
			int shopLv = info.friendDetail.shopLv;
			int extendFieldLv = info.friendDetail.extendFieldLv;
			component.Setup(this, info, my, islandScale[Mathf.Clamp(extendFieldLv, 0, islandScale.Length)]);
			Transform transform = gameObject.transform;
			transform.parent = islandParent;
			transform.localPosition = _GetGroup(PositionIndex).GetPosition(index);
			transform.localScale = Vector3.one;
			component.ShowName(true);
			islandArray[index] = component.gameObject;
			if (my)
			{
				component.ResetOpenAnimation();
			}
			else
			{
				component.PlayOpenAnimation(openAnimeDelay);
			}
		}
	}

	private void _ClearIslands()
	{
		if (islandArray != null)
		{
			for (int i = 0; i < islandArray.Length; i++)
			{
				islandArray[i] = null;
			}
		}
		foreach (Transform item in islandParent)
		{
			if (item.gameObject.activeSelf)
			{
				_ReleaseIsland(item.gameObject);
			}
		}
	}

	private void _ReleaseIsland(GameObject island)
	{
		island.SetActive(false);
		cacheIslands.Push(island);
	}

	private GameObject _GetIsland()
	{
		if (cacheIslands.Count > 0)
		{
			GameObject gameObject = cacheIslands.Pop();
			gameObject.SetActive(true);
			return gameObject;
		}
		return Object.Instantiate(islandIconPrefab);
	}

	public void ClearIslands()
	{
		_ResetPositionAndScale();
		_ClearIslands();
	}

	public void SetIslands(FriendListInfoModel[] islands, int myIslandIndex = -1)
	{
		if (islands == null)
		{
			return;
		}
		if (islandArray != null)
		{
			_ClearIslands();
		}
		islandArray = new GameObject[islands.Length];
		for (int i = 0; i < islands.Length; i++)
		{
			if (islands[i] != null)
			{
				bool flag = myIslandIndex == i;
				_SetIsland(islands[i], i, flag, !flag);
			}
		}
	}

	public FriendIslandIcon GetMyIsland()
	{
		foreach (FriendIslandIcon item in _GetIslands())
		{
			if (item.gameObject.activeSelf && item.MyIsland)
			{
				return item;
			}
		}
		return null;
	}
}
