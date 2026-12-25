using System.Collections;
using UnityEngine;

public class FacilityCharaManager : MonoBehaviour
{
	public exSpriteAnimation m_ThisAnimation;

	public exSpriteAnimation m_Material_00;

	public exSpriteAnimation m_Material_01;

	public exSpriteAnimation m_Material_02;

	public exSpriteAnimation m_Material_03;

	public exSpriteAnimation m_Material_04;

	[SerializeField]
	private ProcessingFacilityManager m_ParentFalicity;

	[SerializeField]
	private exSprite m_ParentFacilitySprite;

	[SerializeField]
	private ObjectManager m_ObjectManager;

	private void Start()
	{
	}

	private void Update()
	{
		_AsyncAnimation();
		if (m_ParentFacilitySprite != null && m_ObjectManager != null && m_ObjectManager.m_ObjectAllSprite != null && !m_ObjectManager.m_ObjectAllSprite.Contains(m_ParentFacilitySprite))
		{
			m_ObjectManager.m_ObjectAllSprite.Add(m_ParentFacilitySprite);
		}
	}

	public void PlayAnimation(int facilityId)
	{
		switch (facilityId)
		{
		case 0:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("facility00body");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("facility00hand");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("facility00spatula");
			}
			break;
		case 1:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("bekary");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bekaryPeel");
			}
			break;
		case 2:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("facility00body");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("facility00hand");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("facility00spatula");
			}
			break;
		case 3:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("flyerStart");
				StartCoroutine(PlaySecondAnimation(facilityId));
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("flyerNetStart");
			}
			break;
		case 4:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("smoked");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("smokedFan");
			}
			break;
		case 5:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("grill");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("spatula");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("grillhand");
			}
			break;
		case 6:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("mixer");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("mixerFoot");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("mixerPedal");
			}
			break;
		case 7:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("stewpan");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("wood");
			}
			break;
		case 8:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("iceStart");
				StartCoroutine(PlaySecondAnimation(facilityId));
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bowlStart");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("icehandStart");
			}
			break;
		case 9:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("cookingbase");
			}
			if (m_Material_00 != null)
			{
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("hand_right");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("knife");
			}
			if (m_Material_03 != null)
			{
			}
			if (!(m_Material_04 != null))
			{
			}
			break;
		case 10:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("iceStart");
				StartCoroutine(PlaySecondAnimation(facilityId));
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bowlStart");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("icehandStart");
			}
			break;
		case 11:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("tofu_main");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bar");
			}
			break;
		case 12:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("destroy_steamer");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("kuwa_steamer");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("firewood_back");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("firewood_flont");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("firewood_scum");
			}
			break;
		case 13:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("humMain");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("hb");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("te");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("hr");
			}
			break;
		case 14:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("pancake");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("kaiten");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("pancakete");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("pancake_hera");
			}
			break;
		case 15:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("smoothie");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("smoothie_left");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("smoothie_right");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("smoothieAnime");
			}
			break;
		case 16:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("lure");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("blush");
			}
			break;
		case 17:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("nyan");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("left");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("right");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("men");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("pan");
			}
			break;
		case 18:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("bbqbase");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bbqbq");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("bbqme");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("bbqte");
			}
			break;
		case 19:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("sushi");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("tel");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("ter");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("net");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("sya");
			}
			break;
		case 20:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("sandwich");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("sandwich_cheeseBunch");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("sandwich_cheese");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("sandwich_handBack");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("sandwich_handFront");
			}
			break;
		case 21:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("oden");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("oden_chikuwa");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("oden_chopsticks");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("odenHandBackMask");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("odenHandFront");
			}
			if (m_Material_04 != null)
			{
				m_Material_04.Play("oden_eyes");
			}
			break;
		case 22:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("ChoclateFondueBody");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("ChoclateFondueHandBackMask");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("ChoclateFondueLegFront");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("ChocolateaFondueFork");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("ChocolateaFondueHandFront");
			}
			break;
		case 23:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("floristMain");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("floristFlower");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("floristArmFront");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("floristArmBack");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("floristLegFront");
			}
			break;
		case 24:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("nyan");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("left");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("right");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("plane");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("chip");
			}
			break;
		case 25:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("cookingbase");
			}
			if (m_Material_00 != null)
			{
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("jewelry_hand_right");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("jewelry_hammer");
			}
			break;
		case 26:
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("Ryoutei");
			}
			if (m_Material_00 != null)
			{
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("RyouteiSaucer");
			}
			if (m_Material_02 != null)
			{
				m_Material_02.Play("RyouteHand");
			}
			if (m_Material_03 != null)
			{
				m_Material_03.Play("RyouteiSalt");
			}
			if (m_Material_04 != null)
			{
				m_Material_04.Play("RyouteiArm");
			}
			break;
		default:
			Debug.LogError("!!! FacilityCharaManager. Not Set Animation !!!");
			break;
		}
	}

	public IEnumerator PlaySecondAnimation(int facilityId)
	{
		switch (facilityId)
		{
		default:
			yield break;
		case 3:
			while (m_ThisAnimation.IsPlaying("flyerStart"))
			{
				yield return null;
			}
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("flyer");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("flyerNet");
			}
			yield break;
		case 8:
			while (m_ThisAnimation.IsPlaying("iceStart"))
			{
				yield return null;
			}
			if (m_ThisAnimation != null)
			{
				m_ThisAnimation.Play("ice");
			}
			if (m_Material_00 != null)
			{
				m_Material_00.Play("bowl");
			}
			if (m_Material_01 != null)
			{
				m_Material_01.Play("icehand");
			}
			yield break;
		case 10:
			break;
		}
		while (m_ThisAnimation.IsPlaying("iceStart"))
		{
			yield return null;
		}
		if (m_ThisAnimation != null)
		{
			m_ThisAnimation.Play("ice");
		}
		if (m_Material_00 != null)
		{
			m_Material_00.Play("bowl");
		}
		if (m_Material_01 != null)
		{
			m_Material_01.Play("icehand");
		}
	}

	public void AllMaterialActiveOnOff(bool flag)
	{
		if (m_Material_00 != null)
		{
			m_Material_00.gameObject.SetActive(flag);
		}
		if (m_Material_01 != null)
		{
			m_Material_01.gameObject.SetActive(flag);
		}
		if (m_Material_02 != null)
		{
			m_Material_02.gameObject.SetActive(flag);
		}
		if (m_Material_03 != null)
		{
			m_Material_03.gameObject.SetActive(flag);
		}
		if (m_Material_04 != null)
		{
			m_Material_04.gameObject.SetActive(flag);
		}
	}

	public void _AsyncAnimation()
	{
		if (m_ThisAnimation == null || !m_ThisAnimation.gameObject.activeSelf || m_ThisAnimation.GetCurrentAnimation() == null)
		{
			return;
		}
		exSpriteAnimation[] array = new exSpriteAnimation[5] { m_Material_00, m_Material_01, m_Material_02, m_Material_03, m_Material_04 };
		float time = m_ThisAnimation.GetCurrentAnimation().time;
		exSpriteAnimation[] array2 = array;
		foreach (exSpriteAnimation exSpriteAnimation2 in array2)
		{
			if (exSpriteAnimation2 != null && exSpriteAnimation2.gameObject.activeSelf && exSpriteAnimation2.GetCurrentAnimation() != null)
			{
				exSpriteAnimation2.GetCurrentAnimation().time = time;
			}
		}
	}

	public ProcessingFacilityManager GetParentFacility()
	{
		return m_ParentFalicity;
	}
}
