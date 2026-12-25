using System.Collections;
using UnityEngine;

public class CatBalloonAnimationManager : MonoBehaviour
{
	public enum CatState
	{
		NONE = -1
	}

	public exSprite m_CatSprite;

	public exSprite m_Shadow;

	public float m_SpeedRate = 1f;

	private float m_Timer;

	private bool m_AnimateFlag;

	private float FALL_TIME = 15f;

	private Vector3 START_POINT = new Vector3(-18f, 55f, -50f);

	private Vector3 END_POINT;

	private Vector2 SHADOW_START_SCALE = new Vector2(0.06f, 0.06f);

	private Vector2 SHADOW_END_SCALE = new Vector2(0.0154f, 0.0154f);

	private Vector3 SHADOW_START_POS = new Vector3(0f, -5f, 0.01f);

	private Vector3 SHADOW_END_POS = new Vector3(0f, -2.27f, 0.01f);

	private Character m_CatCharactor;

	private void Start()
	{
		m_CatCharactor = CatController.PurchaseNewCat();
		m_CatCharactor.Stop();
		START_POINT = GameController.sInstance.m_MainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f));
		START_POINT = new Vector3(START_POINT.x, START_POINT.y + 5f, -50f);
		END_POINT = MapController.GetCharaWalkPositionByMapID(193) + new Vector3(0f, 0f, -5f);
		FALL_TIME *= GameController.sInstance.m_MainCamera.orthographicSize / 8f;
		m_AnimateFlag = true;
	}

	private void Update()
	{
		if (m_AnimateFlag)
		{
			Animate();
		}
	}

	private void Animate()
	{
		m_Timer += Time.deltaTime * m_SpeedRate;
		base.transform.localPosition = Vector3.Lerp(START_POINT, END_POINT, m_Timer / FALL_TIME);
		if (m_Timer > FALL_TIME - 4f)
		{
			float t = (m_Timer - (FALL_TIME - 4f)) / 4f;
			m_Shadow.scale = Vector2.Lerp(SHADOW_START_SCALE, SHADOW_END_SCALE, t);
			m_Shadow.color = Color.Lerp(Color.clear, Color.white, t);
			m_Shadow.transform.localPosition = Vector3.Lerp(SHADOW_START_POS, SHADOW_END_POS, t);
		}
		if (m_Timer > FALL_TIME)
		{
			m_AnimateFlag = false;
			m_Shadow.gameObject.SetActive(false);
			StartCoroutine(Finish());
		}
	}

	public void SpeedUp()
	{
		m_SpeedRate += 0.5f;
	}

	private IEnumerator Finish()
	{
		m_CatSprite.enabled = false;
		Transform balloonList = base.transform.Find("Cat/BalloonList");
		foreach (Transform balloon in balloonList)
		{
			balloon.GetComponent<BalloonAnimationManager>().TouchBalloon(false);
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BALLOON);
		m_CatCharactor.Restart();
		yield return new WaitForSeconds(1f);
		Object.Destroy(base.gameObject);
	}
}
