using UnityEngine;

public class SkiLift : MonoBehaviour
{
	public int liftPointNum;

	public float deltaTime;

	public bool busy = true;

	public bool arrive;

	public exSprite bar;

	public exSprite thisSpirte;

	public exSprite hockSprite;

	public Vector3 direction = Vector3.zero;

	private void Awake()
	{
	}

	public void ChengeTexture()
	{
		if (hockSprite == null)
		{
			hockSprite = base.transform.Find("Hock").GetComponent<exSprite>();
		}
		switch (liftPointNum)
		{
		case 0:
		case 1:
		case 15:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack05");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront01");
			break;
		case 2:
		case 3:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack04");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront04");
			break;
		case 4:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack03");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront03");
			break;
		case 5:
		case 6:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack02");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront02");
			break;
		case 7:
		case 8:
		case 9:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack01");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront01");
			break;
		case 10:
		case 11:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack08");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront08");
			break;
		case 12:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack07");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront07");
			break;
		case 13:
		case 14:
			SpriteUtility.SetSpriteFromName2(thisSpirte, "ski_liftBack06");
			SpriteUtility.SetSpriteFromName2(hockSprite, "ski_liftFront06");
			break;
		}
	}
}
