using System.Collections.Generic;
using UnityEngine;

public class ShutterSpecialManager : MonoBehaviour
{
	public static ShutterSpecialManager sInstance;

	public GameObject m_ShutterBoxPrefab;

	public exClipping m_Clip;

	public Transform m_ItemListObject;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetInnerShutter(List<ItemList> Items)
	{
		foreach (Transform item in m_ItemListObject)
		{
			Object.Destroy(item.gameObject);
		}
		for (int i = 0; i < Items.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(m_ShutterBoxPrefab);
			gameObject.GetComponent<ShutterBoxManager>().SetShutterBoxParam(Items[i], PlayerController.GetItemCount(Items[i]));
			gameObject.transform.parent = m_ItemListObject;
			gameObject.transform.localPosition = new Vector3(0f, -180f * (float)i, 0f);
		}
		m_ItemListObject.localPosition = Vector3.zero;
		ShutterParentManager.sInstance.SetLimit(200f * (float)(Items.Count - 4));
		Clipping(m_Clip.transform);
	}

	public void SetShutterItemCount()
	{
		foreach (Transform item in m_ItemListObject)
		{
			ShutterBoxManager component = item.GetComponent<ShutterBoxManager>();
			if (component != null)
			{
				component.SetShutterBoxParam(PlayerController.GetItemCount(component.m_ItemName));
			}
		}
	}

	public void Clipping(Transform clipping)
	{
		foreach (Transform item in clipping)
		{
			exPlane component = item.GetComponent<exPlane>();
			if (component != null && item.tag != "UIObject")
			{
				m_Clip.AddPlane(component);
			}
			Clipping(item);
		}
	}
}
