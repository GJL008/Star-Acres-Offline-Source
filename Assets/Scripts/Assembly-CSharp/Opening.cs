using System;
using System.Collections;
using UnityEngine;

public class Opening : MonoBehaviour
{
	[SerializeField]
	private float pictureStoryProgress = -1f;

	[SerializeField]
	private float stopEmitShootingStar = 3.5f;

	[SerializeField]
	private Color32 pictureFadeInColor;

	[SerializeField]
	private float starOutTime = 3f;

	[SerializeField]
	private float starInTime = 2f;

	[SerializeField]
	private iTween.EaseType starOutEaseType = iTween.EaseType.linear;

	[SerializeField]
	private iTween.EaseType starInEaseType = iTween.EaseType.linear;

	[SerializeField]
	private Color32[] colorTable;

	[SerializeField]
	private float changeTime = 0.5f;

	[SerializeField]
	private int hoshiCount = 50;

	[SerializeField]
	private float hoshiFreqMin = 1f;

	[SerializeField]
	private float hoshiFreqMax = 3f;

	[SerializeField]
	private float hoshiSizeMin = 0.7f;

	[SerializeField]
	private float hoshiSizeMax = 2f;

	[SerializeField]
	private Color skyColorUp;

	[SerializeField]
	private Color skyColorBottom;

	[SerializeField]
	private float hoshiA = 1f;

	[SerializeField]
	private TextMesh textMesh;

	[SerializeField]
	private float textFadeTime = 0.5f;

	[SerializeField]
	private string[] textKeys;

	[SerializeField]
	private ShootingStarManager shootingStarManager;

	[SerializeField]
	private Camera openingCamera;

	[SerializeField]
	private Transform sky;

	[SerializeField]
	private MeshFilter bgMeshFilter;

	[SerializeField]
	private Transform storyBox;

	[SerializeField]
	private Transform[] stories;

	[SerializeField]
	private Transform objects;

	[SerializeField]
	private GameObject hoshiPrefab;

	[SerializeField]
	private Transform star;

	[SerializeField]
	private exSpriteAnimation starAnime;

	[SerializeField]
	private Transform storyBoxStartPosition;

	private exSprite[] storySprites;

	private AsyncOperation loadingAsyncOperation;

	private Vector3 starFirstPosition;

	private bool beforeTouched;

	private int downCount;

	private float starSayTime;

	public bool IsPictureStoryPlaying { get; private set; }

	public bool IsFalling { get; private set; }

	public float FallingProgress { get; private set; }

	private void Awake()
	{
		_SetHoshi();
		storyBox.gameObject.SetActive(false);
		textMesh.gameObject.SetActive(false);
		starFirstPosition = star.localPosition;
		star.gameObject.SetActive(false);
		_SetTextAlpha(0f);
		storySprites = Array.ConvertAll(stories, (Transform trans) => trans.GetComponent<exSprite>());
		exSprite[] array = storySprites;
		foreach (exSprite exSprite2 in array)
		{
			exSprite2.color = pictureFadeInColor;
		}
	}

	public void SetupPictureStory()
	{
		storyBox.gameObject.SetActive(true);
		textMesh.gameObject.SetActive(true);
		star.gameObject.SetActive(true);
		sky.localPosition = Vector3.zero;
		_SetPictureStory(-1f);
	}

	public void SetupPictureStoryReset()
	{
		storyBox.gameObject.SetActive(false);
		textMesh.gameObject.SetActive(false);
		star.gameObject.SetActive(false);
		sky.localPosition = Vector3.zero;
		_SetPictureStory(-1f);
	}

