using System.Collections;
using System.Linq;
using UnityEngine;

public class FishManager : MonoBehaviour
{
	[SerializeField]
	private FishingPoint point;

	[SerializeField]
	private GameObject fishPrefab;

	[SerializeField]
	private float minCreateFishInterval = 0.5f;

	[SerializeField]
	private float maxCreateFishInterval = 1.5f;

	[SerializeField]
	private float SUPER_RARE_FISH_RATE = 0.1f;

	private bool escaping;

	public void Summon(string baitName)
	{
		FishingBaitParam.Param baitParam = FishingController.GetBaitParam(baitName);
		StartCoroutine(_SummonRoutine(baitParam));
	}

	private FishListParam.InnerClass _GetRandomFishInfo(FishingBaitParam.Param param)
	{
		for (int i = 0; i < 5; i++)
		{
			int num = Random.Range(0, param.SumRatio);
			int[] ratio = param.Ratio;
			int num2 = 0;
			while (ratio[num2] <= num)
			{
				num -= ratio[num2++];
			}
			FishRare rare = (FishRare)num2;
			FishListParam.InnerClass[] array = FishingController.GetFishParam(rare, param.Name);
			if (array != null && (!FishingController.sInstance.IsSpawnRareFish() || Random.value > SUPER_RARE_FISH_RATE))
			{
				array = array.Where((FishListParam.InnerClass fish) => !FishListParam.IsSuperRare(fish.Name)).ToArray();
			}
			if (array != null && array.Length != 0)
			{
				return array[Random.Range(0, array.Length)];
			}
		}
		return null;
	}

	private IEnumerator _SummonRoutine(FishingBaitParam.Param param)
	{
		if (!TutorialController.IsTutorialEnd("FishingGoldenFish") && Tutorial_FishingGoldenFish.IsGoldFishMode())
		{
			for (int i = 0; i < param.Summon; i++)
			{
				_CreateFish(FishingController.GetFishParam(ItemList.FISHFISHGOLD1));
				yield return new WaitForSeconds(Random.Range(minCreateFishInterval, maxCreateFishInterval));
			}
		}
		else
		{
			for (int j = 0; j < param.Summon; j++)
			{
				_CreateFish(_GetRandomFishInfo(param));
				yield return new WaitForSeconds(Random.Range(minCreateFishInterval, maxCreateFishInterval));
			}
		}
	}

	private void _CreateFish(FishListParam.InnerClass info)
	{
		if (info != null)
		{
			GameObject gameObject = Object.Instantiate(fishPrefab);
			Fish component = gameObject.GetComponent<Fish>();
			FishPath component2 = GetComponent<FishPath>();
			component.Setup(point, info, base.transform, component2);
		}
	}

	public void AllFishEscape()
	{
		Vector3 position = base.transform.position;
		foreach (Transform item in base.transform)
		{
			item.GetComponent<Fish>().Escape(position, true);
		}
	}

	public void OtherFishEscape(Fish targetFish, bool destroy)
	{
		GameObject gameObject = targetFish.gameObject;
		Vector3 position = targetFish.transform.position;
		foreach (Transform item in base.transform)
		{
			if (item.gameObject != gameObject)
			{
				item.GetComponent<Fish>().Escape(position, destroy);
			}
		}
		escaping = true;
	}

	public void OtherFishResume()
	{
		if (!escaping)
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			item.GetComponent<Fish>().ResumeEscape();
		}
		escaping = false;
	}
}
