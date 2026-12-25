using System;
using System.Collections;
using UnityEngine;

public class PointAnimation : MonoBehaviour
{
	[SerializeField]
	private float m_AnimationTime;

	private Vector3 m_FirstPos;

	private Vector3 m_EndPos;

	private Action m_Callback;

	public void Init(Transform parent, Vector3 pos, int count, Action callback = null)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(base.gameObject);
		gameObject.SetParent(parent);
		gameObject.transform.position = new Vector3(pos.x, pos.y, parent.position.z - 1f);
		PointAnimation component = gameObject.GetComponent<PointAnimation>();
		component.m_FirstPos = gameObject.transform.localPosition;
		component.m_EndPos = new Vector3(UnityEngine.Random.Range(-0.8f, 0f), -2f, -1f);
		component.m_Callback = callback;
		component.Play((float)count * 0.1f);
	}

	private void Play(float delay)
	{
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", 0.7f, "delay", delay, "easetype", "easeInQuad", "onupdate", "_StarAnimation", "oncomplete", "_Finish"));
	}

	private void _StarAnimation(float time)
	{
		PointAnimation component = GetComponent<PointAnimation>();
		component.transform.localPosition = Vector3.Slerp(component.m_FirstPos, component.m_EndPos, time);
	}

	private void _Finish()
	{
		PointAnimation component = GetComponent<PointAnimation>();
		iTween.ShakePosition(base.transform.parent.parent.gameObject, iTween.Hash("amount", new Vector3(30f, 30f, 0f), "time", 0.3f));
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ShopExperience, 0.4f);
		component.transform.Find("StarParticle").GetComponent<LegacyParticleEmitter>().emit = false;
		component.transform.Find("Point").GetComponent<exSprite>().color = Color.clear;
		if (component.m_Callback != null)
		{
			component.m_Callback();
		}
		StartCoroutine(_DestroyThis());
	}

	private IEnumerator _DestroyThis()
	{
		yield return new WaitForSeconds(3f);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
