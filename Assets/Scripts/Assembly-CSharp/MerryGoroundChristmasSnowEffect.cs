using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MerryGoroundChristmasSnowEffect : MonoBehaviour
{
	[SerializeField]
	private LegacyParticleEmitter[] m_SnowParticles;

	[SerializeField]
	private Vector3[] m_ParticlePositions;

	[SerializeField]
	private float m_AftergrowTime;

	private bool playParticle;

	private MerryGoround merryGoround;

	private ObjectManager objManager;

	private List<Vector3> m_RevParticlePostions = new List<Vector3>
	{
		new Vector3(1.25f, 0.1f, 0f),
		new Vector3(0f, -1f, -3f),
		new Vector3(-1.25f, 0.1f, 0f)
	};

	private List<Vector3> m_ParticleLocalVel = new List<Vector3>
	{
		new Vector3(-0.25f, 0f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(0.25f, 0f, 0f)
	};

	private List<Vector3> m_RevParticleLocalVel = new List<Vector3>
	{
		new Vector3(0.25f, 0f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(-0.25f, 0f, 0f)
	};

	private void Awake()
	{
		playParticle = false;
		merryGoround = base.transform.GetComponent<MerryGoround>();
		objManager = base.transform.GetComponent<ObjectManager>();
	}

	private void Update()
	{
		if (merryGoround.Working && !playParticle)
		{
			playParticle = true;
			StartParticle();
		}
		else if (!merryGoround.Working && playParticle)
		{
			playParticle = false;
			StartCoroutine("StopParticle");
		}
	}

	private void StartParticle()
	{
		for (int i = 0; i < m_SnowParticles.Length; i++)
		{
			if (objManager.TurnFlag)
			{
				m_SnowParticles[i].transform.localPosition = m_RevParticlePostions[i];
				m_SnowParticles[i].GetComponent<LegacyParticleEmitter>().localVelocity = m_RevParticleLocalVel[i];
			}
			else
			{
				m_SnowParticles[i].transform.localPosition = m_ParticlePositions[i];
				m_SnowParticles[i].GetComponent<LegacyParticleEmitter>().localVelocity = m_ParticleLocalVel[i];
			}
			m_SnowParticles[i].emit = true;
		}
	}

	private IEnumerator StopParticle()
	{
		yield return new WaitForSeconds(m_AftergrowTime);
		for (int index = 0; index < m_SnowParticles.Length; index++)
		{
			m_SnowParticles[index].emit = false;
		}
	}
}