	public void PlayPictureStory()
	{
		shootingStarManager.GetComponent<ScreenPlacement>().enabled = false;
		shootingStarManager.emit = true;
		IsPictureStoryPlaying = true;
		StartCoroutine(PictureStory());
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(2f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(2f, BGMClips.BGM_Opening);
		});
	}

	public void SetupFall()
	{
		_SetBgColor(colorTable[colorTable.Length - 2], colorTable[colorTable.Length - 1]);
	}

	public void PlayFall(bool first)
	{
		FallingProgress = 0f;
		IsFalling = true;
		StartCoroutine(Fall(first));
	}

	private void _SetStarAnime()
	{
		if (!star.gameObject.activeSelf)
		{
			return;
		}
		if (starSayTime <= 0f)
		{
			starSayTime = 0f;
			if (starAnime.IsPlaying(string.Empty) && starAnime.GetCurFrameIndex() == 0)
			{
				starAnime.Stop();
			}
			return;
		}
		starSayTime -= Time.deltaTime * _SkipTimeScale();
		if (!starAnime.IsPlaying(string.Empty))
		{
			starAnime.Play("StarAnime");
			star.GetComponent<Animation>().Blend("StarWait", 0.5f);
			star.GetComponent<Animation>().Blend("StarTap", 0.5f);
		}
	}

	private void Update()
	{
		_SetStarAnime();
		Hoshi.ColorA = hoshiA;
	}

	private void _Reset()
	{
		star.localPosition = starFirstPosition;
		_SetTextAlpha(0f);
		textMesh.gameObject.SetActive(true);
		_SetPictureStory(-1f);
	}

	private void _SetTextAlpha(float a)
	{
		Color color = textMesh.color;
		color.a = a;
		textMesh.color = color;
	}

	private void ChangeBGM()
	{
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(3f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(2f, BGMClips.BGM_Game_DL);
		});
	}

	private void _SetEmitStarParticle(bool enabled)
	{
		star.transform.Find("starDustParticle").gameObject.GetComponent<LegacyParticleEmitter>().emit = enabled;
	}

	private IEnumerator Fall(bool first)
	{
		string playAnime = ((!first) ? "Fall2" : "Fall");
		GetComponent<Animation>().Play(playAnime);
		yield return null;
		shootingStarManager.emit = false;
		shootingStarManager.AllStarTap();
		if (star.gameObject.activeSelf)
		{
			_SetStarEnabledTap(false);
			_SetEmitStarParticle(true);
			iTween.MoveTo(star.gameObject, iTween.Hash("path", iTweenPath.GetPath("StarFall"), "time", starOutTime, "easetype", starOutEaseType));
		}
		float t = 0f;
		float len = GetComponent<Animation>()[playAnime].length;
		ChangeBGM();
		while (GetComponent<Animation>().IsPlaying(playAnime))
		{
			t += Time.deltaTime;
			float a = Mathf.Clamp01(t / len);
			FallingProgress = a;
			_SetBgColor(skyColorUp, skyColorBottom);
			yield return null;
		}
		IsFalling = false;
		FallingProgress = 1f;
	}

	private bool _Tap()
	{
		bool flag = Input.touchCount > 0 || Input.GetMouseButton(0);
		bool flag2 = flag && !beforeTouched;
		beforeTouched = flag;
		return Input.GetMouseButtonDown(0) || flag2;
	}

	private bool _Skip()
	{
		if (Input.touchCount > 0 || Input.GetMouseButton(0))
		{
			downCount++;
		}
		else
		{
			downCount = 0;
		}
		return downCount > 3;
	}

	private float _SkipTimeScale()
	{
		return (!_Skip()) ? 1f : 2f;
	}

	private IEnumerator TextFadein()
	{
		float t = 0f;
		while (t < textFadeTime)
		{
			float a = Mathf.Clamp01(t / textFadeTime);
			_SetTextAlpha(a);
			t += Time.deltaTime * _SkipTimeScale();
			yield return null;
		}
		_SetTextAlpha(1f);
	}

	private IEnumerator TextFadeout()
	{
		float t = 0f;
		while (t < textFadeTime)
		{
			float a = 1f - Mathf.Clamp01(t / textFadeTime);
			_SetTextAlpha(a);
			t += Time.deltaTime * _SkipTimeScale();
			yield return null;
		}
		_SetTextAlpha(0f);
	}

	private void _StartStarParticle()
	{
		_SetEmitStarParticle(false);
		_SetStarEnabledTap(true);
	}

	private void _SetStarEnabledTap(bool tap)
	{
		star.GetComponentInChildren<Star>().EnabledTap = tap;
	}

	private IEnumerator PictureStory()
	{
		sky.localPosition = Vector3.zero;
		int progress = 0;
		_SetPictureStory(-1f);
		yield return new WaitForSeconds(1f);
		if (star.gameObject.activeSelf)
		{
			iTween.MoveTo(star.gameObject, iTween.Hash("path", iTweenPath.GetPath("StarIn"), "time", starInTime, "easetype", starInEaseType, "oncomplete", "_StartStarParticle", "oncompletetarget", base.gameObject));
			star.GetComponent<Animation>().Blend("StarWait", 0.5f);
			star.GetComponent<Animation>().Blend("StarTap", 0.5f);
		}
		float t = 0f;
		float T = changeTime * 1.5f;
		while (t < T)
		{
			float a = t / T;
			_SetPictureStory(-1f + a);
			t += Time.deltaTime * _SkipTimeScale();
			yield return null;
		}
		yield return null;
		_SetPictureStory(0f);
		yield return StartCoroutine(_StarSay(0));
		while (true)
		{
			if (!_Tap())
			{
				yield return null;
				continue;
			}
			if (progress == stories.Length - 1)
			{
				break;
			}
			StartCoroutine(TextFadeout());
			float t2 = 0f;
			while (t2 < changeTime)
			{
				_SetPictureStory((float)progress + Mathf.Clamp01(t2 / changeTime));
				t2 += Time.deltaTime * _SkipTimeScale();
				yield return null;
			}
			Opening opening = this;
			int num;
			progress = (num = progress + 1);
			opening._SetPictureStory(num);
			yield return StartCoroutine(_StarSay(progress));
		}
		textMesh.gameObject.SetActive(false);
		IsPictureStoryPlaying = false;
	}

	private IEnumerator _StarSay(int textIndex)
	{
		string text = GameString.GetString(textKeys[textIndex]);
		textMesh.text = text;
		starSayTime += (float)text.Length * 0.17f;
		yield return StartCoroutine(TextFadein());
	}

	public void StopShootingStar()
	{
		if (shootingStarManager != null)
		{
			shootingStarManager.emit = false;
		}
	}

	private void _SetPictureStory(float progress)
	{
		shootingStarManager.emit = progress < stopEmitShootingStar;
		pictureStoryProgress = progress;
		int num = colorTable.Length / 2 - 1;
		progress = Mathf.Clamp(progress, -1f, num);
		int num2 = Mathf.FloorToInt(progress);
		float num3 = progress - (float)num2;
		float t = Tween.linear(0f, 1f, num3);
		if (num2 < 0)
		{
			_SetBgColor(colorTable[0], colorTable[1]);
			Vector3 vector = Tween.easeInOutQuint(storyBoxStartPosition.localPosition, stories[0].localPosition, num3);
			Vector3 localPosition = storyBox.localPosition;
			localPosition.x = 0f - vector.x;
			storyBox.localPosition = localPosition;
			storySprites[0].color = Color.Lerp(pictureFadeInColor, Color.white, t);
		}
		else if ((num2 <= 0 && num3 <= 0f) || num <= num2)
		{
			_SetBgColor(colorTable[num2 + num2], colorTable[num2 + num2 + 1]);
			Vector3 localPosition2 = stories[num2].localPosition;
			Vector3 localPosition3 = storyBox.localPosition;
			localPosition3.x = 0f - localPosition2.x;
			storyBox.localPosition = localPosition3;
			storySprites[num2].color = Color.Lerp(Color.white, pictureFadeInColor, t);
		}
		else
		{
			_SetBgColor(Color32.Lerp(colorTable[num2 + num2], colorTable[num2 + num2 + 2], num3), Color32.Lerp(colorTable[num2 + num2 + 1], colorTable[num2 + num2 + 3], num3));
			Vector3 vector2 = Tween.easeInOutQuint(stories[num2].localPosition, stories[num2 + 1].localPosition, num3);
			Vector3 localPosition4 = storyBox.localPosition;
			localPosition4.x = 0f - vector2.x;
			storyBox.localPosition = localPosition4;
			storySprites[num2].color = Color.Lerp(Color.white, pictureFadeInColor, t);
			storySprites[num2 + 1].color = Color.Lerp(pictureFadeInColor, Color.white, t);
		}
	}

	private void _SetBgColor(Color32 color1, Color32 color2)
	{
		Mesh sharedMesh = bgMeshFilter.sharedMesh;
		Color32[] array = new Color32[sharedMesh.vertexCount];
		array[0] = color1;
		array[1] = color2;
		array[2] = color1;
		array[3] = color2;
		sharedMesh.colors32 = array;
		bgMeshFilter.sharedMesh = sharedMesh;
	}

	private void _SetHoshi()
	{
		float num = openingCamera.orthographicSize * 0.98f;
		float num2 = num * openingCamera.aspect;
		for (int i = 0; i < hoshiCount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(hoshiPrefab);
			Hoshi component = gameObject.GetComponent<Hoshi>();
			component.SetParam(UnityEngine.Random.Range(hoshiFreqMin, hoshiFreqMax), UnityEngine.Random.Range(hoshiSizeMin, hoshiSizeMax));
			component.sprite.renderCamera = openingCamera;
			gameObject.transform.parent = objects;
			gameObject.transform.localPosition = new Vector3(UnityEngine.Random.Range(0f - num2, num2), UnityEngine.Random.Range(0f - num - num - num, num), 0f);
		}
	}
}
