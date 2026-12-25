using System;
using System.Linq;
using UnityEngine;

public class Fish : MonoBehaviour
{
	[Serializable]
	public class AnchorDef
	{
		public ItemList item;

		public Vector2 anchor = new Vector2(0.5f, 0f);

		public float rotate = 270f;
	}

	private FishMover2 mover2;

	private FishMover7 fightMover;

	private FishMover5 mover5;

	private LookToFront lookToFront;

	public FishListParam.InnerClass m_FishInfo;

	public float m_Size;

	public int m_MissCount;

	[SerializeField]
	private exSprite body;

	[SerializeField]
	public FishShadow shadow;

	[SerializeField]
	private FishJump jump;

	[SerializeField]
	private FishShake shake;

	[SerializeField]
	private float defaultSize;

	[SerializeField]
	private GameObject ripple;

	public Character Cat;

	private FishingPoint point;

	private bool escape;

	private bool escapeAfterDestroy;

	[SerializeField]
	private float escapeFadeTime = 1f;

	[SerializeField]
	private float escapeSpeed = 5f;

	[SerializeField]
	private AnchorDef defaultAnchor = new AnchorDef
	{
		anchor = new Vector2(0.5f, 0f),
		rotate = 270f
	};

	[SerializeField]
	private AnchorDef[] anchorDefines;

	public bool IsEscaping
	{
		get
		{
			return escape;
		}
	}

	public void Hide()
	{
		body.enabled = false;
		shadow.enabled = false;
		ripple.SetActive(false);
	}

	private void Awake()
	{
		mover2 = GetComponent<FishMover2>();
		fightMover = GetComponent<FishMover7>();
		mover5 = GetComponent<FishMover5>();
		lookToFront = GetComponent<LookToFront>();
	}

	private void Start()
	{
		FishHead.Create(this, shadow.HeadTransform.gameObject);
	}

	public void SetCenterToHead()
	{
		shadow.SetCenterToHead();
	}

	public void StopMove()
	{
		mover2.enabled = false;
		fightMover.enabled = false;
		mover5.enabled = false;
		iTween.Stop(base.gameObject);
	}

