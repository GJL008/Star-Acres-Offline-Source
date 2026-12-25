using System;
using System.Collections;
using UnityEngine;

public class UIFisheryResult : MonoBehaviour
{
	public static UIFisheryResult _sInstance;

	public exAtlas m_FishAtlas;

	public Material[] m_usedMaterial;

	public TextMeshHelper m_AccountText;

	public exSpriteBorder m_BgSprite;

	public exSpriteBorder m_InnerSprite;

	private ItemList m_targetFish;

	private exSprite m_AchieveIcon_1;

	private exSprite m_AchieveIcon_2;

	private exSprite m_AchieveIcon_3;

	private Transform m_AchieveDetail_1;

	private Transform m_AchieveDetail_2;

	private Transform m_AchieveDetail_3;

	private Action onFinishClose;

	public static UIFisheryResult sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				_sInstance = GameObject.Find("UI").transform.Find("UIFisheryResult").GetComponent<UIFisheryResult>();
			}
			return _sInstance;
		}
	}

	private void Awake()
	{
		m_AchieveIcon_1 = base.transform.Find("Achieve_1").GetComponent<exSprite>();
		m_AchieveIcon_2 = base.transform.Find("Achieve_2").GetComponent<exSprite>();
		m_AchieveIcon_3 = base.transform.Find("Achieve_3").GetComponent<exSprite>();
		m_AchieveDetail_1 = base.transform.Find("AchieveDetail_1");
		m_AchieveDetail_2 = base.transform.Find("AchieveDetail_2");
		m_AchieveDetail_3 = base.transform.Find("AchieveDetail_3");
	}

	private void Start()
	{
		if (m_AccountText != null)
		{
			Vector3 localPosition = m_AccountText.transform.localPosition;
			localPosition.x = 0f;
			m_AccountText.transform.localPosition = localPosition;
		}
	}

	private void Update()
	{
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			CloseUI();
			break;
		}
	}

	public void SetUp(ItemList targetFish, float size)
	{
		m_targetFish = targetFish;
		FishListParam.InnerClass fishParam = FishingController.GetFishParam(targetFish);
		Transform transform = base.transform.Find("PhotoContents/Photo/Fish");
		exSprite component = transform.GetComponent<exSprite>();
		Transform transform2 = base.transform.Find("DetailContents/FishName");
		component.CancelLoad();
		SpriteUtility.SetItemSprite(component, targetFish);
		if (component.meshFilter.mesh == null)
		{
			component.meshFilter.mesh = new Mesh();
		}
		component.LoadDynamicSprite();
		component.GetComponent<Renderer>().enabled = true;
		component.scale = FishDictionaryDialog.GetFishSize(targetFish.ToString());
		string text = GameString.GetString(fishParam.Name.ToString());
		transform2.GetComponent<TextMesh>().characterSize = ((text.Length <= 8) ? 10 : 8);
		transform2.GetComponent<TextMeshHelper>().SetText(text);
		SetRareStarStyle(fishParam.Rare);
		string text2 = GameString.GetString(fishParam.Name.ToString() + "_TIPS");
		m_AccountText.SetText(text2);
		m_AccountText.gameObject.SetActive(false);
		base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("Centimeter"), size));
		base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<TextMeshHelper>().SetColor(new Color(0.56f, 0.25f, 0f, 1f));
		FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(fishParam.Name);
		m_AchieveDetail_1.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_1.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_2.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_2.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_3.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_3.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveDetail_2.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveDetail_3.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveIcon_1.transform.Find("AnimIcon").gameObject.SetActive(false);
		m_AchieveIcon_2.transform.Find("AnimIcon").gameObject.SetActive(false);
		m_AchieveIcon_3.transform.Find("AnimIcon").gameObject.SetActive(false);
		DestroyCloneParticle(m_AchieveIcon_1.transform);
		DestroyCloneParticle(m_AchieveIcon_2.transform);
		DestroyCloneParticle(m_AchieveIcon_3.transform);
		if (fishRecord != null)
		{
			int num = 1;
			if (fishRecord.achieve1_state > 0)
			{
				if (fishRecord.achieve1_state == 1)
				{
					Transform transform3 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component2 = transform3.Find("AchieveText").GetComponent<TextMeshHelper>();
					component2.SetText(FishingAchievement.GetAchievementText(fishParam.Name, 1));
					transform3.GetComponent<Animation>().Play(transform3.name);
					SetAchieveView(m_AchieveIcon_1, false);
					StartCoroutine(SetAchieveIcon(transform3.GetComponent<Animation>(), m_AchieveIcon_1.transform));
					num++;
					fishRecord.achieve1_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_1, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_1, false);
			}
			if (fishRecord.achieve2_state > 0)
			{
				if (fishRecord.achieve2_state == 1)
				{
					Transform transform4 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component3 = transform4.Find("AchieveText").GetComponent<TextMeshHelper>();
					component3.SetText(FishingAchievement.GetAchievementText(fishParam.Name, 2));
					transform4.GetComponent<Animation>().Play(transform4.name);
					SetAchieveView(m_AchieveIcon_2, false);
					StartCoroutine(SetAchieveIcon(transform4.GetComponent<Animation>(), m_AchieveIcon_2.transform));
					num++;
					fishRecord.achieve2_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_2, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_2, false);
			}
			if (fishRecord.achieve3_state > 0)
			{
				if (fishRecord.achieve3_state == 1)
				{
					Transform transform5 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component4 = transform5.Find("AchieveText").GetComponent<TextMeshHelper>();
					component4.SetText(FishingAchievement.GetAchievementText(fishParam.Name, 3));
					transform5.GetComponent<Animation>().Play(transform5.name);
					SetAchieveView(m_AchieveIcon_3, false);
					StartCoroutine(SetAchieveIcon(transform5.GetComponent<Animation>(), m_AchieveIcon_3.transform));
					fishRecord.achieve3_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_3, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_3, false);
			}
			FishDictionaryObject.Check();
			FishingController.SetFishRecord(fishRecord, fishParam.Name);
			base.transform.Find("PhotoContents/New").gameObject.SetActive(fishRecord.count == 1);
			base.transform.Find("PhotoContents/Get").gameObject.SetActive(fishRecord.count != 1);
		}
		StartCoroutine(ShakeDialog());
		StartCoroutine(PlaySound(GetComponent<Animation>()));
	}

	private void SetRareStarStyle(FishRare rarerity)
	{
		Transform transform = base.transform.Find("DetailContents/Stars");
		Transform transform2 = base.transform.Find("DetailContents");
		Transform transform3 = base.transform.Find("Bg");
		Transform transform4 = base.transform.Find("RareLight");
		int num = (int)(transform.childCount - rarerity);
		string text = "rare_star_1";
		float minEmission = 0f;
		float maxEmission = 0f;
		if (num < 3)
		{
			transform3.GetComponent<exSpriteBorder>().color = Color.white;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_low");
		}
		else if (num < 5)
		{
			text = "rare_star_2";
			minEmission = 20f;
			maxEmission = 50f;
			transform3.GetComponent<exSpriteBorder>().color = Color.white;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_mid");
		}
		else
		{
			text = "rare_star_3";
			minEmission = 100f;
			maxEmission = 200f;
			transform3.GetComponent<exSpriteBorder>().color = Color.yellow;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_high");
		}
		foreach (Transform item in transform)
		{
			int num2 = int.Parse(item.name.Replace("star_", string.Empty));
			exSprite component = item.GetComponent<exSprite>();
			component.SetSprite(component.atlas, component.atlas.GetIndexByName(text));
			component.color = ((num2 >= num) ? new Color(0.35f, 0.22f, 0.05f, 1f) : Color.white);
		}
		if (num > 2)
		{
			transform4.GetComponent<LegacyParticleEmitter>().minEmission = minEmission;
			transform4.GetComponent<LegacyParticleEmitter>().maxEmission = maxEmission;
			transform4.gameObject.SetActive(true);
		}
		else
		{
			transform4.gameObject.SetActive(false);
		}
	}

	private IEnumerator ShakeDialog()
	{
		yield return new WaitForSeconds(1f);
		m_AccountText.gameObject.SetActive(true);
		iTween.ShakePosition(base.gameObject, iTween.Hash("amount", new Vector3(50f, 50f, 0f), "time", 0.3f));
	}

	private IEnumerator PlaySound(Animation anim)
	{
		while (anim.isPlaying)
		{
			yield return null;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishJan);
	}

	private void SetAchieveView(exSprite targetSprite, bool view)
	{
		int indexByName = targetSprite.atlas.GetIndexByName((!view) ? "achieve_off" : "achieve_on");
		targetSprite.SetSprite(targetSprite.atlas, indexByName);
	}

	private IEnumerator SetAchieveIcon(Animation anim, Transform achieveIcon)
	{
		while (anim.isPlaying)
		{
			yield return null;
		}
		achieveIcon.GetComponent<Animation>().Play("AchieveIconGetAnim");
	}

	public void CloseUI()
	{
		if (!GetComponent<Animation>().isPlaying && base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(false);
			if (onFinishClose != null)
			{
				Action action = onFinishClose;
				onFinishClose = null;
				action();
			}
		}
	}

	private void DestroyCloneParticle(Transform target)
	{
		foreach (Transform item in target)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null && item.name == "CloneParticle")
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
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
}
