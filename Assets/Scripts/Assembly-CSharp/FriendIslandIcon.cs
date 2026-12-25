using System.Collections;
using UnityEngine;

public class FriendIslandIcon : MonoBehaviour
{
	[SerializeField]
	private GameObject shopIconPrefab;

	[SerializeField]
	private Transform shopIconParent;

	[SerializeField]
	private Transform fireworksParent;

	[SerializeField]
	private GameObject button;

	[SerializeField]
	private Transform graphics;

	[SerializeField]
	private float minWaitTime = 0.5f;

	[SerializeField]
	private float maxWaitTime = 1.5f;

	[SerializeField]
	private GameObject nameObject;

	[SerializeField]
	private TextMesh nameText;

	[SerializeField]
	private Transform islandScale;

	[SerializeField]
	private exSpriteBorder textBackGround;

	private ExtendShopIconManager shopIconManager;

	private IslandBox parentIslandBox;

	private FriendListInfoModel info;

	private bool myIsland;

	private string beforeSetName = string.Empty;

	private float beforeSetWidth = -1f;

	public FriendListDetailModel DetailInfo
	{
		get
		{
			return info.friendDetail;
		}
	}

	public int userId
	{
		get
		{
			if (info != null)
			{
				return info.friendDetail.userId;
			}
			return -1;
		}
	}

	public string islandName
	{
		get
		{
			if (info != null)
			{
				return info.friendDetail.name;
			}
			return string.Empty;
		}
	}

	public bool MyIsland
	{
		get
		{
			return myIsland;
		}
	}

	public void PlayOpenAnimation(bool delay)
	{
		graphics.localScale = new Vector3(0f, 0f, 1f);
		StartCoroutine(_PlayOpenIslandAnimation(delay));
	}

	public void ResetOpenAnimation()
	{
		graphics.localScale = Vector3.one;
	}

	private IEnumerator _PlayOpenIslandAnimation(bool delay)
	{
		if (delay)
		{
			float time = Random.Range(minWaitTime, maxWaitTime);
			yield return new WaitForSeconds(time);
		}
		graphics.GetComponent<Animation>().Play("OpenIsland");
	}

	public void ShowName(bool show)
	{
		nameObject.SetActive(show);
	}

	private void _SetNameText(string name)
	{
		nameText.text = name;
		_UpdateTextBackGround();
	}

	private void _UpdateTextBackGround()
	{
		float num = nameText.GetComponent<Renderer>().bounds.size.x / base.transform.lossyScale.x;
		if (!(Mathf.Abs(beforeSetWidth - num) < 0.001f))
		{
			beforeSetWidth = num;
			textBackGround.width = num * 1.8f + 30f;
		}
	}

	private void Update()
	{
		if (myIsland)
		{
			_UpdateMyIsland();
		}
		_UpdateTextBackGround();
	}

	private void _UpdateMyIsland()
	{
		if (PlayerController.sInstance == null)
		{
			return;
		}
		FriendListInfoModel myIslandInfo = PlayerController.sInstance.m_MyIslandInfo;
		if (myIslandInfo != null && myIslandInfo.friendDetail != null)
		{
			string text = myIslandInfo.friendDetail.name;
			if (beforeSetName != text)
			{
				_SetNameText(text);
				beforeSetName = text;
			}
		}
		FireworksInfoModel myIslandFireworks = FriendIslandController.GetMyIslandFireworks();
		if (myIslandFireworks != null && myIslandFireworks.on != _IsEnabledFireworks())
		{
			if (myIslandFireworks.on)
			{
				_SetFireworks(myIslandFireworks);
			}
			else
			{
				_StopFireworks();
			}
		}
	}

	public void DisableFireworksTrail()
	{
		foreach (Transform item in fireworksParent)
		{
			Fireworks component = item.GetComponent<Fireworks>();
			if (component != null)
			{
				component.DisableTrail();
			}
		}
	}

	public void SetFireworks(FireworksInfoModel info)
	{
		_SetFireworks(info);
	}

	private bool _IsEnabledFireworks()
	{
		return fireworksParent.childCount > 0;
	}

	private void _StopFireworks()
	{
		foreach (Transform item in fireworksParent)
		{
			Fireworks component = item.GetComponent<Fireworks>();
			if (component != null)
			{
				component.Stop();
			}
		}
	}

	private void _DestroyFireworks()
	{
		foreach (Transform item in fireworksParent)
		{
			Object.Destroy(item.gameObject);
		}
	}

	private void _SetFireworks(FireworksInfoModel info)
	{
		_DestroyFireworks();
		if (info != null && info.on)
		{
			GameObject[] fireworkPrefabs = FriendIslandController.GetFireworkPrefabs();
			int typeId = info.typeId;
			if (typeId >= 0 && fireworkPrefabs.Length > typeId)
			{
				GameObject gameObject = Object.Instantiate(fireworkPrefabs[typeId]);
				Transform transform = gameObject.transform;
				gameObject.GetComponent<Fireworks>().SetExtraShootingInterval(1f);
				transform.parent = fireworksParent;
				transform.localPosition = Vector3.zero;
				transform.localRotation = Quaternion.identity;
				transform.localScale = Vector3.one;
			}
		}
	}

	private void PushIsland()
	{
		if (!MoveFriendIslandDialog.IsOpeningDialog)
		{
			if (myIsland)
			{
				UIController.OpenDialog("DialogMyIslandMenu");
				return;
			}
			parentIslandBox.Visit(this);
			WebRequest.sInstance.sendViewFriendIslandActionLog(info.friendDetail.userId, info.fireworks.typeId);
		}
	}

	public void SetupIconOnly(FriendListInfoModel info, bool myisland)
	{
		_Setup(null, info, myisland, Vector2.one, false, false, true);
	}

	public void Setup(IslandBox islandBox, FriendListInfoModel info, bool myIsland, Vector2 scale, bool disableButton = false)
	{
		_Setup(islandBox, info, myIsland, scale, true, true, disableButton);
	}

	public void Setup(IslandBox islandBox, FriendListInfoModel info, bool myIsland, Vector2 scale, bool enableName, bool enableFirework, bool disableButton = false)
	{
		_Setup(islandBox, info, myIsland, scale, enableName, enableFirework, disableButton);
	}

	private void _Setup(IslandBox islandBox, FriendListInfoModel info, bool myIsland, Vector2 scale, bool enableName, bool enableFirework, bool disableButton)
	{
		parentIslandBox = islandBox;
		this.info = info;
		this.myIsland = myIsland;
		if (enableName)
		{
			_SetNameText(info.friendDetail.name);
		}
		ShowName(enableName);
		islandScale.transform.localScale = new Vector3(scale.x, scale.y, 1f);
		if (enableFirework)
		{
			_SetFireworks(info.fireworks);
		}
		else
		{
			_SetFireworks(null);
		}
		shopIconManager.SetIcon(info.friendDetail.shopLv);
		button.GetComponent<BoxCollider>().enabled = !disableButton;
	}

	private void _SetShopIcon()
	{
		GameObject gameObject = Object.Instantiate(shopIconPrefab);
		shopIconManager = gameObject.GetComponent<ExtendShopIconManager>();
		shopIconManager.DissableButton();
		gameObject.transform.parent = shopIconParent;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
	}

	private void Awake()
	{
		_SetShopIcon();
	}
}
