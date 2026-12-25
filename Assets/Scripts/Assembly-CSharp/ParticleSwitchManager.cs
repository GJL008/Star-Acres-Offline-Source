using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleSwitchManager : MonoBehaviour
{
	public List<LegacyParticleEmitter> m_FrontEmitterList;

	public List<LegacyParticleEmitter> m_BackEmitterList;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void SwitchFront()
	{
		foreach (LegacyParticleEmitter frontEmitter in m_FrontEmitterList)
		{
			frontEmitter.emit = true;
		}
		foreach (LegacyParticleEmitter backEmitter in m_BackEmitterList)
		{
			backEmitter.emit = false;
		}
	}

	private void SwitchBack()
	{
		foreach (LegacyParticleEmitter frontEmitter in m_FrontEmitterList)
		{
			frontEmitter.emit = false;
		}
		foreach (LegacyParticleEmitter backEmitter in m_BackEmitterList)
		{
			backEmitter.emit = true;
		}
	}

	private void UnActive()
	{
		foreach (LegacyParticleEmitter frontEmitter in m_FrontEmitterList)
		{
			frontEmitter.emit = false;
		}
		foreach (LegacyParticleEmitter backEmitter in m_BackEmitterList)
		{
			backEmitter.emit = false;
		}
		StartCoroutine(DestroyThis());
	}

	private IEnumerator DestroyThis()
	{
		yield return new WaitForSeconds(3f);
		Object.Destroy(base.gameObject);
	}
}
