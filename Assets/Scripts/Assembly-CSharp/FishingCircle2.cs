using System;
using System.Collections;
using UnityEngine;

public class FishingCircle2 : MonoBehaviour
{
	[Serializable]
	private class FishDifficult
	{
		public float[] Radius = new float[3] { 0.6f, 1.1f, 1.6f };
	}

	private const int MAX_MISS_COUNT = 3;

	[SerializeField]
	private float radiusAspect = 2f;

	private float[] radius = new float[3] { 0.6f, 1.1f, 1.6f };

	[SerializeField]
	private GameObject circleImageBase;

	[SerializeField]
	private Transform circleBox;

	[SerializeField]
	private Transform fishBox;

	[SerializeField]
	private GameObject startCircle;

	private float startCircleRadius = 1f;

	[SerializeField]
	private GameObject resultText;

	public Pier pier;

	private GameObject[] circles;

	[SerializeField]
	private FishDifficult[] difficults;

	private int m_MissCounter;

	public GameObject hitPointer;

	public GameObject fishingCollider;

	public GameObject Ripple;

	public GameObject LittleRipple;

	private Character charater;

	private bool fightWin;

	public Vector3 m_EndPos = new Vector3(0f, 0f, 0f);

	public void SetStartCircle(Character character)
	{
		StopAllCoroutines();
		charater = character;
		startCircle.SetActive(true);
		startCircle.transform.Find("uki").gameObject.SetActive(true);
		startCircle.GetComponent<StartCircle>().ResetEnterList();
		if (circles != null)
		{
			GameObject[] array = circles;
			foreach (GameObject obj in array)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
	}

	public Fish Setup()
	{
		Fish fish = _GetNearestFish();
		if (fish == null)
		{
			return null;
		}
		fish.GetComponent<FishMover2>().enabled = false;
		startCircle.SetActive(false);
		fightWin = false;
		StartCoroutine(FishingLoseTimer(fish));
		return fish;
	}

	private IEnumerator FishingLoseTimer(Fish fish)
	{
		yield return new WaitForSeconds(5f);
		if (!fightWin && FishingController.m_TargetFish != null && FishingController.m_TargetFish == fish)
		{
			FishingController.m_TargetFish.GetComponent<FishFightMover>().FishingLose();
			EndFishing();
		}
	}

	public void StartBlinking(float turnTime)
	{
		CircleFadeout[] componentsInChildren = circleBox.GetComponentsInChildren<CircleFadeout>();
		foreach (CircleFadeout circleFadeout in componentsInChildren)
		{
			circleFadeout.SetBlinking(true, turnTime);
		}
	}

	public void StopBlinking()
	{
		CircleFadeout[] componentsInChildren = circleBox.GetComponentsInChildren<CircleFadeout>();
		foreach (CircleFadeout circleFadeout in componentsInChildren)
		{
			circleFadeout.SetBlinking(false);
		}
	}

	public bool Hit()
	{
		for (int num = circles.Length - 1; num >= 0; num--)
		{
			GameObject gameObject = circles[num];
			if (gameObject.activeSelf)
			{
				CircleFadeout component = gameObject.GetComponent<CircleFadeout>();
				if ((bool)component)
				{
					component.Fadeout();
				}
				return num == 0;
			}
		}
		return true;
	}

	public bool ResumeCircle()
	{
		for (int i = 0; i < circles.Length; i++)
		{
			GameObject gameObject = circles[i];
			if (!gameObject.activeSelf)
			{
				CircleFadeout component = gameObject.GetComponent<CircleFadeout>();
				if ((bool)component)
				{
					component.Fadein();
				}
				return true;
			}
		}
		return false;
	}

	public int InFish(Vector3 fishPosition)
	{
		float num = _GetSqrDistanceToFish(fishPosition);
		if (startCircle.activeSelf)
		{
			if (startCircleRadius * startCircleRadius >= num)
			{
				return 1;
			}
			return 0;
		}
		if (circles == null || circles.Length <= 0)
		{
			return 0;
		}
		for (int i = 0; i < circles.Length; i++)
		{
			if (!(circles[i] == null) && circles[i].activeSelf && radius[i] * radius[i] >= num)
			{
				return circles.Length - i;
			}
		}
		return 0;
	}

	private void _SetFishDifficult(int difficult)
	{
		FishDifficult fishDifficult = difficults[difficult];
		radius = fishDifficult.Radius;
	}

	private Fish _GetNearestFish()
	{
		Fish fish = null;
		float num = 10000f;
		foreach (Transform item in fishBox)
		{
			if (InFish(item.position) == 1 && (fish == null || num > GetDistanceToFish(item.position)))
			{
				fish = item.GetComponent<Fish>();
			}
		}
		return fish;
	}

	public float GetDistanceToFish(Vector3 fishPosition)
	{
		return Mathf.Sqrt(_GetSqrDistanceToFish(fishPosition));
	}

	private float _GetSqrDistanceToFish(Vector3 fishPosition)
	{
		Vector2 vector = fishPosition - base.transform.position;
		vector.y *= radiusAspect;
		return vector.sqrMagnitude;
	}

	public void HitStart(Fish fish)
	{
		if (fish != null)
		{
			FishingController.m_TargetFish = fish;
			pier.SetTargetFish(FishingController.m_TargetFish.gameObject);
			m_MissCounter = 0;
			fightWin = false;
			base.transform.Find("StartCircle/uki").gameObject.SetActive(false);
			GameObject gameObject = UnityEngine.Object.Instantiate(LittleRipple);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
		}
	}

	public void HitFeint()
	{
		base.transform.Find("StartCircle/uki").gameObject.SetActive(true);
		base.transform.Find("StartCircle/uki").GetComponent<Animation>().Play("UkiFeintAnimation");
		GameObject gameObject = UnityEngine.Object.Instantiate(LittleRipple);
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
	}

	private void TapCircle()
	{
		if (FishingController.m_TargetFish != null)
		{
			FightAction();
			return;
		}
		charater.GetStateClass<CharacterState_Fishing>().EscapeFish();
		EndFishing();
	}

	private void FightAction()
	{
		if (!fightWin)
		{
			Fish targetFish = FishingController.m_TargetFish;
			if (!(targetFish == null))
			{
				fightWin = true;
				HitAnimation();
				EndFishing();
			}
		}
	}

	private void HitAnimation()
	{
		float num = 1f;
		FishingController.m_TargetFish.GetComponent<FishMover>().Stop();
		iTween.ShakeRotation(FishingController.m_TargetFish.gameObject, iTween.Hash("x", 0f, "y", 0f, "z", 90f, "time", num));
		pier.HitTargetFish(FishingController.m_TargetFish.gameObject);
		StartCoroutine(_FishingWin());
		FishingController.m_TargetFish.GetComponent<FishFightMover>().NotifyCatchFish();
	}

	private IEnumerator _FishingWin()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log(FishingController.m_TargetFish);
		FishingController.m_TargetFish.GetComponent<FishFightMover>().FishingWin();
	}

	private void EndFishing()
	{
		fishingCollider.SetActive(false);
		startCircle.SetActive(false);
	}

	public void SetFishingPosition(Vector3 firstPos)
	{
		base.transform.position = firstPos;
		m_EndPos = base.transform.parent.position + new Vector3(6f, 0f, 0f);
		StartCoroutine(MoveCircle(firstPos));
	}

	private IEnumerator MoveCircle(Vector3 firstPos)
	{
		yield return new WaitForSeconds(2f);
		float timer = 0f;
		while (Vector3.Distance(base.transform.position, m_EndPos) > 0.1f && FishingController.m_TargetFish == null)
		{
			timer += 0.01f;
			base.transform.position = Vector3.Lerp(firstPos, m_EndPos, timer);
			yield return new WaitForSeconds(1f * UnityEngine.Random.value);
		}
	}
}
