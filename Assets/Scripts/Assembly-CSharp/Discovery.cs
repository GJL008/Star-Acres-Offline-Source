using System;
using UnityEngine;

public class Discovery : MonoBehaviour
{
	[SerializeField]
	private GameObject islandIconPrefab;

	[SerializeField]
	private Transform discoveryIslandParent;

	[SerializeField]
	private new TextMeshHelper name;

	private FriendIslandIcon islandIcon;

	private Action onFinishOpenAnimation;

	private Action onStartOpenAnimation;

	private void Awake()
	{
		base.gameObject.SetActive(false);
		GameObject gameObject = UnityEngine.Object.Instantiate(islandIconPrefab);
		Transform transform = gameObject.transform;
		transform.parent = discoveryIslandParent;
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		islandIcon = gameObject.GetComponent<FriendIslandIcon>();
	}

	private void _PlayOpenAnimation()
	{
		_PlayAnimation(false);
	}

	private void _PlayCloseAnimation()
	{
		_PlayAnimation(true);
	}

	private void _PlayAnimation(bool reverse)
	{
		AnimationState animationState = GetComponent<Animation>()["OpenDiscovery"];
		if (!reverse)
		{
			animationState.normalizedTime = 0f;
			animationState.speed = 1f;
		}
		else
		{
			animationState.normalizedTime = 1f;
			animationState.speed = -1.5f;
		}
		GetComponent<Animation>().Play(animationState.name);
		GetComponent<Animation>().Sample();
	}

	public void Open(FriendListInfoModel info, Action onFinishOpenAnimation)
	{
		int userId = info.friendDetail.userId;
		int shopLv = info.friendDetail.shopLv;
		islandIcon.SetupIconOnly(info, false);
		base.gameObject.SetActive(true);
		name.text = info.friendDetail.name;
		onStartOpenAnimation = null;
		this.onFinishOpenAnimation = onFinishOpenAnimation;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MakeFriend);
		_PlayOpenAnimation();
	}

	public void Close(Action onFinishCloseAnimation)
	{
		_PlayCloseAnimation();
		onFinishOpenAnimation = null;
		onStartOpenAnimation = onFinishCloseAnimation;
	}

	private void _StartOpenAnimation()
	{
		if (onStartOpenAnimation != null)
		{
			onStartOpenAnimation();
		}
	}

	private void _FinishOpenAnimation()
	{
		if (onFinishOpenAnimation != null)
		{
			onFinishOpenAnimation();
		}
	}
}
