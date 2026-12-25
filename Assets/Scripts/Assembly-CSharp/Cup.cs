using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class Cup : MonoBehaviour
{
	public class CharaInfo
	{
		public Vector3 position;

		public CharaAnime anime;
	}

	public float firstAngle;

	public exSprite[] sprites;

	private Vector3 offset;

	private Transform[] slideObjects;

	private Vector3[] slideObjectPositions;

	private int sitBits;

	private int allSitBits;

	private float sitAngleOffset;

	private float sitAngleInc;

	private static List<int> tmp = new List<int>();

	private Vector2[] defaultScales;

	private CoffeeCup coffeecup;

	private HashSet<CoffeeCup.RoutineParam> counter = new HashSet<CoffeeCup.RoutineParam>();

	private CoffeeCup.ImageDef beforeDef;

	private Quaternion rotate = Quaternion.identity;

	private float cupAngle;

	[SerializeField]
	public float velocity = 60f;

	public int Limits { get; private set; }

	public bool Full
	{
		get
		{
			return sitBits == allSitBits;
		}
	}

	public bool Empty
	{
		get
		{
			return sitBits == 0;
		}
	}

	public bool HandshakeEnable { get; private set; }

	public bool Assign(CoffeeCup.RoutineParam param)
	{
		if (Full)
		{
			return false;
		}
		param.cup = this;
		tmp.Clear();
		for (int i = 0; i < Limits; i++)
		{
			if ((sitBits & (1 << i)) == 0)
			{
				tmp.Add(i);
			}
		}
		int num = tmp.RandomElement();
		sitBits |= 1 << num;
		param.sitIndex = num;
		param.sitAngleOffset = (sitAngleOffset + sitAngleInc * (float)num) % 360f;
		return true;
	}

	public void Release(CoffeeCup.RoutineParam param)
	{
		sitBits &= ~(1 << param.sitIndex);
	}

	public void ResetSitParam()
	{
		Limits = Random.Range(1, 5);
		sitBits = 0;
		allSitBits = (1 << Limits) - 1;
		sitAngleOffset = Random.Range(0, 360);
		velocity = coffeecup.CupVelocity.RandomElement() * (float)Util.SelectRandom<int>(1, -1);
		HandshakeEnable = Mathf.Abs(velocity) <= 30f && Util.Percent(coffeecup.handShakePersent1);
		if (Util.Percent(50))
		{
			sitAngleInc = Mathf.Min(90f, 360 / Limits);
		}
		else
		{
			sitAngleInc = 360 / Limits;
		}
	}

	private void Awake()
	{
		defaultScales = sprites.Select((exSprite sprite) => sprite.scale).ToArray();
		coffeecup = base.transform.parent.parent.GetComponent<CoffeeCup>();
		offset = Quaternion.AngleAxis(firstAngle, Vector3.up) * new Vector3(coffeecup.cupMoveRadius, 0f, 0f);
		List<Transform> list = new List<Transform>();
		list.Add(base.transform.Find("back"));
		list.Add(base.transform.Find("back2"));
		list.Add(base.transform.Find("front"));
		list.Add(base.transform.Find("front2"));
		list.Add(base.transform.Find("star"));
		list.Add(base.transform.Find("stand"));
		slideObjects = list.ToArray();
		slideObjectPositions = slideObjects.Select((Transform trans) => trans.localPosition).ToArray();
	}

	private void _Slide(bool enable)
	{
		Vector3 b = ((!enable) ? Vector3.one : new Vector3(1f, 1f, 0.2f));
		for (int i = 0; i < slideObjects.Length; i++)
		{
			slideObjects[i].localPosition = Vector3.Scale(slideObjectPositions[i], b);
		}
	}

	public void StartWork()
	{
		_Slide(false);
		if (sitBits == 0)
		{
			velocity = 30f;
		}
	}

	public void StopWork()
	{
		if (counter.Count == 0)
		{
			_Slide(true);
		}
	}

	public void Enter(CoffeeCup.RoutineParam param)
	{
		if (counter.Add(param) && counter.Count <= 1)
		{
			_Slide(false);
		}
	}

	public void Leave(CoffeeCup.RoutineParam param)
	{
		if (counter.Remove(param) && counter.Count == 0)
		{
			_Slide(true);
		}
	}

	private void Start()
	{
		_SetImage(0f);
		_Slide(true);
	}

	private CoffeeCup.ImageDef _GetImageDef(float angle)
	{
		int num = 0;
		CoffeeCup.ImageDef[] defs = coffeecup.defs;
		if (angle < defs[0].angle)
		{
			num = num;
		}
		else if (defs[defs.Length - 1].angle < angle)
		{
			num = defs.Length - 1;
		}
		else
		{
			for (int i = 1; i < defs.Length; i++)
			{
				float angle2 = defs[i - 1].angle;
				float angle3 = defs[i].angle;
				if (!(angle < angle2) && !(angle3 < angle))
				{
					num = ((!(angle2 + angle3 < angle + angle)) ? (i - 1) : i);
					break;
				}
			}
		}
		return defs[num];
	}

	public Vector3 GetCupCenter()
	{
		return base.transform.localPosition + coffeecup.cupCenterOffset + coffeecup.transform.localPosition;
	}

	public CharaInfo GetCharaInfo(CoffeeCup.RoutineParam param)
	{
		CharaInfo charaInfo = new CharaInfo();
		float angle = (cupAngle + param.sitAngleOffset) % 360f;
		CoffeeCup.ImageDef imageDef = _GetImageDef(angle);
		Quaternion quaternion = coffeecup.eyeRotate * Quaternion.AngleAxis(angle, Vector3.up);
		Vector3 position = Vector3.Scale(quaternion * coffeecup.charaSitOffset, coffeecup.charaPositionScale) + base.transform.localPosition + coffeecup.charaPositonOffset + coffeecup.transform.localPosition + imageDef.charaOffset;
		charaInfo.anime = imageDef.charaAnime;
		charaInfo.position = position;
		return charaInfo;
	}

	public Vector3 GetSitPoint(CoffeeCup.RoutineParam param)
	{
		Vector3 vector = rotate * offset;
		Quaternion quaternion = coffeecup.eyeRotate * Quaternion.AngleAxis((cupAngle + param.sitAngleOffset) % 360f, Vector3.up);
		Vector3 vector2 = quaternion * coffeecup.charaSitOffset;
		return Vector3.Scale(vector2 + vector, coffeecup.cupPositionScale) + coffeecup.rotateCenter;
	}

	public void UpdateTransform(float angle)
	{
		rotate = coffeecup.eyeRotate * Quaternion.AngleAxis(angle, Vector3.up);
		base.transform.localPosition = Vector3.Scale(rotate * offset, coffeecup.cupPositionScale) + coffeecup.rotateCenter + coffeecup.cupOffset;
		_SetImage(cupAngle);
	}

	private void Update()
	{
		cupAngle += Time.deltaTime * velocity * coffeecup.VelocityPersent;
		cupAngle = (cupAngle + 360f) % 360f;
	}

	private void _SetImage(float angle)
	{
		CoffeeCup.ImageDef imageDef = _GetImageDef(angle);
		if (beforeDef == imageDef)
		{
			return;
		}
		beforeDef = imageDef;
		Vector2 a = ((!imageDef.turned) ? new Vector2(1f, 1f) : new Vector2(-1f, 1f));
		for (int i = 0; i < sprites.Length; i++)
		{
			exSprite exSprite2 = sprites[i];
			if (string.IsNullOrEmpty(imageDef.imageName[i]))
			{
				exSprite2.GetComponent<Renderer>().enabled = false;
				continue;
			}
			exSprite2.GetComponent<Renderer>().enabled = true;
			exSprite2.scale = Vector2.Scale(a, defaultScales[i]);
			exSprite2.transform.localPosition = imageDef.position[i];
			exSprite2.CancelLoad();
			SpriteUtility.SetSpriteFromName(exSprite2, imageDef.imageName[i]);
			exSprite2.LoadDynamicSprite();
			DynamicSpriteManager.NotifyBlitComplete(exSprite2);
		}
	}
}
