using System;
using System.Collections;
using UnityEngine;

public class Title : DialogBase
{
	[Serializable]
	public class FallObjectInfo
	{
		public GameObject obj;

		public AnimationClip clip;
	}

	public new static Title sInstance;

	public bool m_StartGame;

	public GameObject DebugVersion;

	public TextMesh DebugVersionText;

	[SerializeField]
	private exSprite gameStartButtonSprite;

	[SerializeField]
	private float gameStartButtonFadeoutTime;

	[SerializeField]
	private FallObjectInfo[] fallObjectsWhenGameStart;

	[SerializeField]
	private GameObject[] startupObjects;

	private exSprite[] exSpriteArray;

	private float[] firstAlpha;

	[SerializeField]
	private LegacyParticleEmitter emittor;

	[SerializeField]
	private ShootingStarManager shootingStart;

	[SerializeField]
	private Animation[] openUIAnimations;

	[SerializeField]
	private string openUIAnime;

	private bool enableUI;

	[SerializeField]
	private Camera nyankoTouchCamera;

	private SimpleTapUtility tapUtility;

	private bool m_PushedGameStart;

	private void _SetAlpha(float a)
	{
		if (exSpriteArray == null)
		{
			exSpriteArray = GetComponentsInChildren<exSprite>();
			firstAlpha = Array.ConvertAll(exSpriteArray, (exSprite s) => s.color.a);
		}
		for (int num = 0; num < exSpriteArray.Length; num++)
		{
			if (!(exSpriteArray[num] == null))
			{
				Color color = exSpriteArray[num].color;
				color.a = firstAlpha[num] * a;
				exSpriteArray[num].color = color;
			}
		}
	}

	public IEnumerator Fadeout(float time, exSprite[] sprites)
	{
		if (emittor != null)
		{
			emittor.emit = false;
		}
		if (shootingStart != null)
		{
			shootingStart.emit = false;
			shootingStart.AllStarTap();
		}
		Color[] beginColor = Array.ConvertAll(sprites, (exSprite exSprite2) => exSprite2.color);
		float a = 1f;
		for (float t = 0f; t < time; t += Time.deltaTime)
		{
			a = Mathf.Clamp01(1f - t / time);
			if (sprites != null)
			{
				for (int spriteIndex = 0; spriteIndex < sprites.Length; spriteIndex++)
				{
					exSprite sprite = sprites[spriteIndex];
					Color color = beginColor[spriteIndex];
					color.a *= a;
					sprite.color = color;
				}
			}
			_SetAlpha(a);
			yield return null;
		}
		if (sprites != null)
		{
			foreach (exSprite sprite2 in sprites)
			{
				sprite2.color = new Color(1f, 1f, 1f, 0f);
			}
		}
		_SetAlpha(0f);
	}

	public void StopShootingStarEmit()
	{
		shootingStart.emit = false;
	}

