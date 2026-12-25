using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightController : MonoBehaviour
{
	private const float WIN_RATE = 0.95f;

	private const float LOSE_RATE = 0.05f;

	private const float addCountTimer = 0.166667f;

	private Fish targetFish;

	private Character cat;

	private CharacterState_Fishing2 fishingCat;

	private FishingRod fishingRod;

	private ButtonManager fishingCollider;

	private FishingCircleController fishingCircle;

	private FishingRodParam.Param rodParam;

	private FishPath[] fishPaths;

	private Transform CircleBox;

	private Vector3[] selectPaths;

	private GameObject hitPointer;

	[SerializeField]
	private Color hitPointerColor;

	[SerializeField]
	private float maxCameraSpeed = 1f;

	[SerializeField]
	private float cameraSizeParam = 0.2f;

	private Transform cameraSuport;

	[SerializeField]
	private Vector3[] circleEffectScales;

	public bool fighting;

	private bool win;

	private bool touchWaitFlag;

	private exSpriteBorder fishingMeter;

	private Transform fishingIcon;

	private float totalRate = 0.5f;

	private float fishRate = -0.001f;

	private float playerRate;

	private float addCounter;

	private int lastParam = 1;

	private void Start()
	{
		fishPaths = GetComponentsInChildren<FishPath>(false);
		CircleBox = base.transform.Find("CircleBox");
		fishingMeter = GameObject.Find("UI").transform.Find("UIFishingFight/FishGauge/MeterInner").GetComponent<exSpriteBorder>();
		fishingIcon = fishingMeter.transform.Find("FishIcon");
		cameraSuport = base.transform.Find("CameraSuport");
	}

	public void Setup(Fish fish_, Character cat_, CharacterState_Fishing2 fishingCat_, ButtonManager fishingCollider_, FishingCircleController fishingCircle_, FishingRod fishingRod_)
	{
		fighting = true;
		cat = cat_;
		targetFish = fish_;
		fishingCat = fishingCat_;
		fishingCollider = fishingCollider_;
		fishingCircle = fishingCircle_;
		hitPointer = base.transform.Find("Point").gameObject;
		fishingRod = fishingRod_;
		rodParam = fishingRod.param;
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(0.1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(0.1f, BGMClips.BGM_FishFight_DL);
		});
		fishingCircle.ResetCircleParam();
		_SetCollider();
		StopAllCoroutines();
		StartCoroutine(_Routine());
	}

	private void _StartFishBehave()
	{
		targetFish.Cat = cat;
		targetFish.Behave(fishingCircle, fishingRod);
	}

	private void _SetPath()
	{
		FishPath fishPath = fishPaths[Random.Range(0, fishPaths.Length)];
		Vector3[] path = fishPath.GetPath();
		selectPaths = path;
		UIController.OpenFishingFightGauge();
		base.transform.Find("FishingCircle").gameObject.SetActive(true);
		fishingMeter.scale = new Vector2(0.5f, 1f);
		fishingIcon.localPosition = new Vector3(500f, -3f, -3f);
		totalRate = 0.5f;
		playerRate = 0f;
		addCounter = 0f;
		fishRate = Mathf.Min(targetFish.m_FishInfo.GaugeDec + rodParam.GaugeDec, FishingController.sInstance.LimitGaugeDec);
	}

	private void _UpdateCameraPosition()
	{
		Camera camera = GameCamera.Get();
		Vector3 center = cat.transform.position + Vector3.up;
		Bounds bounds = new Bounds(center, Vector3.one);
		bounds.Encapsulate(cameraSuport.transform.position);
		Vector3 size = bounds.size;
		float num = Mathf.Max(size.y, size.x * (float)camera.pixelHeight / (float)camera.pixelWidth);
		GameCamera.Move(bounds.center);
	}

	private IEnumerator _Routine()
	{
		float a = 1f;
		fishingCat.StartFight();
		_SetPath();
		_SetCamera();
		_StartFishBehave();
		_SetCircleTransparent(base.transform.Find("FishingCircle"), a);
		_SetCircleEffect(true);
		foreach (Transform child in base.transform.Find("HitEffectBox"))
		{
			Object.Destroy(child.gameObject);
		}
		while (fighting)
		{
			_UpdateCameraPosition();
			_UpdateMeter();
			fishingCircle.PlayDefaultAnimation();
			yield return null;
		}
		foreach (Transform child2 in base.transform.Find("HitEffectBox"))
		{
			Object.Destroy(child2.gameObject);
		}
		UIController.CloseFishingFightGauge();
		_ResetCollider();
		_ResetCircleBox();
		yield return new WaitForSeconds(1f);
		_SetCircleEffect(false);
		while (a > 0f)
		{
			_SetCircleTransparent(base.transform.Find("FishingCircle"), a);
			a -= 0.05f;
			yield return null;
		}
		base.transform.Find("FishingCircle").gameObject.SetActive(false);
	}

	private void _SetCircleTransparent(Transform parent, float a)
	{
		foreach (Transform item in parent)
		{
			exSprite component = item.GetComponent<exSprite>();
			if (component != null)
			{
				component.color = new Color(component.color.r, component.color.g, component.color.b, a);
			}
			_SetCircleTransparent(item, a);
		}
	}

	private void _SetCircleEffect(bool isStart)
	{
		Transform transform = base.transform.Find("FishingCircle/CircleList/Circle_0");
		foreach (Transform item in transform)
		{
			int num = int.Parse(item.name.Replace("effect_", string.Empty));
			item.transform.localScale = ((!isStart) ? circleEffectScales[num] : Vector3.zero);
			iTween.ScaleTo(item.gameObject, iTween.Hash("scale", (!isStart) ? Vector3.zero : circleEffectScales[num], "time", 0.5f, "easetype", "easeOutBack"));
		}
	}

	public bool IsFighting()
	{
		return fighting;
	}

	public bool IsWin()
	{
		return win;
	}

	public void SetWin()
	{
		win = true;
		fighting = false;
	}

	public void SetLose()
	{
		win = false;
		fighting = false;
	}

	private void _Tap()
	{
		if (touchWaitFlag)
		{
			return;
		}
		touchWaitFlag = true;
		StartCoroutine(TouchWaiter());
		bool isHitCircle = false;
		Color hitColor = hitPointerColor;
		FishingCircleController component = base.transform.Find("FishingCircle").GetComponent<FishingCircleController>();
		if (component != null)
		{
			int starCount = component.GetStarCount(targetFish.transform);
			isHitCircle = true;
			_SetHitSound(starCount);
			fishingCircle.HitAnimation(starCount);
			addCounter = 0.166667f;
			switch (starCount)
			{
			case 0:
				playerRate = targetFish.m_FishInfo.TapBad + rodParam.TapBad;
				targetFish.m_MissCount++;
				break;
			case 1:
				playerRate = targetFish.m_FishInfo.TapC + rodParam.TapC;
				break;
			case 2:
				playerRate = targetFish.m_FishInfo.TapB + rodParam.TapB;
				break;
			default:
				playerRate = targetFish.m_FishInfo.TapA + rodParam.TapA;
				break;
			}
			if (totalRate + playerRate + fishRate * 0.166667f < 0.95f)
			{
				_CreateHitEffect(starCount);
			}
			if (starCount > 0)
			{
				fishingCat.PullFishingRod();
			}
		}
		_SetHitPointer(isHitCircle, hitColor);
	}

	private IEnumerator TouchWaiter()
	{
		yield return new WaitForSeconds(0.5f);
		touchWaitFlag = false;
	}

	private void _UpdateMeter()
	{
		float deltaTime = Time.deltaTime;
		float num = 0f;
		if (addCounter <= 0f)
		{
			playerRate = 0f;
		}
		else
		{
			float num2 = Mathf.Max(0f, addCounter - deltaTime);
			num = (addCounter - num2) / 0.166667f;
			addCounter = num2;
		}
		if (totalRate > 0f)
		{
			totalRate = totalRate + fishRate * deltaTime + playerRate * num;
		}
		else
		{
			totalRate = 0f;
		}
		fishingMeter.GetComponent<exSpriteBorder>().scale = new Vector2(totalRate, 1f);
		fishingIcon.localPosition = new Vector3(500f * totalRate, -3f, -3f);
		SetGaugeColor(totalRate);
		if (totalRate > 0.95f)
		{
			SetWin();
			EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
			{
				EL_Singleton<SoundManager>.GetInstance().FadeinBGM(3f, BGMClips.BGM_Fishing_DL);
			});
		}
		else if (totalRate < 0.05f)
		{
			SetLose();
			EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
			{
				EL_Singleton<SoundManager>.GetInstance().FadeinBGM(0.1f, BGMClips.BGM_Fishing_DL);
			});
		}
	}

	private void SetGaugeColor(float rate)
	{
		int num = (int)(rate / 0.3f);
		if (lastParam != num)
		{
			Color color = ((lastParam < 1) ? Color.red : ((lastParam >= 2) ? Color.green : Color.yellow));
			Color color2 = ((num < 1) ? Color.red : ((num >= 2) ? Color.green : Color.yellow));
			iTween.ValueTo(fishingMeter.gameObject, iTween.Hash("from", color, "to", color2, "onupdatetarget", base.gameObject, "onupdate", "_ChangeColor", "time", 0.5f));
			lastParam = num;
		}
	}

	private void _ChangeColor(Color color)
	{
		fishingMeter.GetComponent<exSpriteBorder>().color = color;
	}

	public void _CreateCircle(int count = 1)
	{
	}

	private void _SetCollider()
	{
		fishingCollider.gameObject.SetActive(true);
		fishingCollider.CallBackClass = base.gameObject;
		fishingCollider.MethodToInvoke = "_Tap";
	}

	private void _ResetCollider()
	{
		fishingCollider.CallBackClass = null;
		fishingCollider.MethodToInvoke = null;
		fishingCollider.gameObject.SetActive(false);
	}

	private void _ResetCircleBox()
	{
		foreach (Transform item in CircleBox)
		{
			Object.Destroy(item.gameObject);
		}
	}

	private void _SetCamera()
	{
		Bounds bounds = new Bounds(cat.transform.position + Vector3.one * 2f, Vector3.one);
		Vector3[] array = selectPaths;
		foreach (Vector3 point in array)
		{
			bounds.Encapsulate(point);
		}
		Camera camera = GameCamera.Get();
		Vector3 size = bounds.size;
		float num = Mathf.Max(size.y, size.x * (float)camera.pixelHeight / (float)camera.pixelWidth);
		GameCamera.Move(bounds.center, num * cameraSizeParam);
	}

	private void _SetHitPointer(bool isHitCircle, Color hitColor)
	{
		if (hitPointer != null)
		{
			hitPointer.GetComponent<exSprite>().color = hitColor;
			hitPointer.transform.position = targetFish.GetHeadTransform().position + new Vector3(0f, 0f, -1f);
			hitPointer.transform.GetComponent<Animation>()["PointerAnimation"].time = 0f;
			hitPointer.SetActive(true);
		}
	}

	private void _CreateHitEffect(int hitCount)
	{
		GameObject gameObject = null;
		List<GameObject> list = new List<GameObject>();
		List<Vector3> list2 = new List<Vector3>();
		Vector3 vector = targetFish.GetHeadTransform().position + new Vector3(0f, 0f, -1f);
		Transform transform = base.transform.Find("HitEffectBox");
		Vector3[] array = null;
		float deg = 361f;
		switch (hitCount)
		{
		case 4:
		{
			ParticleSystem component = base.transform.Find("FishingCircle/Particle").GetComponent<ParticleSystem>();
			component.Play();
			gameObject = base.transform.Find("HitEffectObjects/StarBig").gameObject;
			list.Add(Object.Instantiate(gameObject));
			list2.Add(vector + new Vector3(0f, 3f, 0f));
			break;
		}
		case 3:
		{
			vector += new Vector3(0f, 1f, 0f);
			gameObject = base.transform.Find("HitEffectObjects/StarSmall").gameObject;
			array = new Vector3[3]
			{
				new Vector3(-1f, 1f, 0f),
				new Vector3(0f, 1.2f, 0f),
				new Vector3(1f, 1f, 0f)
			};
			for (int j = 0; j < array.Length; j++)
			{
				list.Add(Object.Instantiate(gameObject));
				list2.Add(vector + array[j]);
			}
			break;
		}
		case 2:
		{
			vector += new Vector3(0f, 1f, 0f);
			gameObject = base.transform.Find("HitEffectObjects/StarSmall").gameObject;
			array = new Vector3[2]
			{
				new Vector3(-0.7f, 1f, 0f),
				new Vector3(0.7f, 1f, 0f)
			};
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(Object.Instantiate(gameObject));
				list2.Add(vector + array[i]);
			}
			break;
		}
		case 1:
			vector += new Vector3(0f, 1f, 0f);
			gameObject = base.transform.Find("HitEffectObjects/StarSmall").gameObject;
			list.Add(Object.Instantiate(gameObject));
			list2.Add(vector + new Vector3(0f, 1f, 0f));
			break;
		default:
			deg = 360f;
			vector += new Vector3(0f, 1f, 0f);
			gameObject = base.transform.Find("HitEffectObjects/Batsu").gameObject;
			list.Add(Object.Instantiate(gameObject));
			list2.Add(vector + new Vector3(0f, 1f, 0f));
			break;
		}
		for (int k = 0; k < list.Count; k++)
		{
			list[k].transform.position = vector;
			list[k].SetParent(base.transform.Find("HitEffectBox"));
			_SetMoveAnimation(list[k], list2[k], deg);
		}
	}

	private void _SetMoveAnimation(GameObject obj, Vector3 endPos, float deg, float delay = 0f)
	{
		iTween.MoveTo(obj, iTween.Hash("position", endPos, "time", 0.3f, "delay", delay, "easetype", "easeOutElastic"));
		GameObject gameObject = null;
		FishingStarAnimation[] componentsInChildren = obj.GetComponentsInChildren<FishingStarAnimation>(true);
		foreach (FishingStarAnimation fishingStarAnimation in componentsInChildren)
		{
			gameObject = fishingStarAnimation.gameObject;
		}
		if (gameObject != null)
		{
			iTween.RotateTo(obj, iTween.Hash("z", deg, "time", 0.3f, "delay", delay, "easetype", "easeOutBack", "oncomplete", "_SetUIStar", "oncompletetarget", base.gameObject, "oncompleteparams", gameObject));
		}
		else
		{
			iTween.RotateTo(obj, iTween.Hash("z", deg, "time", 0.3f, "delay", delay, "easetype", "easeOutBack", "oncomplete", "_FadeOutStar", "oncompletetarget", base.gameObject, "oncompleteparams", obj));
		}
	}

	private void _SetUIStar(GameObject obj)
	{
		StartCoroutine(_SetUIStarWait(obj));
	}

	private IEnumerator _SetUIStarWait(GameObject obj)
	{
		yield return new WaitForSeconds(0.3f);
		if (obj != null)
		{
			obj.GetComponent<FishingStarAnimation>().SetUp();
		}
	}

	private void _FadeOutStar(GameObject obj)
	{
		iTween.ScaleTo(obj, iTween.Hash("scale", Vector3.zero, "time", 0.5f, "delay", 0.5f, "easetype", "easeOutElastic", "oncomplete", "_DestroyStar", "oncompletetarget", base.gameObject, "oncompleteparams", obj));
	}

	private void _DestroyStar(GameObject obj)
	{
		Object.Destroy(obj);
	}

	private void _SetHitSound(int hitCount)
	{
		SoundManager.SE sE = SoundManager.SE.FishRating1;
		switch (hitCount)
		{
		case 4:
			sE = SoundManager.SE.FishRating1;
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CoinEnter);
			break;
		case 3:
			sE = SoundManager.SE.FishRating4;
			break;
		case 2:
			sE = SoundManager.SE.FishRating4;
			break;
		case 1:
			sE = SoundManager.SE.FishRating4;
			break;
		default:
			sE = SoundManager.SE.FishRating5;
			break;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(sE);
	}
}
