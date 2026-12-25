using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrabAnimationManager : MonoBehaviour
{
	public enum AnimState
	{
		NONE = -1,
		START = 0,
		MOVE = 1,
		WAIT = 2,
		TOUCH = 3,
		END = 4,
		WAIT_DESTROY = 5
	}

	public exSprite m_CrabSprite;

	public exSprite m_CrabShadow;

	public bool m_IsBigAnimal;

	public FlowerSeed m_FlowerSeedPrefab;

	private Vector3 m_StartPos;

	private Vector3 m_LastPos;

	private Vector3 m_TargetPos;

	private float m_DeltaTime;

	private AnimState m_AnimState;

	private float m_RandomWait;

	private bool m_IsTouched;

	private float m_BigCrabTimer;

	private float m_BigCrabLimit = 5f;

	public TextMeshHelper m_Counter;

	private int m_TouchCount;

	private void Start()
	{
		m_StartPos = base.transform.localPosition;
		m_CrabSprite.color = Color.clear;
		m_CrabShadow.color = Color.clear;
		m_BigCrabTimer = 0f;
		if (m_Counter != null)
		{
			m_Counter.gameObject.SetActive(false);
		}
	}

	private void Update()
	{
		if (m_IsBigAnimal && m_IsTouched && m_AnimState != AnimState.END && m_AnimState != AnimState.WAIT_DESTROY)
		{
			m_BigCrabTimer += Time.deltaTime;
		}
		switch (m_AnimState)
		{
		case AnimState.START:
			StartAnimation();
			break;
		case AnimState.WAIT:
			WaitAnimation();
			break;
		case AnimState.MOVE:
			MoveAnimation();
			break;
		case AnimState.TOUCH:
			TouchAnimation();
			break;
		case AnimState.END:
			EndAnimation();
			break;
		case AnimState.WAIT_DESTROY:
			break;
		}
	}

	private void StartAnimation()
	{
		m_DeltaTime += Time.deltaTime * 0.2f;
		base.transform.localPosition = Vector3.Lerp(m_StartPos, new Vector3(m_StartPos.x + 5f, m_StartPos.y, m_StartPos.z), m_DeltaTime);
		if (m_DeltaTime <= 0.5f)
		{
			m_CrabSprite.color = Color.Lerp(Color.clear, Color.white, m_DeltaTime * 2f);
			m_CrabShadow.color = Color.Lerp(Color.clear, Color.white, m_DeltaTime * 2f);
		}
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_LastPos = base.transform.localPosition;
			m_AnimState = AnimState.WAIT;
		}
	}

	private void WaitAnimation()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_LastPos = base.transform.localPosition;
			if (Random.value < 0.1f)
			{
				m_AnimState = AnimState.END;
			}
			else if (Random.value < 0.2f)
			{
				m_TargetPos = new Vector3(m_StartPos.x + 5f + Random.Range(-3f, 3f), m_LastPos.y, m_LastPos.z);
				m_AnimState = AnimState.MOVE;
			}
		}
	}

	private void MoveAnimation()
	{
		m_DeltaTime += Time.deltaTime * 0.3f;
		base.transform.localPosition = Vector3.Lerp(m_LastPos, m_TargetPos, m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_AnimState = AnimState.WAIT;
		}
	}

	private void TouchAnimation()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime >= 3f)
		{
			m_DeltaTime = 0f;
			m_CrabSprite.transform.localPosition = new Vector3(0f, (!m_IsBigAnimal) ? 0.27f : 1.1f, 0f);
			m_CrabSprite.transform.localEulerAngles = Vector3.zero;
			m_AnimState = ((!m_IsBigAnimal || !(m_BigCrabTimer <= m_BigCrabLimit)) ? AnimState.END : AnimState.WAIT);
		}
		else
		{
			if (m_DeltaTime <= 0.1f)
			{
				m_CrabSprite.transform.localPosition = Vector3.Lerp(new Vector3(0f, 0.25f, 0f), new Vector3(0f, 3f, 0f), m_DeltaTime * 5f);
			}
			else
			{
				m_CrabSprite.transform.localPosition = Vector3.Lerp(new Vector3(0f, 3f, 0f), new Vector3(0f, (!m_IsBigAnimal) ? 0.2f : 0.85f, 0f), (m_DeltaTime - 0.1f) * 5f);
			}
			m_CrabSprite.transform.localEulerAngles = Vector3.Lerp(Vector3.zero, new Vector3(0f, 0f, 180f), m_DeltaTime * 5f);
		}
	}

	private void EndAnimation()
	{
		if (m_DeltaTime == 0f)
		{
			if (m_IsBigAnimal)
			{
				if (m_IsTouched && TutorialController.IsTutorialEnd("SearchSeed"))
				{
					int num = Mathf.Clamp(m_TouchCount / FlowerBedSettings.BIG_CRAB_SEED_RATIO, 0, FlowerBedSettings.BIG_CRAB_MAX_COUNT);
					List<Pair<ItemList, int>> list = new List<Pair<ItemList, int>>();
					for (int i = 0; i < num; i++)
					{
						list.Add(FlowerBedSettingsUtil.I.LotBigCrab());
					}
					StartCoroutine(_AnySeeds(list));
				}
			}
			else if (m_IsTouched && TutorialController.IsTutorialEnd("SearchSeed") && Random.value < FlowerBedSettings.NORMAL_CRAB_SEED_RATE)
			{
				Pair<ItemList, int> seed = FlowerBedSettingsUtil.I.LotNormalCrab();
				StartCoroutine(_AutoGetSeedAnimation(seed));
			}
		}
		m_DeltaTime += Time.deltaTime;
		base.transform.localPosition = Vector3.Lerp(m_LastPos, m_StartPos, m_DeltaTime);
		if (m_DeltaTime >= 0.5f)
		{
			m_CrabSprite.color = Color.Lerp(Color.white, Color.clear, (m_DeltaTime - 0.5f) * 2f);
			m_CrabShadow.color = Color.Lerp(Color.white, Color.clear, (m_DeltaTime - 0.5f) * 2f);
		}
		if (m_DeltaTime >= 1f)
		{
			if (m_IsBigAnimal)
			{
				AnimalController.sInstance.DecrementCrabCount();
			}
			StartCoroutine(WaitDestroy());
			m_AnimState = AnimState.WAIT_DESTROY;
		}
	}

	public void TouchAnimal()
	{
		if (m_IsBigAnimal)
		{
			if (m_BigCrabTimer > m_BigCrabLimit || m_AnimState == AnimState.END)
			{
				return;
			}
			m_TouchCount++;
			if (m_TouchCount > 0)
			{
				m_Counter.GetComponent<TextMesh>().characterSize = ((m_TouchCount >= 20) ? 0.4f : ((m_TouchCount < 10) ? 0.2f : 0.3f));
				m_Counter.Color = ((m_TouchCount >= 20) ? new Color(0.976f, 0.275f, 0.435f) : ((m_TouchCount < 10) ? Color.white : Color.yellow));
				m_Counter.SetText(m_TouchCount.ToString());
				m_Counter.GetComponent<Animation>().Play("Counter");
				m_Counter.gameObject.SetActive(true);
			}
		}
		else
		{
			if (m_IsTouched)
			{
				return;
			}
			AnimalController.sInstance.DecrementCrabCount();
		}
		if (!m_IsTouched)
		{
			m_CrabSprite.color = Color.white;
			m_CrabShadow.color = Color.white;
		}
		m_IsTouched = true;
		GameController.CreateExpStar(base.gameObject);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter2);
		m_DeltaTime = 0f;
		m_LastPos = base.transform.localPosition;
		m_AnimState = AnimState.TOUCH;
	}

	private IEnumerator WaitDestroy()
	{
		float deltatime = 0f;
		if (m_IsTouched)
		{
			if (m_IsBigAnimal)
			{
				AchievementController.sInstance.Overwrite("MAX_TAP_BIG_CRAB", m_TouchCount);
			}
			else
			{
				AchievementController.sInstance.CountUp("DESTROY_CRAB");
			}
		}
		int count;
		do
		{
			count = 0;
			deltatime += Time.deltaTime;
			if (!(deltatime < 5f))
			{
				continue;
			}
			foreach (Transform child in base.transform)
			{
				if (child.name == "ExpStar(Clone)")
				{
					count++;
					yield return null;
				}
			}
		}
		while (count != 0);
		Object.Destroy(base.gameObject);
	}

	private IEnumerator _AnySeeds(List<Pair<ItemList, int>> seeds)
	{
		foreach (Pair<ItemList, int> seed in seeds)
		{
			StartCoroutine(_AutoGetSeedAnimation(seed));
			yield return new WaitForSeconds(0.3f);
		}
	}

	private IEnumerator _AutoGetSeedAnimation(Pair<ItemList, int> seed)
	{
		for (int index = 0; index < seed.Value; index++)
		{
			FlowerSeed obj = Object.Instantiate(m_FlowerSeedPrefab);
			obj.transform.parent = GameController.sInstance.m_FlowerSeedBox.transform;
			obj.transform.position = base.transform.position;
			obj.transform.localScale = Vector3.one;
			obj.gameObject.SetActive(true);
			obj.SetItem(seed.Key, 1);
			obj.StartToShutterAnimation(seed);
			yield return new WaitForSeconds(0.2f);
		}
	}
}
