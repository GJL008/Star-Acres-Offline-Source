using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class TutorialAnimeBase : MonoBehaviour
{
	[SerializeField]
	protected GameObject handImage;

	[SerializeField]
	protected GameObject popup;

	[SerializeField]
	protected GameObject itemIcon;

	[SerializeField]
	protected GameObject itemIconOnpopup;

	private TutorialBase tutorialBase;

	private bool alreadyFinished;

	private AnimationState animeState;

	private Vector3 defaultHandPosition = Vector3.zero;

	private Vector3 defaultHandScale = Vector3.one;

	private Quaternion defaultHandRotate = Quaternion.identity;

	[SerializeField]
	private UseItemAnimation useItemAnimePrefab;

	private List<GameObject> deleteObjectWhenReset = new List<GameObject>();

	private List<GameObject> animalList = new List<GameObject>();

	private List<Vector3> animalStartPosition = new List<Vector3>();

	protected void CreateUseItemAnimation(Vector3 position, ItemList item, Transform parent)
	{
		position += new Vector3(0f, 218.75f, -2f);
		UseItemAnimation useItemAnimation = UseItemAnimation.Instantiate(useItemAnimePrefab, item, Vector3.zero);
		useItemAnimation.transform.parent = parent;
		useItemAnimation.transform.position = position;
		useItemAnimation.m_lastPositionY = useItemAnimation.transform.localPosition.y - 156.25f;
		deleteObjectWhenReset.Add(useItemAnimation.gameObject);
	}

	protected virtual void Awake()
	{
		if ((bool)popup)
		{
			popup.SetActive(false);
			popup.transform.localScale = Vector3.zero;
		}
		if ((bool)handImage)
		{
			foreach (Transform item in handImage.transform.parent)
			{
				if (item != handImage.transform)
				{
					item.gameObject.SetActive(false);
				}
			}
			handImage.transform.parent.gameObject.SetActive(true);
		}
		if ((bool)itemIcon)
		{
			itemIcon.SetActive(false);
		}
		if ((bool)itemIconOnpopup)
		{
			itemIconOnpopup.SetActive(true);
		}
	}

	protected virtual void OnFinishAnimation()
	{
		if (!alreadyFinished)
		{
			alreadyFinished = true;
			TutorialController.ActiveCloseButton();
		}
		ResetAnimation();
		GetComponent<Animation>().Play();
	}

	protected virtual void ResetAnimation()
	{
		if (popup != null)
		{
			popup.SetActive(false);
		}
		if (itemIcon != null)
		{
			itemIcon.SetActive(false);
		}
		if ((bool)itemIconOnpopup)
		{
			itemIconOnpopup.SetActive(true);
		}
		animeState.time = 0f;
		if ((bool)handImage)
		{
			Transform transform = handImage.transform;
			transform.localPosition = defaultHandPosition;
			transform.localScale = defaultHandScale;
			transform.localRotation = defaultHandRotate;
		}
		foreach (GameObject item in deleteObjectWhenReset)
		{
			Object.Destroy(item);
		}
		deleteObjectWhenReset.Clear();
		ResetAnimalPosition();
	}

	public void Play(TutorialBase tutorial, string animeName)
	{
		tutorialBase = tutorial;
		AnimationState animationState = (animeState = GetComponent<Animation>()[animeName]);
		if (animationState == null)
		{
			Debug.LogError("指定されたアニメ'" + animeName + "'がありません");
		}
		if ((bool)handImage)
		{
			Transform transform = handImage.transform;
			defaultHandPosition = transform.localPosition;
			defaultHandScale = transform.transform.localScale;
			defaultHandRotate = transform.transform.localRotation;
		}
		AnimationEvent animationEvent = new AnimationEvent();
		animationEvent.time = animationState.length;
		animationEvent.stringParameter = "OnFinishAnimation";
		animationEvent.functionName = "OnFinishAnimation";
		GetComponent<Animation>().GetClip(animeName).AddEvent(animationEvent);
		ResetAnimation();
		GetComponent<Animation>().Play();
	}

	protected void AddAnimalJumpTarget(GameObject obj)
	{
		animalList.Add(obj);
		animalStartPosition.Add(obj.transform.localPosition);
	}

	private void ResetAnimalPosition()
	{
		for (int i = 0; i < animalList.Count; i++)
		{
			animalList[i].transform.localPosition = animalStartPosition[i];
		}
		StopAllCoroutines();
	}

	protected void JumpAnimal(int i)
	{
		StartCoroutine(_JumpAnimal(i));
	}

	private IEnumerator _JumpAnimal(int i)
	{
		float a = 0f;
		Transform trans = animalList[i].transform;
		Vector3 b = trans.localPosition;
		Vector3 e = b + Vector3.up;
		while (a < 1f)
		{
			a += Time.deltaTime * 3f;
			if (a < 0.5f)
			{
				trans.localPosition = Vector3.Lerp(b, e, a + a);
			}
			else
			{
				trans.localPosition = Vector3.Lerp(e, b, (a - 0.5f) * 2f);
			}
			yield return new WaitForSeconds(0f);
		}
		trans.localPosition = b;
	}

	public void Tap()
	{
		AnimationState animationState = handImage.GetComponent<Animation>()["Tap"];
		animationState.speed = 1f;
		animationState.normalizedTime = 0f;
		handImage.GetComponent<Animation>().Play("Tap");
	}

	public void UnTap()
	{
		AnimationState animationState = handImage.GetComponent<Animation>()["Tap"];
		animationState.speed = -1f;
		animationState.normalizedTime = 1f;
		handImage.GetComponent<Animation>().Play("Tap");
	}

	public void OpenPopup()
	{
		popup.SetActive(true);
		popup.GetComponent<Animation>().Play("OpenPopUp");
		popup.GetComponent<Animation>().Sample();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchTap);
	}

	public void ClosePopup()
	{
		popup.SetActive(false);
	}

	public void ShowItemIcon()
	{
		if ((bool)itemIcon)
		{
			itemIcon.SetActive(true);
		}
		if ((bool)itemIconOnpopup)
		{
			itemIconOnpopup.SetActive(false);
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PopUpTap);
	}

	public void HideItemIcon()
	{
		itemIcon.SetActive(false);
	}
}