	public void SetEnabledObject(bool enable)
	{
		GameObject[] array = startupObjects;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				gameObject.SetActive(enable);
			}
		}
		startupObjects[0].transform.Find("RightBottomAnchor/PlayMovie").gameObject.SetActive(false);
		startupObjects[0].transform.Find("RightBottomAnchor/Config").transform.localPosition = new Vector3(-110f, 120f, -0.5f);
	}

	public void PlayBGM()
	{
		float time = 0f;
		EL_Singleton<SoundManager>.GetInstance().FadeinBGM(time, BGMClips.BGM_MainTitle);
	}

	public void OpenUI()
	{
		float num = 0f;
		Animation[] array = openUIAnimations;
		foreach (Animation animation in array)
		{
			if (!(animation == null))
			{
				float num2 = 0.8f;
				animation[animation.clip.name].speed = num2;
				animation.Play(openUIAnime);
				num = Mathf.Max(num, animation.clip.length / num2);
				ButtonManager component = animation.GetComponent<ButtonManager>();
				if (component != null)
				{
					component.SetDefaultScale(Vector3.one);
				}
			}
		}
		StartCoroutine(_EnableUI(num));
	}

	private IEnumerator _EnableUI(float time)
	{
		yield return new WaitForSeconds(time);
		enableUI = true;
	}

	public void CloseUI()
	{
		Animation[] array = openUIAnimations;
		foreach (Animation animation in array)
		{
			if (!(animation == null))
			{
				animation.gameObject.transform.localScale = Vector3.zero;
			}
		}
	}

	private new void Awake()
	{
		sInstance = this;
		tapUtility = new SimpleTapUtility();
		tapUtility.AddCamera(nyankoTouchCamera);
		if (DebugVersion != null) DebugVersion.SetActive(false);
	}

	private new void Update()
	{
		CheckTouch();
		tapUtility.CheckTouch();
		if (Property.debugMenu)
		{
			DebugVersionText.text = "Ver " + Native.getVersion() + " " + Singleton<HTTP>.I.HttpHostType.ToString() + "\n" + UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / 1048576 + " / " + SystemInfo.systemMemorySize + " MB";
		}
	}

	private IEnumerator _DisableTitleObjects()
	{
		float time = 0f;
		FallObjectInfo[] array = fallObjectsWhenGameStart;
		foreach (FallObjectInfo info in array)
		{
			time = Mathf.Max(info.clip.length, time);
			Animation anime = info.obj.GetComponent<Animation>();
			anime.Play(info.clip.name);
		}
		for (float t = 0f; t < gameStartButtonFadeoutTime; t += Time.deltaTime)
		{
			gameStartButtonSprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(t / gameStartButtonFadeoutTime));
			yield return null;
		}
		gameStartButtonSprite.color = new Color(1f, 1f, 1f, 0f);
		BootController.sInstance.ProgressLoading2(0f);
		yield return null;
		yield return new WaitForSeconds(time - gameStartButtonFadeoutTime);
		m_StartGame = true;
	}

	private IEnumerator _EnableTitleObjects()
	{
		FallObjectInfo[] array = fallObjectsWhenGameStart;
		foreach (FallObjectInfo info in array)
		{
			info.obj.GetComponent<Animation>().Stop();
			switch (info.obj.name)
			{
			case "Config":
				info.obj.transform.localPosition = new Vector3(0f, 0f, 0f);
				break;
			case "PlayMovie":
				info.obj.transform.localPosition = new Vector3(0f, 0f, 0f);
				break;
			case "neko1offset":
				info.obj.transform.localPosition = new Vector3(-321.4194f, -106.0708f, 0f);
				break;
			case "neko2offset":
				info.obj.transform.localPosition = new Vector3(318.2354f, -108.6318f, 0f);
				break;
			case "AdvancedText":
				info.obj.transform.localPosition = new Vector3(0f, 2.399996f, -1f);
				break;
			}
		}
		gameStartButtonSprite.color = new Color(1f, 1f, 1f, 1f);
		BootController.sInstance.HideLoading2();
		BootController.sInstance.ProgressLoading2(0f);
		yield return null;
		m_StartGame = false;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (!m_PushedGameStart && enableUI)
		{
			switch (iButton.name)
			{
			case "PlayMovie":
				StartCoroutine(PlayOpeningMovie());
				break;
			case "Start":
				
				m_PushedGameStart = true;
				StartCoroutine(_DisableTitleObjects());
				break;
			case "Config":
				UIController.OpenDialog("DialogConfig");
				break;
			case "Friend":
				return;
			case "CacheClear":
				SaveDataManager.LoadFinishFlag = false;
				Application.LoadLevel("CacheClear");
				UIController.OpenYesNoDialog(null, "Cache Clear", () =>
				{
				}, () =>
				{
				});
				break;
			}
		}
	}

	public static IEnumerator PlayOpeningMovie()
	{
		Handheld.PlayFullScreenMovie("op.mp4", Color.black, FullScreenMovieControlMode.Hidden, FullScreenMovieScalingMode.AspectFit);
		yield return new WaitForEndOfFrame();
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	private void PushStartButton()
	{
		
		m_PushedGameStart = true;
		StartCoroutine(_DisableTitleObjects());
	}

	public void RestoreStartButton()
	{
		m_PushedGameStart = false;
		StartCoroutine(_EnableTitleObjects());
	}
}
