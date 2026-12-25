using UnityEngine;

public class TutorialArrow
{
	public Transform defaultParent;

	public GameObject arrow;

	public TutorialArrowObject arrowObject;

	public static TutorialArrow Create(Transform defaultParent, GameObject prefab)
	{
		TutorialArrow tutorialArrow = new TutorialArrow();
		tutorialArrow.defaultParent = defaultParent;
		tutorialArrow.arrow = Object.Instantiate(prefab);
		tutorialArrow.arrowObject = tutorialArrow.arrow.GetComponentInChildren<TutorialArrowObject>();
		return tutorialArrow;
	}

	public GameObject Active(Vector3 pos, Quaternion rotate, Transform parent = null)
	{
		arrowObject.Reset();
		if (parent != null)
		{
			arrow.transform.parent = parent;
			arrow.transform.localPosition = pos;
		}
		else
		{
			arrow.transform.parent = defaultParent;
			arrow.transform.position = pos;
		}
		arrow.transform.localScale = Vector3.one;
		arrow.transform.localRotation = rotate;
		arrow.SetActive(true);
		return arrow;
	}

	public void Deactive()
	{
		arrow.transform.parent = defaultParent;
		arrow.SetActive(false);
	}
}
