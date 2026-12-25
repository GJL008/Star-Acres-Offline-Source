using UnityEngine;

public class BuildingCoverAnimationManager : MonoBehaviour
{
	public void AnimateChildren(Transform parentObj)
	{
		foreach (Transform item in parentObj)
		{
			if (item.GetComponent<Animation>() != null && item.gameObject.activeSelf && item.name != "Cat")
			{
				item.GetComponent<Animation>().Play(item.GetComponent<Animation>().clip.name);
			}
			AnimateChildren(item);
		}
	}
}
