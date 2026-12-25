using System.Collections;
using UnityEngine;

public class OneShot : MonoBehaviour
{
	public bool m_OneTimeEmit;

	public float m_LifeTime = -1f;

	private void Start()
	{
		if (!m_OneTimeEmit && m_LifeTime > 0f)
		{
			StartCoroutine(DestroyWait(m_LifeTime));
		}
		else
		{
			StartCoroutine(StopEmit());
		}
	}

	private void Update()
	{
	}

	public void SetOneShot(float time)
	{
		if (!(m_LifeTime > 0f))
		{
			StartCoroutine(DestroyWait(time));
		}
	}

	public IEnumerator StopEmit()
	{
		yield return new WaitForSeconds(0.5f);
		GetComponent<LegacyParticleEmitter>().emit = false;
		yield return new WaitForSeconds(3f);
		Object.Destroy(base.gameObject);
	}

	public IEnumerator DestroyWait(float time)
	{
		yield return new WaitForSeconds(time);
		GetComponent<LegacyParticleEmitter>().emit = false;
		yield return new WaitForSeconds(3f);
		Object.Destroy(base.gameObject);
	}
}
