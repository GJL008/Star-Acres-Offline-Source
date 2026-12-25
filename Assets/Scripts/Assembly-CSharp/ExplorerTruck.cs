using UnityEngine;

public class ExplorerTruck : MonoBehaviour
{
	[SerializeField]
	public Vector3 targetPoint;

	[SerializeField]
	public Vector3 middlePoint;

	[SerializeField]
	public Vector3 charaOffset;

	[SerializeField]
	public Vector3 sandbagPoint;

	[SerializeField]
	public float truckSpeed;

	[SerializeField]
	public float charaMaxRotate;

	[SerializeField]
	public float charaRotateCoefficient;

	[SerializeField]
	public float roundTime;

	[SerializeField]
	public GameObject sandbag;

	public Vector3 startPoint;

	private Character chara;

	private Vector3 charaPoint;

	private Animation sandbagAnim;

	private exSpriteAnimation truckParentAnim;

	private exSprite truckBack;

	private exSprite truckFront;

	private exSprite truckWheel;

	private string defaultTruckBackName;

	private string defaultTruckFrontName;

	private string defaultTruckWheelName;

	public void Setup(Character chara, Vector3 pos)
	{
		this.chara = chara;
		charaPoint = pos;
		startPoint = base.transform.localPosition;
		sandbagAnim = sandbag.GetComponent<Animation>();
		truckParentAnim = base.transform.GetComponent<exSpriteAnimation>();
		truckBack = base.transform.GetComponent<exSprite>();
		truckFront = base.transform.Find("truck_front").GetComponent<exSprite>();
		truckWheel = base.transform.Find("truck_wheel").GetComponent<exSprite>();
		defaultTruckBackName = truckBack.textureName;
		defaultTruckFrontName = truckFront.textureName;
		defaultTruckWheelName = truckWheel.textureName;
	}

	public void ResetParam()
	{
		base.transform.localPosition = startPoint;
		chara = null;
		charaPoint = Vector3.zero;
		SpriteUtility.SetSpriteFromName(truckBack, defaultTruckBackName);
		SpriteUtility.SetSpriteFromName(truckFront, defaultTruckFrontName);
		SpriteUtility.SetSpriteFromName(truckWheel, defaultTruckWheelName);
	}

	public void PlayIntoCaveAnimation()
	{
		if (truckParentAnim != null)
		{
			truckParentAnim.Play(truckParentAnim.animations[0].name);
		}
		foreach (Transform item in base.transform)
		{
			exSpriteAnimation component = item.GetComponent<exSpriteAnimation>();
			if (component != null)
			{
				component.Play(component.animations[0].name);
			}
		}
	}

	public void PlayOutOfCaveAnimation()
	{
		if (truckParentAnim != null)
		{
			truckParentAnim.Play(truckParentAnim.animations[1].name);
		}
		foreach (Transform item in base.transform)
		{
			exSpriteAnimation component = item.GetComponent<exSpriteAnimation>();
			if (component != null)
			{
				component.Play(component.animations[1].name);
			}
		}
	}

	public void PlayThrowSandbagAnimation()
	{
		if (sandbagAnim.isPlaying)
		{
			sandbagAnim.Stop();
			sandbag.transform.localPosition = sandbagPoint;
		}
		sandbagAnim.Play(sandbag.name + "_animation");
	}

	public void ResetSandbag()
	{
		sandbagAnim.Stop();
		sandbag.transform.localPosition = sandbagPoint;
	}

	public void SetActiveSandbag(bool active)
	{
		if (active)
		{
			ResetSandbag();
		}
		sandbag.SetActive(active);
	}

	public bool IsSandbagAnimation()
	{
		return sandbagAnim.isPlaying;
	}
}
