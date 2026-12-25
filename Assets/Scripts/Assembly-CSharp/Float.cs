using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Float : MonoBehaviour
{
	private enum Mode
	{
		Throwing = 0,
		Float = 1,
		Catchup = 2
	}

	[Serializable]
	public class FloatImage
	{
		public ItemList rod = ItemList.NONE;

		public Vector2 scale = new Vector2(0.01f, 0.01f);
	}

	public enum WaterType
	{
		type_1 = 0,
		type_2 = 1
	}

	[SerializeField]
	private GameObject littleRipple;

	private GameObject image;

	private GameObject water;

	private FishingPoint fishingPoint;

	private Mode mode = Mode.Float;

	[SerializeField]
	private float throwSpeed;

	private Bezier2 throwPath;

	private float throwTime;

	private float throwTimeCounter;

	private Vector3 beforePosition;

	private Action onLanding;

	[SerializeField]
	private Vector3 scale = Vector3.one;

	private Vector3 inverseScale = Vector3.one;

	[SerializeField]
	private Vector3 middleOffset;

	private FishingRod fishingRod;

	[SerializeField]
	private Vector3 gravity = new Vector3(0f, -2f, 0f);

	[SerializeField]
	private float firstPower = 20f;

	private Vector3 catchForce;

	private HashSet<Fish> approachFish = new HashSet<Fish>();

	[SerializeField]
	public FloatImage[] floatList;

	public exAtlas floatAtlas;

	private void Awake()
	{
		image = base.transform.Find("image").gameObject;
		water = base.transform.Find("water").gameObject;
	}

	public void CreateRipple()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(littleRipple);
		gameObject.transform.parent = base.transform.parent;
		gameObject.transform.position = base.transform.position + new Vector3(0f, 0f, -1f);
	}

	public void Feint()
	{
		image.GetComponent<Animation>().Play("UkiFeintAnimation");
		CreateRipple();
	}

	public void Reset(FishingPoint point)
	{
		fishingPoint = point;
		base.gameObject.SetActive(true);
		mode = Mode.Float;
		SetFloatImage();
	}

	public void Throw(Vector3 begin, Vector3 end, Action onLanding)
	{
		inverseScale.x = 1f / scale.x;
		inverseScale.y = 1f / scale.y;
		inverseScale.z = 1f / scale.z;
		this.onLanding = onLanding;
		Vector3 a = begin - end;
		a = Vector3.Scale(a, middleOffset) + end;
		throwPath = new Bezier2(Vector3.Scale(begin, scale), Vector3.Scale(a, scale), Vector3.Scale(end, scale));
		mode = Mode.Throwing;
		throwTimeCounter = 0f;
		throwTime = throwPath.GetLength() / throwSpeed;
		beforePosition = begin + begin - a;
		if (GetComponent<Collider>() != null)
		{
			GetComponent<Collider>().enabled = false;
		}
		base.transform.position = begin;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishCast);
	}

	public void Catchup(FishingRod fishingRod)
	{
		mode = Mode.Catchup;
		this.fishingRod = fishingRod;
		CreateRipple();
		catchForce = ((Vector2)(fishingRod.GetTopPointTransform().position - base.transform.position)).normalized * firstPower;
		SetFloatWater(false);
	}

	private void Update()
	{
		switch (mode)
		{
		case Mode.Float:
			break;
		case Mode.Catchup:
		{
			float deltaTime = Time.deltaTime;
			Vector3 position = base.transform.position;
			Vector3 position2 = fishingRod.GetTopPointTransform().position;
			Vector3 vector3 = position + catchForce * deltaTime;
			catchForce += gravity * deltaTime;
			Vector2 vector4 = vector3 - position2;
			base.transform.position = vector3;
			base.transform.localRotation = ((!(Vector2.Dot(vector4, Vector2.up) > 0.99f)) ? Quaternion.FromToRotation(Vector2.up, vector4) : Quaternion.identity);
			break;
		}
		case Mode.Throwing:
		{
			throwTimeCounter += Time.deltaTime;
			float num = Mathf.Clamp01(throwTimeCounter / throwTime);
			Vector3 vector = Vector3.Scale(throwPath.GetPointAtTime(num), inverseScale);
			base.transform.position = vector;
			if (num >= 1f)
			{
				mode = Mode.Float;
				base.transform.localRotation = Quaternion.identity;
				if (GetComponent<Collider>() != null)
				{
					GetComponent<Collider>().enabled = true;
				}
				if (onLanding != null)
				{
					Action action = onLanding;
					onLanding = null;
					action();
				}
				SetFloatWater(true);
			}
			else
			{
				Vector2 vector2 = vector - beforePosition;
				vector2.Normalize();
				base.transform.localRotation = ((!(Vector2.Dot(vector2, Vector2.up) > 0.99f)) ? Quaternion.FromToRotation(Vector2.up, vector2) : Quaternion.identity);
			}
			beforePosition = vector;
			break;
		}
		}
	}

	public void Hit()
	{
		base.gameObject.SetActive(false);
		ClearApproachFish();
		CreateRipple();
	}

	public void ClearApproachFish()
	{
		foreach (Fish item in approachFish)
		{
			if (item != null)
			{
				item.ApproachFloat(false);
			}
		}
		approachFish.Clear();
	}

	private Fish _TryGetFish(Collider collider)
	{
		FishHead component = collider.GetComponent<FishHead>();
		if (component == null)
		{
			return null;
		}
		return component.fish.IsEscaping ? null : component.fish;
	}

	private void OnTriggerEnter(Collider collider)
	{
		Fish fish = _TryGetFish(collider);
		if (fish != null && !fish.IsEscaping)
		{
			fish.ApproachFloat(true, this, fishingPoint);
			approachFish.Add(fish);
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		Fish fish = _TryGetFish(collider);
		if (fish != null)
		{
			fish.ApproachFloat(false);
			approachFish.Remove(fish);
		}
	}

	private void SetFloatImage()
	{
		ItemList item = FishingController.GetEquipRod();
		exSprite component = image.GetComponent<exSprite>();
		exSprite component2 = water.GetComponent<exSprite>();
		FloatImage floatImage = floatList.SingleOrDefault((FloatImage c) => c.rod == item);
		if (floatImage.rod != ItemList.NONE)
		{
			FishingRodParam.Param rodParam = FishingController.GetRodParam(item);
			SpriteUtility.SpriteInfo spriteInfo = SpriteUtility.SearchAtlas(rodParam.FloatImageKey);
			if (spriteInfo != null)
			{
				floatAtlas = spriteInfo.atlas;
			}
			component.scale = floatImage.scale;
			component2.scale = floatImage.scale;
			component.SetSprite(floatAtlas, floatAtlas.GetIndexByName(rodParam.FloatImageKey));
			component2.SetSprite(floatAtlas, floatAtlas.GetIndexByName(rodParam.WaterImageKey));
			water.SetActive(false);
		}
	}

	private void SetFloatWater(bool flag)
	{
		ItemList item = FishingController.GetEquipRod();
		FloatImage floatImage = floatList.SingleOrDefault((FloatImage c) => c.rod == item);
		if (floatImage.rod != ItemList.NONE)
		{
			water.SetActive(flag);
		}
	}
}
