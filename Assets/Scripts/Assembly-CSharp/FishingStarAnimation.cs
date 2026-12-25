using System.Collections;
using UnityEngine;

public class FishingStarAnimation : MonoBehaviour
{
	private GameObject parentGameStar;

	private Vector3 startPos;

	private Vector3 goalPos = new Vector3(0f, 0f, -1f);

	private float positionRate;

	[SerializeField]
	private float speed = 0.01f;

	public void SetUp()
	{
		parentGameStar = base.transform.parent.gameObject;
		base.gameObject.SetParent(GameObject.Find("UI").transform.Find("UIFishingFight/FishGauge/CatIcon"));
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
		base.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
		startPos = base.transform.localPosition;
		base.gameObject.SetActive(true);
		Object.Destroy(parentGameStar);
		StartCoroutine(_Routine());
	}

	private void OnDisable()
	{
		Object.Destroy(base.gameObject);
	}

	private IEnumerator _Routine()
	{
		while (Vector3.Distance(base.transform.localPosition, goalPos) > 0.1f)
		{
			base.transform.localPosition = Vector3.Slerp(startPos, goalPos, positionRate);
			positionRate += speed;
			yield return null;
		}
		_Hide();
		_PlaySound();
		iTween.ShakePosition(base.transform.parent.gameObject, iTween.Hash("amount", new Vector3(20f, 20f, 0f), "time", 0.3f));
		yield return new WaitForSeconds(2f);
		Object.Destroy(base.gameObject);
	}

	private void _Hide()
	{
		GetComponent<exSprite>().enabled = false;
		base.transform.Find("spark").GetComponent<LegacyParticleEmitter>().emit = false;
	}

	private void _PlaySound()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ExperienceEnter);
	}
}
