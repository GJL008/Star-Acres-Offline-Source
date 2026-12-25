using System;
using DynamicAtlas;
using UnityEngine;

public class MerryGoroundHorse : MonoBehaviour
{
	[SerializeField]
	private string spritePrefix = string.Empty;

	[SerializeField]
	private AnimationCurve updownCurve;

	[SerializeField]
	private float height = 0.3f;

	[SerializeField]
	private float interval = 3f;

	[SerializeField]
	private float angle;

	[HideInInspector]
	public Vector3 PositionOffset = Vector3.zero;

	private MerryGoround merryGoround;

	private Transform anchor;

	private float time;

	private exSprite[] horseSprites;

	private int[] currentIndeies;

	public bool christmasFlag;

	private CharaTransform charaTransform = new CharaTransform();

	private CharaAnime charaAnime;

	private void Awake()
	{
		merryGoround = base.transform.parent.GetComponent<MerryGoround>();
		anchor = base.transform.Find("offset/anchor");
		float f = (0f - angle) * ((float)Math.PI / 180f);
		PositionOffset = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * merryGoround.houseMoveRadius;
		time = UnityEngine.Random.Range(0f, interval + interval);
		horseSprites = base.transform.Find("offset").GetComponentsInChildren<exSprite>(true);
		currentIndeies = new int[horseSprites.Length];
		for (int i = 0; i < currentIndeies.Length; i++)
		{
			currentIndeies[i] = int.MinValue;
		}
	}

	private void Start()
	{
		_UpdateUpDownMotion(true);
	}

	private void _UpdateUpDownMotion(bool force = false)
	{
		if (force || !(merryGoround.VelocityPersent <= 0f))
		{
			time = (time + Time.deltaTime * merryGoround.VelocityPersent) % (interval + interval);
			float num = Mathf.Clamp01(Mathf.PingPong(time, interval) / interval);
			float num2 = updownCurve[updownCurve.length - 1].time;
			anchor.localPosition = new Vector3(0f, updownCurve.Evaluate(num * num2) * height, 0f);
		}
	}

	private void _SetSprite(MerryGoround.RotateDef def)
	{
		string text = string.Format(spritePrefix + "horse{0:D2}_", def.spriteIndex);
		if (christmasFlag)
		{
			text = string.Format("christmas_horse{0:D2}_", def.spriteIndex);
		}
		Vector2 scale = horseSprites[0].scale;
		bool flag = def.turn ^ merryGoround.IsTurned();
		scale.x = (flag ? (0f - Mathf.Abs(scale.x)) : Mathf.Abs(scale.x));
		exAtlas atlas = horseSprites[0].atlas;
		for (int i = 0; i < horseSprites.Length; i++)
		{
			exSprite exSprite2 = horseSprites[i];
			string spriteName = text + exSprite2.name;
			int indexByName = atlas.GetIndexByName(spriteName);
			if (currentIndeies[i] != indexByName)
			{
				currentIndeies[i] = indexByName;
				if (indexByName < 0)
				{
					exSprite2.GetComponent<Renderer>().enabled = false;
					continue;
				}
				exSprite2.GetComponent<Renderer>().enabled = true;
				exSprite2.scale = scale;
				exSprite2.CancelLoad();
				SpriteUtility.SetSpriteFromName(exSprite2, spriteName);
				exSprite2.LoadDynamicSprite();
				DynamicSpriteManager.NotifyBlitComplete(exSprite2, spriteName);
			}
		}
	}

	public CharaAnime GetCharaAnime()
	{
		return charaAnime;
	}

	public CharaTransform GetCharaTransform()
	{
		return charaTransform;
	}

	public void UpdateTransform()
	{
		Vector3 horsePosition = merryGoround.GetHorsePosition(this);
		base.transform.localPosition = horsePosition;
		_UpdateUpDownMotion();
		MerryGoround.RotateDef rotateDef = merryGoround.GetRotateDef(merryGoround.Angle + angle);
		charaTransform.position = merryGoround.transform.localPosition + horsePosition + merryGoround.RevisionTurn(rotateDef.charaOffset) + anchor.localPosition;
		if (merryGoround.IsTurned())
		{
			charaTransform.direction = Character.FlipLR(rotateDef.charaDirection);
		}
		else
		{
			charaTransform.direction = rotateDef.charaDirection;
		}
		charaAnime = rotateDef.charaAnime;
		_SetSprite(rotateDef);
	}
}
