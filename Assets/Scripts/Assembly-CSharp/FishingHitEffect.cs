using UnityEngine;

public class FishingHitEffect : MonoBehaviour
{
	private void _SetUIStar()
	{
		GameObject gameObject = Object.Instantiate(base.transform.Find("UIStar").gameObject);
		gameObject.SetParent(GameObject.Find("UI").transform.Find("UIFishingFight/FishGauge/CatIcon"));
		gameObject.SetActive(true);
		Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(base.transform.position);
		gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, -6f);
		iTween.MoveTo(gameObject, iTween.Hash("position", gameObject.transform.parent.position, "time", 1f, "easetype", "easeOutCubic"));
		GetComponent<exSprite>().enabled = false;
	}
}
