using System.Collections.Generic;
using UnityEngine;

public class AccessoryMannequin : MonoBehaviour
{
	[SerializeField]
	private exSpriteBorder m_InStockButton;

	[SerializeField]
	private exSprite m_CoinIcon;

	[SerializeField]
	private TextMeshHelper m_CoinPrice;

	[SerializeField]
	private exSprite m_RubyIcon;

	[SerializeField]
	private TextMeshHelper m_RubyPrice;

	[SerializeField]
	private exSpriteBorder m_SoldOutButton;

	[SerializeField]
	private exSprite m_NewIcon;

	[SerializeField]
	private CharacterAccessoryManager m_SilhouetteCharacter;

	[SerializeField]
	private ButtonManager m_SilhouetteCharacterButton;

	[SerializeField]
	private Character m_NormalCharacter;

	[SerializeField]
	private CharacterAccessoryManager m_NormalCharacterAccessoryManager;

	[SerializeField]
	private ButtonManager m_NormalCharacterButton;

	[SerializeField]
	private CharacterAnimeManager m_NormalCharacterAnimeManager;

	[SerializeField]
	private exSprite m_SpotLight;

	[SerializeField]
	private GameObject m_Particle;

	[SerializeField]
	private GameObject m_SpecialPoseIcon;

	private static readonly Dictionary<int, Vector3> m_PricePosition = new Dictionary<int, Vector3>
	{
		{
			1,
			new Vector3(-15f, 0f, -1f)
		},
		{
			2,
			new Vector3(-30f, 0f, -1f)
		},
		{
			3,
			new Vector3(-50f, 0f, -1f)
		},
		{
			4,
			new Vector3(-60f, 0f, -1f)
		},
		{
			5,
			new Vector3(-70f, 0f, -1f)
		},
		{
			6,
			new Vector3(-85f, 0f, -1f)
		},
		{
			7,
			new Vector3(-100f, 0f, -1f)
		},
		{
			8,
			new Vector3(-100f, 0f, -1f)
		}
	};

	private static readonly Dictionary<int, int> m_PriceTagWidth = new Dictionary<int, int>
	{
		{ 1, 170 },
		{ 2, 170 },
		{ 3, 170 },
		{ 4, 200 },
		{ 5, 200 },
		{ 6, 220 },
		{ 7, 240 },
		{ 8, 240 }
	};

	public CharacterAccessoryManager SilhouetteCharacter
	{
		get
		{
			return m_SilhouetteCharacter;
		}
	}

	public ButtonManager SilhouetteCharacterButton
	{
		get
		{
			return m_SilhouetteCharacterButton;
		}
	}

	public Character NormalCharacter
	{
		get
		{
			return m_NormalCharacter;
		}
	}

	public CharacterAccessoryManager NormalCharacterAccessoryManager
	{
		get
		{
			return m_NormalCharacterAccessoryManager;
		}
	}

	public CharacterAnimeManager NormalCharacterAnimeManager
	{
		get
		{
			return m_NormalCharacterAnimeManager;
		}
	}

	public ButtonManager NormalCharacterButton
	{
		get
		{
			return m_NormalCharacterButton;
		}
	}

	public void SetCoinPrice(int price)
	{
		int length = price.ToString().Length;
		m_CoinPrice.text = price.ToString();
		m_RubyPrice.text = "0";
		m_InStockButton.width = GetPriceTagWidth(length);
		m_CoinIcon.gameObject.SetActive(true);
		m_CoinIcon.transform.localPosition = GetPriceIconPosition(length);
		m_RubyIcon.gameObject.SetActive(false);
		m_RubyIcon.transform.localPosition = GetPriceIconPosition(length);
	}

	public void SetRubyPrice(int price)
	{
		int length = price.ToString().Length;
		m_CoinPrice.text = "0";
		m_RubyPrice.text = price.ToString();
		m_InStockButton.width = GetPriceTagWidth(length);
		m_CoinIcon.gameObject.SetActive(false);
		m_CoinIcon.transform.localPosition = GetPriceIconPosition(length);
		m_RubyIcon.gameObject.SetActive(true);
		m_RubyIcon.transform.localPosition = GetPriceIconPosition(length);
	}

	public void ToInStock()
	{
		m_InStockButton.gameObject.SetActive(true);
		m_SoldOutButton.gameObject.SetActive(false);
	}

	public void ToSoldOut()
	{
		m_InStockButton.gameObject.SetActive(false);
		m_SoldOutButton.gameObject.SetActive(true);
	}

	public void ToHide()
	{
		m_InStockButton.gameObject.SetActive(false);
		m_SoldOutButton.gameObject.SetActive(false);
	}

	public void EnableRecommend()
	{
		m_SpotLight.gameObject.SetActive(true);
		m_Particle.gameObject.SetActive(true);
	}

	public void EnableParticle()
	{
		m_Particle.gameObject.SetActive(true);
	}

	public void DisableParticle()
	{
		m_Particle.gameObject.SetActive(false);
	}

	public void EnableSpecialPose()
	{
		m_SpecialPoseIcon.gameObject.SetActive(true);
	}

	public void DisableSpecialPose()
	{
		m_SpecialPoseIcon.gameObject.SetActive(false);
	}

	public void SyncAccessoryAnime()
	{
		m_NormalCharacterAnimeManager.SyncAccessoryAnime(true);
	}

	private Vector3 GetPriceIconPosition(int digit)
	{
		if (m_PricePosition.ContainsKey(digit))
		{
			return m_PricePosition[digit];
		}
		return new Vector3(999f, 999f, 999f);
	}

	private int GetPriceTagWidth(int digit)
	{
		if (m_PriceTagWidth.ContainsKey(digit))
		{
			return m_PriceTagWidth[digit];
		}
		return 0;
	}
}
