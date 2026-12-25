using System.Collections;
using UnityEngine;

public class BalloonAnimationManager : MonoBehaviour
{
	public CatBalloonAnimationManager m_CatBalloonManager;

	public GameObject m_Line;

	public GameObject m_Light;

	public LegacyParticleEmitter m_StarParticle;

	public void TouchBalloon(bool isSoundOn)
	{
		GetComponent<exSprite>().enabled = false;
		m_Line.gameObject.SetActive(false);
		m_Light.gameObject.SetActive(false);
		m_StarParticle.gameObject.SetActive(true);
		m_StarParticle.emit = true;
		m_CatBalloonManager.SpeedUp();
		if (isSoundOn)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BALLOON);
		}
		StartCoroutine(DestroyDelay());
	}

	private IEnumerator DestroyDelay()
	{
		yield return new WaitForSeconds(1f);
		Object.Destroy(base.gameObject);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
