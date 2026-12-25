using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventHelper : MonoBehaviour
{
	[SerializeField]
	private float InitialWait;

	[SerializeField]
	private GameObject childInstance;

	private void Start()
	{
		if (InitialWait > 0f)
		{
			RandomWait(InitialWait);
		}
	}

	private void Update()
	{
	}

	private void SetActive()
	{
		base.gameObject.SetActive(true);
	}

	private void SetUnActive()
	{
		base.gameObject.SetActive(false);
	}

	private void SetDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	private void PlayNextAnimation(int index = 1)
	{
		int num = 0;
		foreach (AnimationState item in GetComponent<Animation>())
		{
			if (num == index)
			{
				GetComponent<Animation>().PlayQueued(item.name);
				break;
			}
			num++;
		}
	}

	private void PlayDefaultAnimation()
	{
		GetComponent<Animation>().PlayQueued(GetComponent<Animation>().clip.name);
	}

	private void StartParticleEmit()
	{
		LegacyParticleEmitter component = GetComponent<LegacyParticleEmitter>();
		if (component != null)
		{
			component.emit = true;
		}
	}

	private void StopParticleEmit()
	{
		LegacyParticleEmitter component = GetComponent<LegacyParticleEmitter>();
		if (component != null)
		{
			component.emit = false;
		}
	}

	private void RandomWait(float maxWait = 1f)
	{
		StartCoroutine(wait(Random.Range(0f, maxWait)));
	}

	private IEnumerator wait(float waitTimer)
	{
		float time = GetComponent<Animation>()[GetComponent<Animation>().clip.name].time;
		GetComponent<Animation>().Stop();
		yield return new WaitForSeconds(waitTimer);
		GetComponent<Animation>()[GetComponent<Animation>().clip.name].time = time;
		GetComponent<Animation>().Play();
	}

	private void PlaySound(SoundManager.SE se)
	{
		EL_Singleton<SoundManager>.GetInstance().Play(se);
	}

	private void CreateChildInstance()
	{
		GameObject gameObject = Object.Instantiate(childInstance);
		gameObject.SetParent(base.transform);
		gameObject.SetlocalPosition(new Vector3(0f, 0f, -1f));
		gameObject.SetlocalOneScale();
		gameObject.SetActive(true);
	}

	private void CreateCloneParticle(string baseObjectName)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Transform item in base.transform)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null && item.name == baseObjectName)
			{
				list.Add(item.gameObject);
			}
		}
		using (List<GameObject>.Enumerator enumerator2 = list.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				GameObject current = enumerator2.Current;
				GameObject gameObject = Object.Instantiate(current);
				gameObject.name = "CloneParticle";
				gameObject.SetParent(base.transform);
				gameObject.SetlocalPosition(current.transform.localPosition);
				gameObject.SetlocalOneScale();
				gameObject.SetActive(true);
			}
		}
	}

	private void CreateCloneParticleForGamePrefabChild(string baseObjectName)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Transform item in base.transform)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null && item.name == baseObjectName)
			{
				list.Add(item.gameObject);
			}
		}
		using (List<GameObject>.Enumerator enumerator2 = list.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				GameObject current = enumerator2.Current;
				GameObject gameObject = Object.Instantiate(current);
				gameObject.name = "CloneParticle";
				gameObject.SetParent(GameController.sInstance.m_Game.transform);
				gameObject.SetPosition(current.transform.position);
				gameObject.SetlocalOneScale();
				gameObject.SetActive(true);
			}
		}
	}

	private void RemoveCloneParticle()
	{
		foreach (Transform item in base.transform)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null && item.name == "CloneParticle")
			{
				Object.Destroy(item.gameObject);
			}
		}
	}
}
