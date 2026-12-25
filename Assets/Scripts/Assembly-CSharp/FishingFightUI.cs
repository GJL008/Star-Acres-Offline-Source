using UnityEngine;

public class FishingFightUI : MonoBehaviour
{
	public static FishingFightUI _sInstance;

	public Material[] m_usedMaterial;

	[SerializeField]
	private GameObject closeButton;

	private float m_AllAttackPointBefore = 1f;

	private float m_AllAttackPointAfter = 1f;

	private float m_AttackPointBase = 0.05f;

	private float m_AttackTimer;

	private exSpriteBorder m_FishGauge;

	[SerializeField]
	private TextMeshHelper levelText;

	[SerializeField]
	private TextMeshHelper expText;

	[SerializeField]
	private TextMeshHelper rankText;

	[SerializeField]
	private exSpriteBorder meterSprite;

	public static FishingFightUI sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				_sInstance = UnityEngine.Object.FindFirstObjectByType<FishingFightUI>(FindObjectsInactive.Include);
			}
			return _sInstance;
		}
	}

	private void Awake()
	{
		m_FishGauge = base.transform.Find("FishGauge/MeterInner").GetComponent<exSpriteBorder>();
	}

	private void Start()
	{
	}

	private void Update()
	{
		_SetEnableCloseButton();
	}

	private void _SetEnableCloseButton()
	{
		bool flag = FishingPoint.IsEnabledQuitButton();
		if (closeButton.activeSelf ^ flag)
		{
			closeButton.SetActive(flag);
		}
	}

	public void OpenUI()
	{
		SetUpUI();
		_LoadTexture();
		base.gameObject.SetActive(true);
		base.transform.Find("FishingExp").gameObject.SetActive(true);
		base.transform.Find("FishGauge").gameObject.SetActive(false);
	}

	public void CloseUI()
	{
		if (base.gameObject.activeSelf)
		{
			_UnloadTexture();
			base.gameObject.SetActive(false);
		}
	}

	public void OpenFightGauge()
	{
		base.transform.Find("FishGauge").gameObject.SetActive(true);
		m_FishGauge.color = Color.yellow;
		Transform transform = base.transform.Find("FishGauge/CatIcon");
		if (!(transform != null))
		{
			return;
		}
		foreach (Transform item in base.transform.Find("FishGauge/CatIcon"))
		{
			Object.Destroy(item.gameObject);
		}
	}

	public void CloseFightGauge()
	{
		Transform transform = base.transform.Find("FishGauge/CatIcon");
		if (transform != null)
		{
			foreach (Transform item in base.transform.Find("FishGauge/CatIcon"))
			{
				Object.Destroy(item.gameObject);
			}
		}
		base.transform.Find("FishGauge").gameObject.SetActive(false);
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			FishingPoint.Quit();
			break;
		}
	}

	public void SetUpUI()
	{
		int level = FishingController.GetLevel();
		int exp = FishingController.GetExp();
		int exp2 = FishingController.GetFishingLevelParam(level).Exp;
		string rank = FishingController.GetFishingLevelParam(level).Rank;
		Transform transform = GameObject.Find("UI").transform.Find("UIFishingFight/FishingExp");
		levelText.SetText(level.ToString());
		if (FishingController.IsExpCounterStop())
		{
			string text = "<color='#7cff66'>Max</color>";
			expText.SetText(text);
		}
		else
		{
			string text2 = "<color='#7cff66'>" + exp + "</color>/" + exp2;
			expText.SetText(text2);
		}
		meterSprite.scale = new Vector2((float)exp / (float)exp2, 1f);
		string text3 = GameString.GetString(rank);
		if (text3 != null)
		{
			rankText.SetText(text3);
		}
	}
}
