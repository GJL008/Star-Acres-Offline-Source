using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoleAnimationManager : MonoBehaviour
{
	public enum AnimState
	{
		NONE = -1,
		START = 0,
		TOUCH = 1,
		WAIT = 2,
		END = 3,
		WAIT_DESTROY = 4
	}

	public int m_MapId;

	public exSprite m_MoleSprite;

	public bool m_IsBigAnimal;

	public LegacyParticleEmitter m_Particle;

	public FlowerSeed m_FlowerSeedPrefab;

	private float m_DeltaTime;

	private AnimState m_AnimState;

	private float m_RandomWait;

	private bool m_IsTouched;

	private float m_MoleScale = 0.02f;

	private float m_MoleReturnTime = 1f;

	private float m_BigMoleTimer;

	private float m_BigMoleLimit = 5f;

	public TextMeshHelper m_Counter;

	private int m_TouchCount;

	private void Start()
	{
		m_RandomWait = Random.Range(30f, 120f);
		m_MoleScale = ((!m_IsBigAnimal) ? 0.01f : 0.03f);
		m_MoleReturnTime = ((!m_IsBigAnimal) ? 1f : 0.2f);
		m_BigMoleTimer = 0f;
		m_TouchCount = 0;
		if (m_Counter != null)
		{
			m_Counter.gameObject.SetActive(false);
		}
	}

	private void Update()
	{
		if (m_IsBigAnimal && m_IsTouched && m_AnimState != AnimState.END && m_AnimState != AnimState.WAIT_DESTROY)
		{
			m_BigMoleTimer += Time.deltaTime;
			if (m_BigMoleTimer > m_BigMoleLimit)
			{
				m_AnimState = AnimState.END;
			}
		}
		switch (m_AnimState)
		{
		case AnimState.START:
			StartAnimation();
			break;
		case AnimState.WAIT:
			WaitAnimation();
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
		m_DeltaTime += 0.2f;
		m_MoleSprite.scale = Vector2.Lerp(new Vector2(m_MoleScale, 0f), new Vector2(m_MoleScale, m_MoleScale), m_DeltaTime);
		if (m_DeltaTime >= 1f)
		{
			m_DeltaTime = 0f;
			m_AnimState = AnimState.WAIT;
		}
	}

	private void WaitAnimation()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime >= m_RandomWait)
		{
			m_DeltaTime = 0f;
			m_AnimState = AnimState.END;
		}
	}

	private void TouchAnimation()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_DeltaTime >= 2f)
		{
			m_DeltaTime = 0f;
			m_MoleSprite.transform.localEulerAngles = Vector3.zero;
			m_AnimState = ((!m_IsBigAnimal || !(m_BigMoleTimer <= m_BigMoleLimit)) ? AnimState.END : AnimState.WAIT);
		}
		else if (m_DeltaTime >= m_MoleReturnTime)
		{
			m_MoleSprite.scale = Vector2.Lerp(new Vector2(m_MoleScale, m_MoleScale), new Vector2(m_MoleScale, m_MoleScale), m_DeltaTime - m_MoleReturnTime);
		}
		else
		{
			m_MoleSprite.scale = Vector2.Lerp(new Vector2(m_MoleScale, m_MoleScale), new Vector2(m_MoleScale, m_MoleScale / 2f), m_DeltaTime * 10f);
		}
	}

	private void EndAnimation()
	{
		m_DeltaTime += Time.deltaTime * 3f;
		m_MoleSprite.scale = Vector2.Lerp(new Vector2(m_MoleScale, m_MoleScale), new Vector2(m_MoleScale, 0f), m_DeltaTime);
		if (!(m_DeltaTime >= 2f))
		{
			return;
		}
		if (m_IsBigAnimal)
		{
			AnimalController.sInstance.DecrementMoleCount();
			if (m_IsTouched && TutorialController.IsTutorialEnd("SearchSeed"))
			{
				int num = Mathf.Clamp(m_TouchCount / FlowerBedSettings.BIG_MOLE_SEED_RATIO, 0, FlowerBedSettings.BIG_MOLE_MAX_COUNT);
				List<Pair<ItemList, int>> list = new List<Pair<ItemList, int>>();
				for (int i = 0; i < num; i++)
				{
					list.Add(FlowerBedSettingsUtil.I.LotBigMole());
				}
				StartCoroutine(_AnySeeds(list));
			}
		}
		else if (m_IsTouched && TutorialController.IsTutorialEnd("SearchSeed") && Random.value < FlowerBedSettings.NORMAL_MOLE_SEED_RATE)
		{
			Pair<ItemList, int> seed = FlowerBedSettingsUtil.I.LotNormalMole();
			StartCoroutine(_AutoGetSeedAnimation(seed));
		}
		AnimalController.sInstance.DeleteMoleMapId(m_MapId);
		StartCoroutine(WaitDestroy());
		m_AnimState = AnimState.WAIT_DESTROY;
	}

	public void TouchAnimal()
	{
		if (m_IsBigAnimal)
		{
			if (m_BigMoleTimer > m_BigMoleLimit)
			{
				return;
			}
			if (m_Particle != null)
			{
				m_TouchCount++;
				if (m_TouchCount > 0)
				{
					m_Counter.GetComponent<TextMesh>().characterSize = ((m_TouchCount >= 20) ? 0.4f : ((m_TouchCount < 10) ? 0.2f : 0.3f));
					m_Counter.Color = ((m_TouchCount >= 20) ? new Color(0.976f, 0.275f, 0.435f) : ((m_TouchCount < 10) ? Color.white : Color.yellow));
					m_Counter.SetText(m_TouchCount.ToString());
					m_Counter.GetComponent<Animation>().Play("Counter");
					m_Counter.gameObject.SetActive(true);
				}
				StartCoroutine(OneShotParticle());
			}
		}
		else
		{
			if (m_IsTouched)
			{
				return;
			}
			m_MoleSprite.GetComponent<exSpriteAnimation>().Stop();
			AnimalController.sInstance.DecrementMoleCount();
		}
		m_IsTouched = true;
		GameController.CreateExpStar(base.gameObject);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter2);
		m_DeltaTime = 0f;
		m_AnimState = AnimState.TOUCH;
	}

	private IEnumerator OneShotParticle()
	{
		m_Particle.emit = true;
		yield return new WaitForSeconds(0.3f);
		m_Particle.emit = false;
	}

	private IEnumerator WaitDestroy()
	{
		float deltatime = 0f;
		if (m_IsTouched)
		{
			if (m_IsBigAnimal)
			{
				AchievementController.sInstance.Overwrite("MAX_TAP_BIG_MOLE", m_TouchCount);
			}
			else
			{
				AchievementController.sInstance.CountUp("DESTROY_MOLE");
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