	public void Setup(FishingPoint point, FishListParam.InnerClass info, Transform parent, FishPath path)
	{
		this.point = point;
		m_FishInfo = info;
		if (parent != null)
		{
			base.transform.parent = parent;
		}
		shadow.Setup();
		m_Size = GetFishSize((float)(m_FishInfo.MaxSize + m_FishInfo.MinSize) / 2f, (float)(m_FishInfo.MaxSize - m_FishInfo.MinSize) / 2f);
		FishMover2 component = GetComponent<FishMover2>();
		component.Setup(path, m_FishInfo);
		lookToFront.enabled = false;
		mover5.SetParam(info);
		SetAnime(FishShadow.AnimeType.stay);
		_SetImageAlpha(0f);
		iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "onupdatetarget", base.gameObject, "onupdate", "_SetImageAlpha", "time", 1f));
		TextMeshHelper component2 = base.transform.Find("NamePlate").GetComponent<TextMeshHelper>();
		component2.SetText(GameString.GetString(m_FishInfo.Name.ToString()));
		if (DebugMenu.IsFishNamePlateEnabled)
		{
			component2.gameObject.SetActive(true);
		}
		else
		{
			component2.gameObject.SetActive(false);
		}
	}

	public void SetAnime(FishShadow.AnimeType type)
	{
		shadow.SetAnime(type);
	}

	public void Escape(Vector3 escapePoint, bool afterDestroy = false)
	{
		iTween.Stop(base.gameObject);
		escape = true;
		lookToFront.limitRotate = false;
		lookToFront.enabled = true;
		escapeAfterDestroy = afterDestroy;
		Vector3 position = base.transform.position;
		Vector3 vector = position - escapePoint;
		vector.z = 0f;
		vector.Normalize();
		vector = vector * escapeSpeed + position;
		iTween.MoveTo(base.gameObject, iTween.Hash("position", vector, "time", escapeFadeTime));
		iTween.ValueTo(base.gameObject, iTween.Hash("from", shadow.color.a, "to", 0f, "onupdatetarget", base.gameObject, "onupdate", "_SetImageAlpha", "oncomplete", "_OnCompleteEscape", "time", escapeFadeTime));
	}

	private void _OnCompleteEscape()
	{
		if (escapeAfterDestroy)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		base.gameObject.SetActive(false);
	}

	public void ResumeEscape()
	{
		if (escape)
		{
			base.gameObject.SetActive(true);
			iTween.Stop(base.gameObject);
			escape = false;
			mover2.enabled = true;
			fightMover.enabled = false;
			mover5.enabled = false;
			lookToFront.limitRotate = true;
			iTween.ValueTo(base.gameObject, iTween.Hash("from", shadow.color.a, "to", 1f, "onupdatetarget", base.gameObject, "onupdate", "_SetImageAlpha", "time", escapeFadeTime));
		}
	}

	private void _SetImageAlpha(float a)
	{
		shadow.color = new Color(1f, 1f, 1f, a);
	}

	private void _SetBody()
	{
		SpriteUtility.SetItemSprite(body, m_FishInfo.Name);
		AnchorDef anchorDef = defaultAnchor;
		AnchorDef[] array = anchorDefines;
		foreach (AnchorDef anchorDef2 in array)
		{
			if (anchorDef2.item == m_FishInfo.Name)
			{
				anchorDef = anchorDef2;
				break;
			}
		}
		body.offset = Vector2.Scale(Vector2.Scale(body.scale, new Vector2(body.width, body.height)), anchorDef.anchor);
		body.anchor = exPlane.Anchor.MidCenter;
		body.transform.localRotation = Quaternion.Euler(0f, 0f, anchorDef.rotate);
		body.transform.localScale = Vector3.one * ((float)m_FishInfo.ImageScale / 20f);
		body.gameObject.SetActive(true);
	}

	public void JumpToCat(Vector3 targetPosition, Action onFinishJump)
	{
		shadow.gameObject.SetActive(false);
		ripple.SetActive(false);
		_SetBody();
		mover2.enabled = false;
		fightMover.enabled = false;
		mover5.enabled = false;
		lookToFront.enabled = true;
		lookToFront.limitRotate = false;
		jump.Setup(targetPosition, onFinishJump);
	}

	public Transform GetFishImageTransform()
	{
		return body.transform;
	}

	public float GetJumpTime()
	{
		return jump.jumpTime;
	}

	public float GetJumpProgress()
	{
		return jump.JumpProgress;
	}

	public void StartShake()
	{
		shake.enabled = true;
	}

	public void ApproachFloat(bool enter, Float fishingFloat = null, FishingPoint fishingPoint = null)
	{
		mover5.ApproachFloat(enter, fishingFloat, fishingPoint);
	}

	public void Behave(FishingCircleController circle, FishingRod rod)
	{
		ripple.gameObject.SetActive(true);
		fightMover.Setup(point, circle, m_FishInfo.FightTypes, Cat, rod);
		mover2.enabled = false;
		fightMover.enabled = true;
		mover5.enabled = false;
	}

	public Transform GetHeadTransform()
	{
		return shadow.HeadTransform;
	}

	public Transform GetFishingLinePoint()
	{
		return shadow.FishingLinePoint;
	}

	public ItemList GetItemList()
	{
		ItemList name = m_FishInfo.Name;
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == name);
		return innerClass.ObjectName;
	}

	public void CollideBlock()
	{
		if (fightMover.enabled)
		{
			fightMover.CollideBlock();
		}
	}

	public int GetFishSize(float def, float rnd)
	{
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		float num = Mathf.Sqrt(-2f * Mathf.Log(value)) * Mathf.Sin((float)Math.PI * 2f * value2);
		int num2 = (int)(def + rnd * num / 3f);
		if ((float)num2 > def + rnd)
		{
			return (int)(def + rnd);
		}
		if ((float)num2 < def - rnd)
		{
			return (int)(def - rnd);
		}
		return num2;
	}
}
