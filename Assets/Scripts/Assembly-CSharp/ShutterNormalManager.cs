using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ShutterNormalManager : MonoBehaviour
{
	private class BoxesCompare : Comparer<ShutterNormalBoxManager>
	{
		public override int Compare(ShutterNormalBoxManager x, ShutterNormalBoxManager y)
		{
			if (x.m_Count != y.m_Count)
			{
				return y.m_Count - x.m_Count;
			}
			return x.m_ItemName - y.m_ItemName;
		}
	}

	public static ShutterNormalManager sInstance;

	public GameObject m_ShutterBoxPrefab;

	public Transform m_ItemListObject;

	public Transform m_ShutterTanaBg;

	public GameObject m_ShutterTanaHeader;

	private List<ShutterNormalBoxManager> m_Boxes = new List<ShutterNormalBoxManager>();

	[SerializeField]
	private GameObject m_itemBaseObj;

	[SerializeField]
	private Transform m_itemListRoot;

	private bool m_isStepSort;

	private Dictionary<ItemList, int> m_firstSortItems;

	private Dictionary<ItemList, int> m_secondSortItems;

	private int offsetNumber;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024mapB1;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
		CreateShutterItem(1);
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		string text = iButton.name;
		if (text != null)
		{
			if (_003C_003Ef__switch_0024mapB1 == null)
			{
				_003C_003Ef__switch_0024mapB1 = new Dictionary<string, int>(0);
			}
			int value;
			if (!_003C_003Ef__switch_0024mapB1.TryGetValue(text, out value))
			{
			}
		}
	}

	private void CreateShutterItem(int count)
	{
		if (GameController.sInstance.m_ItemList.Param.Length <= offsetNumber)
		{
			return;
		}
		bool flag = false;
		GameObject itemBaseObj = m_itemBaseObj;
		ShutterNormalBoxManager[] componentsInChildren = m_ItemListObject.GetComponentsInChildren<ShutterNormalBoxManager>(true);
		Transform itemListRoot = m_itemListRoot;
		ShutterNormalBoxManager shutterNormalBoxManager = null;
		for (int i = 0; i < count; i++)
		{
			if (GameController.sInstance.m_ItemList.Param.Length <= offsetNumber)
			{
				break;
			}
			ItemListParam.InnerClass item = GameController.sInstance.m_ItemList.Param[offsetNumber];
			offsetNumber++;
			if ((item.IsBarnItem || item.IsSiloItem) && !componentsInChildren.Any((ShutterNormalBoxManager c) => c.m_ItemName == item.ObjectName))
			{
				GameObject gameObject = Object.Instantiate(itemBaseObj);
				gameObject.transform.parent = itemListRoot;
				shutterNormalBoxManager = gameObject.GetComponent<ShutterNormalBoxManager>();
				shutterNormalBoxManager.m_Count = 0;
				shutterNormalBoxManager.m_ItemName = item.ObjectName;
				gameObject.name = item.ObjectName.ToString();
				gameObject.gameObject.SetActive(false);
				flag = true;
			}
		}
		if (flag)
		{
			SetInnerShutter();
		}
	}

	public void SetStepSort(bool isEnable, Dictionary<ItemList, int> SortItems = null, Dictionary<ItemList, int> SecondSortItems = null)
	{
		m_isStepSort = isEnable;
		m_firstSortItems = SortItems;
		m_secondSortItems = SecondSortItems;
	}

	public void SetInnerShutter(Dictionary<ItemList, int> SortItems = null, Dictionary<ItemList, int> SecondSortItems = null)
	{
		if (m_isStepSort)
		{
			SortItems = m_firstSortItems;
			SecondSortItems = m_secondSortItems;
		}
		m_Boxes.Clear();
		foreach (Transform item in m_ItemListObject)
		{
			ShutterNormalBoxManager component = item.GetComponent<ShutterNormalBoxManager>();
			if (component != null)
			{
				component.SetSpriteScale();
				component.SetSpriteOffset();
				component.SetShutterBoxParam(SortItems, SecondSortItems);
				m_Boxes.Add(component);
			}
		}
		SortBoxes(SortItems, SecondSortItems);
	}

	private void SortBoxes(Dictionary<ItemList, int> SortItems, Dictionary<ItemList, int> SecondSortItems)
	{
		if (SortItems != null)
		{
			List<ShutterNormalBoxManager> list = new List<ShutterNormalBoxManager>();
			List<ShutterNormalBoxManager> list2 = new List<ShutterNormalBoxManager>();
			foreach (ShutterNormalBoxManager box in m_Boxes)
			{
				if (SortItems.ContainsKey(box.m_ItemName))
				{
					list.Add(box);
				}
				if (SecondSortItems.ContainsKey(box.m_ItemName))
				{
					list2.Add(box);
				}
			}
			m_Boxes.Sort(new BoxesCompare());
			List<ShutterNormalBoxManager> list3 = new List<ShutterNormalBoxManager>();
			foreach (ShutterNormalBoxManager box2 in m_Boxes)
			{
				if (!list2.Contains(box2))
				{
					list3.Add(box2);
				}
			}
			m_Boxes = list3;
			m_Boxes.InsertRange(0, list2);
			List<ShutterNormalBoxManager> list4 = new List<ShutterNormalBoxManager>();
			foreach (ShutterNormalBoxManager box3 in m_Boxes)
			{
				if (!list.Contains(box3))
				{
					list4.Add(box3);
				}
			}
			m_Boxes = list4;
			m_Boxes.InsertRange(0, list);
			for (int i = 0; i < ShutterParentManager.sInstance.m_SortFrames.Length; i++)
			{
				ShutterParentManager.sInstance.m_SortFrames[i].gameObject.SetActive(list.Count > i);
			}
		}
		else
		{
			m_Boxes.Sort(new BoxesCompare());
			Transform[] sortFrames = ShutterParentManager.sInstance.m_SortFrames;
			foreach (Transform transform in sortFrames)
			{
				transform.gameObject.SetActive(false);
			}
		}
		if (ShutterParentManager.sInstance != null)
		{
			int num = ((SortItems == null) ? m_Boxes.Count((ShutterNormalBoxManager c) => c.m_Count > 0) : m_Boxes.Count((ShutterNormalBoxManager c) => c.m_Count > 0 || SortItems.ContainsKey(c.m_ItemName) || SecondSortItems.ContainsKey(c.m_ItemName)));
			if (num > 0)
			{
				m_ShutterTanaHeader.SetActive(true);
				m_ShutterTanaBg.gameObject.SetActive(true);
				int num2 = num / 3;
				if (num % 3 == 0)
				{
					ShutterParentManager.sInstance.SetLimit(146f * (float)((num2 > 3) ? (num2 - 4) : 0) + 40f);
					m_ShutterTanaBg.localPosition = new Vector3(185f, (float)(num2 - 1) * -145f, 6.9f);
				}
				else
				{
					ShutterParentManager.sInstance.SetLimit(146f * (float)((num2 <= 3) ? 1 : (num2 - 3)) + 40f);
					m_ShutterTanaBg.localPosition = new Vector3(185f, (float)num2 * -145f, 6.9f);
				}
				if (num <= 9)
				{
					ShutterParentManager.sInstance.SetLimit(0f);
				}
				else if (num <= 12)
				{
					ShutterParentManager.sInstance.SetLimit(60f);
				}
			}
			else
			{
				m_ShutterTanaHeader.SetActive(false);
				m_ShutterTanaBg.gameObject.SetActive(false);
			}
		}
		int num3 = 0;
		for (int num4 = 0; num4 < m_Boxes.Count; num4++)
		{
			int num5 = num4 % 3;
			m_Boxes[num4].transform.localPosition = new Vector3((float)num5 * 185f, (float)num3 * -145f, 6f);
			if (num5 == 2)
			{
				num3++;
			}
		}
	}
}
