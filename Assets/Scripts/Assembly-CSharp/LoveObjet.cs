using DynamicAtlas;
using UnityEngine;

public class LoveObjet : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 sitPoint;

		public Vector3 offsetPoint;

		public Vector3 maskOffset;

		public float sitTime;

		public float sitStartTiming;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;
	}

	private const string defaultTexture = "Item1533";

	private const string turnedTexture = "LOVEOBJET_L";

	private const string defaultMaskTexture = "LOVEOBJET_R_mask";

	private const string turnedMaskTexture = "LOVEOBJET_L_mask";

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] jumpPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private Vector3[] offsetPoints;

	[SerializeField]
	private Vector3 maskOffset;

	[SerializeField]
	private Vector3 defaultMaskOffset;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_LoveObjet;

	[SerializeField]
	private float sitTime = 0.8f;

	[SerializeField]
	private float sitStartTimiing = 0.7f;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private float minSleepTime = 10f;

	[SerializeField]
	private float maxSleepTime = 15f;

	[SerializeField]
	private Vector2 textureScale = new Vector3(0.032f, 0.032f);

	[SerializeField]
	private GameObject mask;

	private exAtlas atlas;

	private exSprite loveObjetSprite;

	private exSprite maskObjectSprite;

	public override Vector3[] GetEntryPoints()
	{
		return entryPoints;
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		loveObjetSprite = base.transform.GetComponent<exSprite>();
		maskObjectSprite = mask.transform.GetComponent<exSprite>();
		atlas = loveObjetSprite.atlas;
		used = 0;
	}

	protected override void Update()
	{
		base.Update();
		loveObjetSprite.scale = textureScale;
		maskObjectSprite.scale = textureScale;
		if (objManager.TurnFlag)
		{
			loveObjetSprite.SetSprite(atlas, atlas.GetIndexByName("LOVEOBJET_L"), true);
			maskObjectSprite.SetSprite(atlas, atlas.GetIndexByName("LOVEOBJET_L_mask"), true);
			mask.transform.localPosition = maskOffset;
		}
		else
		{
			loveObjetSprite.SetSprite(atlas, atlas.GetIndexByName("Item1533"), true);
			maskObjectSprite.SetSprite(atlas, atlas.GetIndexByName("LOVEOBJET_R_mask"), true);
			mask.transform.localPosition = defaultMaskOffset;
		}
		loveObjetSprite.LoadDynamicSprite();
		maskObjectSprite.LoadDynamicSprite();
		if (loveObjetSprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(loveObjetSprite);
		}
		if (maskObjectSprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(maskObjectSprite);
		}
	}

	public void Finish(int useMask)
	{
		used &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			int num = 1 << i;
			if ((used & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.sitStartTiming = sitStartTimiing;
				routineParam.jumpPoint = jumpPoints[i];
				routineParam.sitTime = sitTime;
				routineParam.sitPoint = sitPoints[i];
				routineParam.offsetPoint = offsetPoints[i];
				routineParam.maskOffset = maskOffset;
				routineParam.useMask = num;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				used |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
