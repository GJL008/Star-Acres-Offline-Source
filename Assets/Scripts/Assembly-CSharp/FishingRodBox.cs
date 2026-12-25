using System;
using UnityEngine;

public class FishingRodBox : MonoBehaviour
{
	[SerializeField]
	private FishingPoint FishingPoint;

	[SerializeField]
	public Vector3[] ExtendGoPath;

	[SerializeField]
	private Character workingCat;

	private static FishingRodBox sIntance;

	private static FishingRodBox GetIntance()
	{
		if (sIntance != null)
		{
			return sIntance;
		}
		return sIntance = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/RodBox").GetComponent<FishingRodBox>();
	}

	public static bool SummonCat(bool resume = false)
	{
		return GetIntance()._SummonCat(resume);
	}

	private void PushRodBox()
	{
		if (!FishingController.IsModeFishing())
		{
			FishingPoint._TapRodBox();
		}
	}

	public Vector3[] GetPath()
	{
		Vector3 basePosition = base.transform.position;
		return Array.ConvertAll(ExtendGoPath, (Vector3 p) => p + basePosition);
	}

	private bool _SummonCat(bool isResumed)
	{
		if (isResumed)
		{
			workingCat = CatController.ResumeRodBox(this);
			return true;
		}
		if (PlayerController.GetFreeCatCount() > 0)
		{
			workingCat = CatController.RodBox(this);
			return true;
		}
		UIController.OpenCatEmptyDialog();
		return false;
	}

	public void QuitRepair()
	{
		workingCat = null;
	}
}
