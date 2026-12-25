using System.Collections.Generic;
using UnityEngine;

public class StartCircle : MonoBehaviour
{
	private const float m_WaitTime = 3f;

	public List<GameObject> m_EnterList;

	[SerializeField]
	private Color defaultColor;

	[SerializeField]
	private Color enterColor;

	private FishingCircle2 m_FishingCircle;

	[SerializeField]
	private float m_HitRate;

	[SerializeField]
	private float m_FeintRate;

	private HashSet<Fish> nearFishList = new HashSet<Fish>();

	private void Start()
	{
		m_FishingCircle = base.transform.parent.GetComponent<FishingCircle2>();
	}

	private void OnDisable()
	{
		UnregisterFish();
	}

	public void UnregisterFish()
	{
		foreach (Fish nearFish in nearFishList)
		{
			if (!(nearFish != null))
			{
			}
		}
		nearFishList.Clear();
	}

	private void OnTriggerEnter(Collider hitObj)
	{
		Fish component = hitObj.GetComponent<Fish>();
		if (component != null)
		{
			_EnterFish(component);
		}
	}

	private void _EnterFish(Fish fish)
	{
		if (!(FishingController.m_TargetFish != null))
		{
			nearFishList.Add(fish);
		}
	}

	private void _ExitFish(Fish fish)
	{
		if (nearFishList.Contains(fish))
		{
			nearFishList.Remove(fish);
		}
	}

	private void OnTriggerExit(Collider hitObj)
	{
		Fish component = hitObj.GetComponent<Fish>();
		if (component != null)
		{
			_ExitFish(component);
		}
	}

	public void ResetEnterList()
	{
		m_EnterList.Clear();
		GetComponent<CircleFadeout>().SetScaling(false, 1f);
		GetComponent<exSprite>().color = defaultColor;
	}

	private void RefleshEnterList()
	{
		m_EnterList.RemoveAll((GameObject fish) => fish == null);
	}
}
