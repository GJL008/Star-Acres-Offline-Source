using System.Collections.Generic;
using UnityEngine;

public class TutorialAnime_FightFish : TutorialAnimeBase
{
	[SerializeField]
	private Transform m_Hand;

	[SerializeField]
	private GameObject m_TutorialFish;

	[SerializeField]
	private TextMeshHelper m_CommentText;

	protected override void Awake()
	{
		base.Awake();
		m_CommentText.text = GameString.GetString("FISHINGBATTLETUTORIALCOMMENT1");
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		m_TutorialFish.SetActive(true);
		m_CommentText.text = GameString.GetString("FISHINGBATTLETUTORIALCOMMENT1");
	}

	public void ShowText1()
	{
		m_CommentText.text = GameString.GetString("FISHINGBATTLETUTORIALCOMMENT1");
	}

	public void ShowText2()
	{
		m_CommentText.text = GameString.GetString("FISHINGBATTLETUTORIALCOMMENT2");
	}

	public void CreateBigHitEffect()
	{
		GameObject gameObject = null;
		Transform transform = base.transform.Find("Field/HitEffectBox");
		List<GameObject> list = new List<GameObject>();
		List<Vector3> list2 = new List<Vector3>();
		Vector3 vector = m_TutorialFish.transform.position + new Vector3(0f, 0f, -1f);
		float deg = 361f;
		gameObject = base.transform.Find("Field/HitEffectObjects/StarBig").gameObject;
		list.Add(Object.Instantiate(gameObject));
		list2.Add(vector + new Vector3(0f, 100f, 0f));
		for (int i = 0; i < list.Count; i++)
		{
			list[i].transform.position = vector;
			list[i].SetParent(base.transform.Find("Field/HitEffectBox"));
			list[i].transform.localScale = Vector3.one;
			_SetMoveAnimation(list[i], list2[i], deg);
		}
	}

	public void CreateBatsuHitEffect()
	{
		GameObject gameObject = null;
		Transform transform = base.transform.Find("Field/HitEffectBox");
		List<GameObject> list = new List<GameObject>();
		List<Vector3> list2 = new List<Vector3>();
		Vector3 vector = m_TutorialFish.transform.position + new Vector3(0f, 0f, -1f);
		float deg = 360f;
		gameObject = base.transform.Find("Field/HitEffectObjects/Batsu").gameObject;
		list.Add(Object.Instantiate(gameObject));
		list2.Add(vector + new Vector3(0f, 100f, 0f));
		for (int i = 0; i < list.Count; i++)
		{
			list[i].transform.position = vector;
			list[i].SetParent(base.transform.Find("Field/HitEffectBox"));
			list[i].transform.localScale = Vector3.one;
			_SetMoveAnimation(list[i], list2[i], deg);
		}
	}

	public void DestroyHitEffect()
	{
		foreach (Transform item in base.transform.Find("Field/HitEffectBox"))
		{
			Object.Destroy(item.gameObject);
		}
	}

	private void _SetMoveAnimation(GameObject obj, Vector3 endPos, float deg, float delay = 0f)
	{
		iTween.MoveTo(obj, iTween.Hash("position", endPos, "time", 0.3f, "delay", delay, "easetype", "easeOutElastic"));
		GameObject gameObject = null;
		FishingStarAnimation[] componentsInChildren = obj.GetComponentsInChildren<FishingStarAnimation>(true);
		foreach (FishingStarAnimation fishingStarAnimation in componentsInChildren)
		{
			gameObject = fishingStarAnimation.gameObject;
		}
		if (gameObject != null)
		{
			iTween.RotateTo(obj, iTween.Hash("z", deg, "time", 0.3f, "delay", delay, "easetype", "easeOutBack", "oncomplete", "_SetUIStar", "oncompletetarget", base.gameObject, "oncompleteparams", gameObject));
		}
		else
		{
			iTween.RotateTo(obj, iTween.Hash("z", deg, "time", 0.3f, "delay", delay, "easetype", "easeOutBack", "oncomplete", "_FadeOutStar", "oncompletetarget", base.gameObject, "oncompleteparams", obj));
		}
	}
}
