using UnityEngine;

public class FishingRod : MonoBehaviour
{
	public enum MODE
	{
		SyncTransform = 0,
		Fixed = 1,
		SyncLineLength = 2,
		SyncObjectAnimation = 3
	}

	public FishingRodParam.Param param;

	private RodAnimeSprite rodAnimeSprite;

	private Vector3 topPointOffset;

	private Character chara;

	public FishingLine Line;

	[SerializeField]
	private Vector3 offset = new Vector3(0f, -0.7f, 0f);

	private float beforePositionX;

	[SerializeField]
	private float param1 = 1f;

	public MODE Mode;

	public float FixedBend;

	[SerializeField]
	public float BaseBendSyncLineLength;

	[SerializeField]
	public float MaxBendSyncLineLength;

	[SerializeField]
	public float MinLineLength;

	[SerializeField]
	public float MaxLineLength;

	public void Start()
	{
		ItemList itemNameByName = GameController.GetItemNameByName(base.name);
		param = FishingController.GetRodParam(itemNameByName);
	}

	public Transform GetTopPointTransform()
	{
		return rodAnimeSprite.GetTopPointTransform();
	}

	public void Setup(Character chara)
	{
		this.chara = chara;
		base.transform.parent = chara.transform.Find("FishingRod");
		base.transform.localRotation = Quaternion.identity;
		base.transform.localPosition = offset;
		rodAnimeSprite = GetComponent<RodAnimeSprite>();
		topPointOffset = rodAnimeSprite.GetTopPointTransform().position - base.transform.position;
		chara.OnAfterExecuteRoutine += Sync;
	}

	public float GetBend()
	{
		return rodAnimeSprite.GetBend();
	}

	private void OnDestroy()
	{
		if (chara != null)
		{
			chara.OnAfterExecuteRoutine -= Sync;
		}
	}

	private void Sync()
	{
		float x = base.transform.parent.TransformPoint(topPointOffset).x;
		switch (Mode)
		{
		case MODE.Fixed:
			rodAnimeSprite.SetBend(FixedBend);
			break;
		case MODE.SyncTransform:
			if (beforePositionX != x)
			{
				rodAnimeSprite.SetBend((x - beforePositionX) * param1);
			}
			break;
		case MODE.SyncLineLength:
			if (Line != null)
			{
				float length2D = Line.GetLength2D();
				length2D = Mathf.Clamp(length2D, MinLineLength, MaxLineLength);
				rodAnimeSprite.SetBend(Mathf.Lerp(0f, MaxBendSyncLineLength, (length2D - MinLineLength) / (MaxLineLength - MinLineLength)) + BaseBendSyncLineLength);
			}
			break;
		case MODE.SyncObjectAnimation:
		{
			ObjectAnimation component = base.transform.parent.GetComponent<ObjectAnimation>();
			if (component != null)
			{
				rodAnimeSprite.SetBend(component.value);
			}
			break;
		}
		}
		beforePositionX = x;
	}
}
