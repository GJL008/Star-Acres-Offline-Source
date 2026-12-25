using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class SoundManager : EL_Singleton<SoundManager>
{
	public enum BGM
	{
		BackBGM = 0,
		OP = 1,
		TitleBack = 2,
		FriendIsland = 3,
		Fishing = 4,
		FishFight = 5,
		FishDictionary = 6,
		StarQuest = 7,
		AccessoryShop = 8
	}

	public enum JINGLE
	{
		LevelUp = 0,
		DailyBonus = 1,
		FishGet = 2
	}

	public enum SE
	{
		None = -1,
		CatVoice1 = 0,
		CatVoice2 = 1,
		CatVoice3 = 2,
		CatVoice4 = 3,
		CatVoice5 = 4,
		nouse_Run = 5,
		nouse_Click = 6,
		nouse_Tree = 7,
		TreeRemove = 8,
		Rock = 9,
		RockRemove = 10,
		BarnEnter = 11,
		BarnEnter2 = 12,
		CoinEnter = 13,
		nouse_CoinEnter2 = 14,
		nouse_CoinEnter3 = 15,
		Casher = 16,
		PatchTap = 17,
		Seeding = 18,
		SickleTap = 19,
		PatchHarvesting = 20,
		BasketTap = 21,
		nouse_TreeHarvesting = 22,
		Chicken = 23,
		Cow = 24,
		Pig = 25,
		Bee = 26,
		nouse_ChickenAngry = 27,
		nouse_CowAngry = 28,
		nouse_PigAngry = 29,
		nouse_BeeAngry = 30,
		DrumTap = 31,
		nouse_CartainTap = 32,
		Basket2Tap = 33,
		nouse_BeeTap = 34,
		nouse_Processing = 35,
		nouse_Collecting = 36,
		nouse_DecoPartsTap = 37,
		Running = 38,
		Sprinkling = 39,
		nouse_Building = 40,
		nouse_Building2 = 41,
		RockBreak = 42,
		CommonTap = 43,
		CommonClose = 44,
		CommonDecide = 45,
		NotEnough = 46,
		nouse_StorageExtend = 47,
		ExperienceEnter = 48,
		RubyEnter = 49,
		PopUpTap = 50,
		CatTap = 51,
		CatTapAngry = 52,
		DRUMROLL = 53,
		BALLOON = 54,
		QuizCorrect = 55,
		QuizUncorrect = 56,
		Ripple = 57,
		ShopExperience = 58,
		FireWorks1 = 59,
		FireWorks2 = 60,
		MeowConnectStart = 61,
		MeowConnect = 62,
		MeowConnectFailed = 63,
		nouse_MoewConnectSuccess = 64,
		MeowConnect1 = 65,
		MeowConnect2 = 66,
		MeowConnect3 = 67,
		MeowConnect4 = 68,
		MeowConnect5 = 69,
		MeowFireWorks = 70,
		MakeFriend = 71,
		SailorVoice = 72,
		Like = 73,
		EnterPort = 74,
		DRUMROLLSHORT = 75,
		FishRating1 = 76,
		FishRating2 = 77,
		FishRating3 = 78,
		FishRating4 = 79,
		FishRating5 = 80,
		FishCast = 81,
		FishSplashDown = 82,
		FishSplashUp = 83,
		FishSplash = 84,
		FishJan = 85,
		Drum = 86,
		FishRodBroken = 87,
		RodGet = 88,
		Shishiodoshi = 89,
		FishAchievement1 = 90,
		FishAchievement2 = 91,
		RareFishGet = 92,
		GoddessTap = 93,
		Goddess10Tap = 94,
		StarDrop = 95,
		FishAchievementSuccess = 96,
		Drum2 = 97,
		Piano = 98,
		Session = 99,
		Vocal = 100,
		Stage = 101,
		Audience = 102,
		Screenshot = 103,
		Phonograph = 104,
		Stage2 = 105,
		Stage3 = 106,
		Wear = 107,
		MerryGoRound = 108,
		BallPool = 109,
		ClockTower = 110,
		CoinUp = 111,
		CoffeeCup = 112,
		MerryGoRound2 = 113,
		ChurchHouse = 114,
		ClockTower2 = 115,
		JoyanoKane = 116,
		Shrine = 117,
		Torret2 = 118,
		Piano2 = 119,
		IceStage1 = 120,
		IceStage2 = 121,
		IceStage3 = 122,
		RoundStage1 = 123,
		RoundStage2 = 124,
		RoundStage3 = 125,
		EasterStage1 = 126,
		EasterStage2 = 127,
		EasterStage3 = 128,
		ExplorerCave = 129,
		ExplorerTimber = 130,
		CoffeeCupFlower = 131,
		HugeTree = 132,
		Funassyi01 = 133,
		Funassyi02 = 134,
		Funassyi03 = 135,
		Funassyi04 = 136,
		Funassyi05 = 137,
		Funassyi06 = 138,
		Funassyi07 = 139,
		Funassyi08 = 140,
		Funassyi09 = 141,
		Funassyi10 = 142,
		Funassyi11 = 143,
		Funassyi12 = 144,
		Funassyi13 = 145,
		Funassyi14 = 146,
		Funassyi15 = 147,
		Funassyi16 = 148,
		Funassyi17 = 149,
		Funassyi18 = 150,
		Funassyi19 = 151,
		Funassyi20 = 152,
		Funassyi21 = 153,
		Funassyi22 = 154,
		Funassyi23 = 155,
		Funassyi24 = 156,
		Funassyi25 = 157,
		Funassyi26 = 158,
		Funassyi27 = 159,
		Funassyi28 = 160,
		Funassyi29 = 161,
		Funassyi30 = 162,
		Funassyi31 = 163,
		DEPTMERRYGOROUND = 164,
		DEPTFERRIS = 165,
		MERRY = 166,
		NYANKOCAR = 167,
		WEDDINGGLASSTOWER = 168,
		WEDDINGPIANO = 169,
		WEDDINGARCH = 170,
		WEDDINGPLACE = 171,
		BoatResultRich = 172,
		Departure1 = 173,
		Departure2 = 174,
		Departure3 = 175,
		BoatBroken = 176,
		Buoy = 177,
		BoatResult = 178,
		BoatResultFish = 179,
		FrogPond = 180,
		gachaname1 = 181,
		gachaname2 = 182,
		mukuname1 = 183,
		mukuname2 = 184,
		gachathanks1 = 185,
		gachathanks2 = 186,
		mukuthanks1 = 187,
		mukuthanks2 = 188,
		gachaglad1 = 189,
		gachaglad2 = 190,
		mukuglad1 = 191,
		mukuglad2 = 192,
		gachaseeya1 = 193,
		gachaseeya2 = 194,
		mukusad1 = 195,
		mukusad2 = 196,
		gachaeat1 = 197,
		gachaeat2 = 198,
		mukudesuzo1 = 199,
		mukudesuzo2 = 200,
		gachabusy1 = 201,
		gachabusy2 = 202,
		mukubusy1 = 203,
		mukubusy2 = 204,
		gachauhu = 205,
		gachaehe = 206,
		mukufantastic1 = 207,
		mukufantastic2 = 208,
		gachayahho1 = 209,
		gachayahho2 = 210,
		mukusurprise1 = 211,
		mukusurprise2 = 212,
		gachayeah1 = 213,
		gachayeah2 = 214,
		mukuyeah1 = 215,
		mukuyeah2 = 216,
		gachawai1 = 217,
		gachawai2 = 218,
		mukuwai1 = 219,
		mukuwai2 = 220,
		gachayatta1 = 221,
		gachayatta2 = 222,
		mukuyatta1 = 223,
		mukuyatta2 = 224,
		gachanyanko1 = 225,
		gachanyanko2 = 226,
		mukunyanko1 = 227,
		mukunyanko2 = 228,
		gachanya1 = 229,
		gachanya2 = 230,
		mukunya1 = 231,
		mukunya2 = 232,
		gachamukustage1 = 233,
		gachamukustage2 = 234,
		gachamukustage3 = 235
	}

	public enum ASSET_STATE
	{
		READY = 0,
		SOUND_EXEC = 1,
		SOUND_WAIT = 2,
		FINISH = 3
	}

	private List<AssetBundleModel> m_DownloadSoundAssetList = new List<AssetBundleModel>();

	private ASSET_STATE m_AssetState;

	public static float DefaultBGMVolume = 1f;

	public static float LowBGMVolume = 0.2f;

	public static float DefaultSEVolume = 0.8f;

	private AudioSource currentBGM;

	private string currentBGMFile = string.Empty;

	private float currentBGMVolume = 1f;

	private int mLastBgmIndex = -1;

	private int m_MuteRequestCount;

	private GameObject currentJingle;

	private string currentJingleFile = string.Empty;

	private bool isBGMVolumeResume;

	private Action callBackJingle;

	private GameObject[] playingSEList = new GameObject[Enum.GetValues(typeof(SE)).Length];

	private List<BGMClips> m_UIBGMList = new List<BGMClips>();

	private List<SEClips> m_UISEList = new List<SEClips>();

	private List<JingleClips> m_UIJingleList = new List<JingleClips>();

	private Dictionary<string, AudioClip> prepared_bgm = new Dictionary<string, AudioClip>();

	public float PrepareBGMPer;

	private static Dictionary<string, AudioClip> m_ClipDict;

	public static bool SoundAsyncLoadFinish;

	private static bool m_CheckAndDownloadAssetBundle;

	private static bool m_SoundPrepareUIBGM;

	private static bool m_DownLoadSoundList;

	private static bool m_DownLoadSoundListFailed;

	public List<AssetBundleModel> DownloadSoundAssetList
	{
		get
		{
			return m_DownloadSoundAssetList;
		}
		set
		{
			m_DownloadSoundAssetList = value;
		}
	}

	public List<BGMClips> UIBGMList
	{
		get
		{
			return m_UIBGMList;
		}
	}

	public List<SEClips> UISEList
	{
		get
		{
			return m_UISEList;
		}
	}

	public List<JingleClips> UIJingleList
	{
		get
		{
			return m_UIJingleList;
		}
	}

	public static Dictionary<string, AudioClip> ClipDict
	{
		get
		{
			if (m_ClipDict == null)
			{
				m_ClipDict = new Dictionary<string, AudioClip>();
			}
			return m_ClipDict;
		}
	}

	private void Update()
	{
		switch (m_AssetState)
		{
		case ASSET_STATE.READY:
			m_AssetState = ASSET_STATE.SOUND_EXEC;
			break;
		case ASSET_STATE.SOUND_EXEC:
			StartCoroutine(SoundAsyncLoadExec());
			m_AssetState = ASSET_STATE.SOUND_WAIT;
			break;
		case ASSET_STATE.SOUND_WAIT:
			if (SoundAsyncLoadFinish)
			{
				m_AssetState = ASSET_STATE.FINISH;
			}
			break;
		}
	}

	public void setJingleCallback(Action act)
	{
		callBackJingle = act;
	}

	private void Start()
	{
	}

	public void PlayJingle(JINGLE index)
	{
		JingleClips jingleClips = JingleClips.ERROR;
		if (currentJingleFile.Equals(index.ToString()))
		{
			return;
		}
		string value = string.Format("JIN{0,0:D3}_DL", (int)index);
		jingleClips = (JingleClips)(int)Enum.Parse(typeof(JingleClips), value);
		AudioClip audioClip = null;
		if (JingleClipPair.TABLE[(int)jingleClips].is_builtin)
		{
			audioClip = (AudioClip)Resources.Load("Sound/Jingle/" + jingleClips);
		}
		else
		{
			string text = jingleClips.ToString();
			if (prepared_bgm.ContainsKey(text))
			{
				audioClip = prepared_bgm[text];
			}
			else
			{
				ResourceHolder resource = Singleton<ResourceManager>.I.GetResource(text);
				if (resource != null && resource.Resource != null)
				{
					audioClip = (AudioClip)resource.Resource;
				}
			}
		}
		if (audioClip == null)
		{
			jingleClips = JingleClipPair.TABLE[(int)jingleClips].fall_back;
			if (currentJingleFile.Equals(jingleClips.ToString()))
			{
				return;
			}
			audioClip = (AudioClip)Resources.Load("Sound/Jingle/" + JingleClipPair.TABLE[(int)jingleClips].fall_back);
		}
		if (!(audioClip == null))
		{
			if (currentJingle != null)
			{
				isBGMVolumeResume = true;
				UnityEngine.Object.Destroy(currentJingle);
				currentJingle = null;
			}
			else
			{
				isBGMVolumeResume = false;
			}
			currentJingleFile = index.ToString();
			currentJingle = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Sound/Jingle"));
			currentJingle.transform.parent = base.transform;
			OneShotSE component = currentJingle.GetComponent<OneShotSE>();
			component.SE = audioClip;
			float oldBgmVolume = currentBGMVolume;
			SetBGMVolume(oldBgmVolume * 0.25f);
			component.SetCompleteDelegate(() =>
			{
				OnCompleteJingle(oldBgmVolume);
			});
			SE_Config_Controll(currentJingle);
		}
	}

	public bool Play(SE index, int sub_index = -1)
	{
		return _Play(index, false, sub_index);
	}

	public bool Play(SE index, float volume, int sub_index = -1)
	{
		return _Play(index, false, sub_index, volume);
	}

	public bool PlayLoop(SE index, int sub_index = -1)
	{
		return _Play(index, true, sub_index);
	}

	public bool _Play(SE index, bool loop, int sub_index, float volume = 0.8f)
	{
		GameObject gameObject = PlaySE(index, sub_index, false, loop, volume);
		if (gameObject != null)
		{
			playingSEList[(int)index] = gameObject;
			return true;
		}
		return false;
	}

	public void StopAllSE()
	{
		for (int i = 0; i < playingSEList.Length; i++)
		{
			if (playingSEList[i] != null)
			{
				UnityEngine.Object.Destroy(playingSEList[i]);
			}
		}
		foreach (Transform item in base.transform)
		{
			OneShotSE component = item.GetComponent<OneShotSE>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component.gameObject);
			}
		}
	}

	public void StopSE(SE index)
	{
		GameObject gameObject = playingSEList[(int)index];
		playingSEList[(int)index] = null;
		if (!(gameObject == null))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public void StopSE(int sub_index)
	{
		for (int i = 0; i < playingSEList.Length; i++)
		{
			if (playingSEList[i] != null && playingSEList[i].name == _GetSEObjName(sub_index))
			{
				UnityEngine.Object.Destroy(playingSEList[i]);
			}
		}
	}

	public void MuteSE(SE index)
	{
		GameObject gameObject = playingSEList[(int)index];
		if (!(gameObject == null))
		{
			gameObject.GetComponent<AudioSource>().volume = 0f;
		}
	}

	public void DefaultVolumeSE(SE index)
	{
		GameObject gameObject = playingSEList[(int)index];
		if (!(gameObject == null))
		{
			gameObject.GetComponent<AudioSource>().volume = DefaultSEVolume;
		}
	}

	public List<string> GetSEListName()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < playingSEList.Length; i++)
		{
			if (playingSEList[i] != null)
			{
				list.Add(playingSEList[i].name);
			}
		}
		return list;
	}

	private string _GetSEObjName(int sub_index)
	{
		return "SE(Clone)_" + sub_index;
	}

	public bool IsPlayingSE(SE id)
	{
		return playingSEList[(int)id] != null;
	}

	public bool IsSEAlive(SE id)
	{
		string value = string.Format("SE{0,0:D3}", (int)id);
		foreach (Transform item in base.transform)
		{
			OneShotSE component = item.GetComponent<OneShotSE>();
			if (component != null && component.SE.name.IndexOf(value) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPlayingSE(SE id, int sub_index)
	{
		GameObject gameObject = playingSEList[(int)id];
		return gameObject != null && _GetSEObjName(sub_index) == gameObject.name;
	}

	public bool IsPlayingBGM()
	{
		return currentBGM != null;
	}

	public void PitchChangePlay(SE index)
	{
		PlaySE(index, -1, true);
	}

	public void StopBGM()
	{
		if (currentBGM != null)
		{
			UnityEngine.Object.Destroy(currentBGM.gameObject);
			currentBGM = null;
		}
		currentBGMFile = string.Empty;
	}

	private void PlayBGM(string path)
	{
		if (currentBGMFile.Equals(path))
		{
			return;
		}
		AudioClip audioClip = (AudioClip)Resources.Load(path);
		if (audioClip == null)
		{
			return;
		}
		if (currentBGM != null)
		{
			if (currentBGM.clip != null)
			{
				Resources.UnloadAsset(currentBGM.clip);
				currentBGM.clip = null;
			}
			UnityEngine.Object.Destroy(currentBGM.gameObject);
			currentBGM = null;
		}
		if (!Property.release)
		{
			Debug.Log("Play" + path);
		}
		currentBGMFile = path;
		currentBGM = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Sound/BGM"))).GetComponent<AudioSource>();
		currentBGM.transform.parent = base.transform;
		currentBGM.clip = audioClip;
		currentBGM.Play();
		SetBGMVolume(currentBGMVolume);
		BGM_Config_Controll();
	}

	public void SetBGMVolume(float _volume)
	{
		currentBGMVolume = _volume;
		if (currentBGM != null)
		{
			currentBGM.volume = Mathf.Clamp01(currentBGMVolume);
		}
	}

	public float GetBGMVolume()
	{
		return currentBGMVolume;
	}

	private void OnCompleteJingle(float oldBgmVolume)
	{
		if (!isBGMVolumeResume)
		{
			SetBGMVolume(oldBgmVolume);
		}
		else
		{
			isBGMVolumeResume = false;
		}
		currentJingle = null;
		currentJingleFile = string.Empty;
		if (callBackJingle != null && !isBGMVolumeResume)
		{
			callBackJingle();
			callBackJingle = null;
		}
	}

	private GameObject PlaySE(SE index, int sub_index = -1, bool PitchChange = false, bool loop = false, float volume = 0.8f)
	{
		AudioClip audioClip = null;
		SEClips sEClips = SEClips.ERROR;
		string value = string.Format("SE{0,0:D3}_DL", (int)index);
		sEClips = (SEClips)(int)Enum.Parse(typeof(SEClips), value);
		if (SEClipPair.TABLE[(int)sEClips].is_builtin)
		{
			audioClip = (AudioClip)Resources.Load("Sound/SE/" + sEClips);
		}
		else
		{
			string text = sEClips.ToString();
			if (prepared_bgm.ContainsKey(text))
			{
				audioClip = prepared_bgm[text];
			}
			else
			{
				ResourceHolder resource = Singleton<ResourceManager>.I.GetResource(text);
				if (resource != null && resource.Resource != null)
				{
					audioClip = (AudioClip)resource.Resource;
				}
			}
		}
		if (audioClip == null)
		{
			sEClips = SEClipPair.TABLE[(int)sEClips].fall_back;
			audioClip = (AudioClip)Resources.Load("Sound/SE/" + SEClipPair.TABLE[(int)sEClips].fall_back);
		}
		if (audioClip == null)
		{
			return null;
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Sound/SE"));
		gameObject.gameObject.transform.parent = base.transform;
		gameObject.GetComponent<OneShotSE>().SE = audioClip;
		if (sub_index >= 0)
		{
			Transform obj = gameObject.transform;
			obj.name = obj.name + "_" + sub_index;
		}
		gameObject.GetComponent<AudioSource>().loop = loop;
		AudioSource component = gameObject.GetComponent<AudioSource>();
		if (component != null)
		{
			component.volume = volume;
		}
		SE_Config_Controll(gameObject);
		SE_Pitch_Reset(gameObject);
		if (PitchChange)
		{
			SE_RandomPitch_Controll(gameObject);
		}
		return gameObject;
	}

	public GameObject getCurrentBGM()
	{
		GameObject result = null;
		if (currentBGM != null)
		{
			result = currentBGM.gameObject;
		}
		return result;
	}

	public void BGM_Config_Controll()
	{
		if (PrefsAccessor.GetUseBGM())
		{
			if (currentBGM != null)
			{
				currentBGM.mute = false;
			}
		}
		else if (currentBGM != null)
		{
			currentBGM.mute = true;
		}
	}

	private void SE_Config_Controll(GameObject in_obj)
	{
		if (PrefsAccessor.GetUseSE())
		{
			if (in_obj != null)
			{
				in_obj.GetComponent<AudioSource>().mute = false;
			}
		}
		else if (in_obj != null)
		{
			in_obj.GetComponent<AudioSource>().mute = true;
		}
	}

	private void SE_Pitch_Reset(GameObject in_obj)
	{
		if (in_obj != null)
		{
			in_obj.GetComponent<AudioSource>().pitch = 1f;
		}
	}

	private void SE_RandomPitch_Controll(GameObject in_obj)
	{
		if (in_obj != null)
		{
			float num = UnityEngine.Random.Range(0.95f, 1.15f);
			Debug.Log("floatval:" + num);
			in_obj.GetComponent<AudioSource>().pitch = num;
		}
	}

	protected override void Initialize()
	{
		BGMClipPair[] tABLE = BGMClipPair.TABLE;
		foreach (BGMClipPair bGMClipPair in tABLE)
		{
			if (!bGMClipPair.is_builtin)
			{
				m_UIBGMList.Add(bGMClipPair.main);
			}
		}
		SEClipPair[] tABLE2 = SEClipPair.TABLE;
		foreach (SEClipPair sEClipPair in tABLE2)
		{
			if (!sEClipPair.is_builtin)
			{
				m_UISEList.Add(sEClipPair.main);
			}
		}
		JingleClipPair[] tABLE3 = JingleClipPair.TABLE;
		foreach (JingleClipPair jingleClipPair in tABLE3)
		{
			if (!jingleClipPair.is_builtin)
			{
				m_UIJingleList.Add(jingleClipPair.main);
			}
		}
		ClipDict.Clear();
	}

	public void FadeoutBGM(float time, Action onComplete = null)
	{
		m_MuteRequestCount = 0;
		StartCoroutine(FadeBGMVolume(time, DefaultBGMVolume, 0f, () =>
		{
			SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
			instance.StopBGM();
			if (onComplete != null)
			{
				onComplete();
			}
		}));
	}

	public void FadeinBGM(float time, BGMClips bgm, Action onComplete = null)
	{
		m_MuteRequestCount = 0;
		EL_Singleton<SoundManager>.GetInstance().PlayBGM(bgm);
		StartCoroutine(FadeBGMVolume(time, 0f, DefaultBGMVolume, onComplete));
	}

	public void FadeToLowVolumeBGM(float time, Action onComplete = null)
	{
		m_MuteRequestCount++;
		if (m_MuteRequestCount != 1)
		{
			return;
		}
		StartCoroutine(FadeBGMVolume(time, DefaultBGMVolume, LowBGMVolume, () =>
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}));
	}

	public void FadeToDefaultVolumeBGM(float time, bool isForce = false, Action onComplete = null)
	{
		m_MuteRequestCount = Mathf.Clamp(m_MuteRequestCount - 1, 0, int.MaxValue);
		if (isForce)
		{
			m_MuteRequestCount = 0;
		}
		if (m_MuteRequestCount != 0)
		{
			return;
		}
		StartCoroutine(FadeBGMVolume(time, LowBGMVolume, DefaultBGMVolume, () =>
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}));
	}

	public static IEnumerator FadeBGMVolume(float time, float begin, float end, Action onComplete = null)
	{
		SoundManager sm = EL_Singleton<SoundManager>.GetInstance();
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			float a = Mathf.Clamp01(t / time);
			sm.SetBGMVolume(Mathf.Lerp(begin, end, a));
			yield return null;
		}
		sm.SetBGMVolume(end);
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public float GetSELength(SE index)
	{
		string path = string.Format("Sound/SE/SE{0,0:D3}", (int)index);
		AudioClip audioClip = (AudioClip)Resources.Load(path);
		if (audioClip == null)
		{
			return -1f;
		}
		return audioClip.length;
	}

	public void PrepareUIBGM(bool firstFlag, Action oncomplete)
	{
		PrepareBGM(firstFlag, ref m_UIBGMList, ref m_UISEList, ref m_UIJingleList, oncomplete);
	}

	public void UnloadUIBGM()
	{
		foreach (BGMClips uIBGM in m_UIBGMList)
		{
			UnLoadBGM(uIBGM);
		}
		foreach (SEClips uISE in m_UISEList)
		{
			UnLoadSE(uISE);
		}
		foreach (JingleClips uIJingle in m_UIJingleList)
		{
			UnLoadJingle(uIJingle);
		}
	}

	public void PrepareBGM(bool firstFlag, ref List<BGMClips> bgmClipIndex, ref List<SEClips> seClipIndex, ref List<JingleClips> jingleClipIndex, Action oncomplete = null)
	{
		List<LoadCommand> commands = new List<LoadCommand>();
		PrepareBGMPer = 0f;
		LoadCommandSet(firstFlag, ResourceLoader.PRIORITY.SOUND, ref commands, ref bgmClipIndex, ref seClipIndex, ref jingleClipIndex);
		if (commands.Count == 0)
		{
			if (oncomplete != null)
			{
				oncomplete();
			}
			return;
		}
		Singleton<ResourceManager>.I.Load(commands, (Dictionary<string, ResourceHolder> holders) =>
		{
			foreach (KeyValuePair<string, ResourceHolder> holder in holders)
			{
				if (!prepared_bgm.ContainsKey(holder.Key) && holder.Value != null)
				{
					prepared_bgm.Add(holder.Key, holder.Value.Resource as AudioClip);
				}
			}
			if (oncomplete != null)
			{
				oncomplete();
			}
		}, (int load_progress) =>
		{
			if (load_progress == 0 || commands.Count == 0)
			{
				PrepareBGMPer = 0f;
			}
			else
			{
				PrepareBGMPer = (float)load_progress / (float)commands.Count;
			}
		});
	}

	public void UnLoadBGM(BGMClips clipindex)
	{
		if (!BGMClipPair.TABLE[(int)clipindex].is_builtin)
		{
			string key = clipindex.ToString();
			if (prepared_bgm.ContainsKey(key))
			{
				prepared_bgm.Remove(key);
			}
		}
	}

	public void UnLoadSE(SEClips clipindex)
	{
		if (!SEClipPair.TABLE[(int)clipindex].is_builtin)
		{
			string key = clipindex.ToString();
			if (prepared_bgm.ContainsKey(key))
			{
				prepared_bgm.Remove(key);
			}
		}
	}

	public void UnLoadJingle(JingleClips clipindex)
	{
		if (!JingleClipPair.TABLE[(int)clipindex].is_builtin)
		{
			string key = clipindex.ToString();
			if (prepared_bgm.ContainsKey(key))
			{
				prepared_bgm.Remove(key);
			}
		}
	}

	public void LoadCommandSet(bool firstFlag, ResourceLoader.PRIORITY priority, ref List<LoadCommand> commands, ref List<BGMClips> bgmClipIndex, ref List<SEClips> seClipIndex, ref List<JingleClips> jingleClipIndex)
	{
		BGMClips clip;
		foreach (BGMClips item in bgmClipIndex)
		{
			clip = item;
			if (BGMClipPair.TABLE[(int)clip].is_builtin || prepared_bgm.Where((KeyValuePair<string, AudioClip> bgm) => bgm.Key == clip.ToString()).Count() > 0)
			{
				continue;
			}
			if (Singleton<ResourceManager>.I.CheckFileExists(clip.ToString()))
			{
				int version = BGMClipPair.TABLE[(int)clip].version;
				if (TextureDownloader.HasKey(clip.ToString()))
				{
					version = TextureDownloader.GetVersion(clip.ToString());
				}
				commands.Add(new LoadCommand(clip.ToString(), priority, version));
			}
			else
			{
				commands.Add(new LoadCommand(clip.ToString(), null, null, priority, firstFlag, false, 0));
			}
		}
		SEClips clip2;
		foreach (SEClips item2 in seClipIndex)
		{
			clip2 = item2;
			if (SEClipPair.TABLE[(int)clip2].is_builtin || prepared_bgm.Where((KeyValuePair<string, AudioClip> bgm) => bgm.Key == clip2.ToString()).Count() > 0)
			{
				continue;
			}
			if (Singleton<ResourceManager>.I.CheckFileExists(clip2.ToString()))
			{
				int version2 = SEClipPair.TABLE[(int)clip2].version;
				if (TextureDownloader.HasKey(clip2.ToString()))
				{
					version2 = TextureDownloader.GetVersion(clip2.ToString());
				}
				commands.Add(new LoadCommand(clip2.ToString(), priority, version2));
			}
			else
			{
				commands.Add(new LoadCommand(clip2.ToString(), null, null, priority, firstFlag, false, 0));
			}
		}
		JingleClips clip3;
		foreach (JingleClips item3 in jingleClipIndex)
		{
			clip3 = item3;
			if (JingleClipPair.TABLE[(int)clip3].is_builtin || prepared_bgm.Where((KeyValuePair<string, AudioClip> bgm) => bgm.Key == clip3.ToString()).Count() > 0)
			{
				continue;
			}
			if (Singleton<ResourceManager>.I.CheckFileExists(clip3.ToString()))
			{
				int version3 = JingleClipPair.TABLE[(int)clip3].version;
				if (TextureDownloader.HasKey(clip3.ToString()))
				{
					version3 = TextureDownloader.GetVersion(clip3.ToString());
				}
				commands.Add(new LoadCommand(clip3.ToString(), priority, version3));
			}
			else
			{
				commands.Add(new LoadCommand(clip3.ToString(), null, null, priority, firstFlag, false, 0));
			}
		}
	}

	public void PlayBGM(BGMClips clipIndex)
	{
		if (currentBGMFile.Equals(clipIndex.ToString()))
		{
			return;
		}
		AudioClip audioClip = null;
		if (BGMClipPair.TABLE[(int)clipIndex].is_builtin)
		{
			audioClip = (AudioClip)Resources.Load("Sound/BGM/" + clipIndex);
		}
		else
		{
			string text = clipIndex.ToString();
			if (prepared_bgm.ContainsKey(text))
			{
				audioClip = prepared_bgm[text];
			}
			else
			{
				ResourceHolder resource = Singleton<ResourceManager>.I.GetResource(text);
				if (resource != null && resource.Resource != null)
				{
					audioClip = (AudioClip)resource.Resource;
				}
			}
		}
		if (audioClip == null)
		{
			clipIndex = BGMClipPair.TABLE[(int)clipIndex].fall_back;
			if (currentBGMFile.Equals(clipIndex.ToString()))
			{
				return;
			}
			audioClip = (AudioClip)Resources.Load("Sound/BGM/" + BGMClipPair.TABLE[(int)clipIndex].fall_back);
		}
		if (currentBGM != null)
		{
			if (currentBGM.clip != null)
			{
				Resources.UnloadAsset(currentBGM.clip);
				currentBGM.clip = null;
			}
			UnityEngine.Object.Destroy(currentBGM.gameObject);
			currentBGM = null;
		}
		currentBGMFile = clipIndex.ToString();
		currentBGM = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load("Prefabs/Sound/BGM"))).GetComponent<AudioSource>();
		currentBGM.transform.parent = base.transform;
		currentBGM.clip = audioClip;
		currentBGM.Play();
		SetBGMVolume(currentBGMVolume);
		BGM_Config_Controll();
	}

	public static AudioClip GetClipOnlyResources(string path)
	{
		AudioClip value = null;
		if (ClipDict.TryGetValue(path, out value))
		{
			return value;
		}
		value = Resources.Load(path) as AudioClip;
		if (value != null)
		{
			ClipDict.Add(path, value);
		}
		return value;
	}

	public static AudioClip GetClip(SEParameter param, string path)
	{
		AudioClip value = null;
		if (ClipDict.TryGetValue(path, out value))
		{
			return value;
		}
		if (param == null)
		{
			return null;
		}
		value = param.GetClip(path);
		if (value != null)
		{
			ClipDict.Add(path, value);
		}
		return value;
	}

	public static IEnumerator SoundAsyncLoadExec()
	{
		Debug.LogWarning("SoundAsyncLoadExec 1");
		do
		{
			yield return null;
		}
		while (EL_Singleton<SoundManager>.GetInstance() == null);
		DownLoadSoundList();
		do
		{
			yield return null;
		}
		while (!m_DownLoadSoundList && !m_DownLoadSoundListFailed);
		if (!m_DownLoadSoundListFailed)
		{
			if (EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList != null)
			{
				Debug.LogWarning("SoundAsyncLoadExec 2");
				CheckAndDownloadAssetBundle();
				do
				{
					yield return null;
				}
				while (!m_CheckAndDownloadAssetBundle);
			}
			Debug.LogWarning("SoundAsyncLoadExec 3");
			SoundPrepareUIBGM(false);
		}
		else
		{
			SetStreamingAssetList();
			SoundPrepareUIBGM(true);
		}
		do
		{
			yield return null;
		}
		while (!m_SoundPrepareUIBGM);
		Debug.LogWarning("SoundAsyncLoadExec 4");
		SoundAsyncLoadFinish = true;
	}

	public static void CheckAndDownloadAssetBundle()
	{
		m_CheckAndDownloadAssetBundle = false;
		Singleton<ResourceManager>.I.CheckAndDownloadAssetBundle(ResourceLoader.PRIORITY.SOUND, EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList, () =>
		{
			m_CheckAndDownloadAssetBundle = true;
		}, true);
	}

	public static void SoundPrepareUIBGM(bool firstFlag)
	{
		m_SoundPrepareUIBGM = false;
		EL_Singleton<SoundManager>.GetInstance().PrepareUIBGM(firstFlag, () =>
		{
			Debug.LogWarning("SoundPrepareUIBGM");
			m_SoundPrepareUIBGM = true;
		});
	}

	public static void DownLoadSoundList()
	{
		m_DownLoadSoundList = false;
		m_DownLoadSoundListFailed = false;
		Debug.LogWarning("ResourceManager.I.DownloadSoundAssetList " + EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList);
		if (EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList != null)
		{
			Debug.LogWarning("ResourceManager.I.DownloadSoundAssetList " + EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList.Count);
		}
		EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList = null;
		Singleton<HTTPRequest2>.I.RequestAPI("/user/assetlist", (UserAssetListModel userAssetList) =>
		{
			if (!userAssetList.IsError())
			{
				EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList = userAssetList.downloadSoundList;
			}
			m_DownLoadSoundList = true;
			m_DownLoadSoundListFailed = false;
		}, () =>
		{
			m_DownLoadSoundList = true;
			m_DownLoadSoundListFailed = true;
		}, null, false);
	}

	public static void SetStreamingAssetList()
	{
		AssetBundleModel assetBundleModel = null;
		EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList = new List<AssetBundleModel>();
		for (int i = 0; i < 15; i++)
		{
			BGMClipPair bGMClipPair = BGMClipPair.TABLE[i];
			if (!bGMClipPair.is_builtin)
			{
				assetBundleModel = new AssetBundleModel();
				assetBundleModel.name = ((BGMClips)i).ToString();
				assetBundleModel.version = 0;
				EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList.Add(assetBundleModel);
			}
		}
		for (int j = 0; j < 432; j++)
		{
			SEClipPair sEClipPair = SEClipPair.TABLE[j];
			if (!sEClipPair.is_builtin)
			{
				assetBundleModel = new AssetBundleModel();
				assetBundleModel.name = ((SEClips)j).ToString();
				assetBundleModel.version = 0;
				EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList.Add(assetBundleModel);
			}
		}
		for (int k = 0; k < 6; k++)
		{
			JingleClipPair jingleClipPair = JingleClipPair.TABLE[k];
			if (!jingleClipPair.is_builtin)
			{
				assetBundleModel = new AssetBundleModel();
				assetBundleModel.name = ((JingleClips)k).ToString();
				assetBundleModel.version = 0;
				EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList.Add(assetBundleModel);
			}
		}
	}

	public static bool CheckStreamingAssetList()
	{
		foreach (AssetBundleModel downloadSoundAsset in EL_Singleton<SoundManager>.GetInstance().DownloadSoundAssetList)
		{
			if (Singleton<ResourceManager>.I.CheckResource(downloadSoundAsset.name))
			{
				return false;
			}
		}
		return true;
	}
}
