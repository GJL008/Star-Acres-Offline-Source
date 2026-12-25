using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class CharacterAnimeManager : MonoBehaviour
{
	public enum ToolAnimeType
	{
		Front = 0,
		Back = 1,
		Both = 2
	}

	private struct TOOL_ANIME_DEF
	{
		public readonly string ToolName;

		public readonly string AnimeName;

		public readonly ToolAnimeType Type;

		public TOOL_ANIME_DEF(string toolName, string animeName, ToolAnimeType type = ToolAnimeType.Both)
		{
			ToolName = toolName;
			AnimeName = animeName;
			Type = type;
		}
	}

	public class CALLBACK_INFO
	{
		public int animeFrame;

		public Action action;

		public CALLBACK_INFO(int frame_, Action action_)
		{
			animeFrame = frame_;
			action = action_;
		}
	}

	private struct SyncSpecificPartKey
	{
		public string spriteAnimeName;

		public Accessory.SpecificPartType partType;
	}

	private class SyncSpecificPartKeyComparer : IEqualityComparer<SyncSpecificPartKey>
	{
		public bool Equals(SyncSpecificPartKey x, SyncSpecificPartKey y)
		{
			return x.partType == y.partType && x.spriteAnimeName == y.spriteAnimeName;
		}

		public int GetHashCode(SyncSpecificPartKey obj)
		{
			return obj.partType.GetHashCode() ^ obj.spriteAnimeName.GetHashCode();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_GetOptionAnimeInfo_003Ec__Iterator3E : IEnumerator, IDisposable, IEnumerable, IEnumerable<KeyValuePair<exSpriteAnimation, string[]>>, IEnumerator<KeyValuePair<exSpriteAnimation, string[]>>
	{
		internal CharaAnime anime;

		internal Dictionary<exSpriteAnimation, string[]> _003CanimeTable_003E__0;

		internal Dictionary<exSpriteAnimation, string[]>.Enumerator _003C_0024s_131_003E__1;

		internal KeyValuePair<exSpriteAnimation, string[]> _003Cobj2animes_003E__2;

		internal int _0024PC;

		internal KeyValuePair<exSpriteAnimation, string[]> _0024current;

		internal CharaAnime _003C_0024_003Eanime;

		internal CharacterAnimeManager _003C_003Ef__this;

		KeyValuePair<exSpriteAnimation, string[]> IEnumerator<KeyValuePair<exSpriteAnimation, string[]>>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CexSpriteAnimation_002Cstring_005B_005D_003E_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private KeyValuePair<exSpriteAnimation, string[]> System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CexSpriteAnimation_002Cstring_005B_005D_003E_003E_002Eget_Current()
		{
			return _0024current;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<exSpriteAnimation, string[]>>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<KeyValuePair<exSpriteAnimation, string[]>> IEnumerable<KeyValuePair<exSpriteAnimation, string[]>>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref _0024PC, 0, -2) == -2)
			{
				return this;
			}
			return new _003C_GetOptionAnimeInfo_003Ec__Iterator3E
			{
				_003C_003Ef__this = _003C_003Ef__this,
				anime = _003C_0024_003Eanime
			};
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			bool flag = false;
			switch (num)
			{
			case 0u:
				if (!_003C_003Ef__this.optionAnimeTable.TryGetValue(anime, out _003CanimeTable_003E__0))
				{
					goto default;
				}
				_003C_0024s_131_003E__1 = _003CanimeTable_003E__0.GetEnumerator();
				num = 4294967293u;
				goto case 1u;
			case 1u:
				try
				{
					switch (num)
					{
					default:
						if (_003C_0024s_131_003E__1.MoveNext())
						{
							_003Cobj2animes_003E__2 = _003C_0024s_131_003E__1.Current;
							_0024current = _003Cobj2animes_003E__2;
							_0024PC = 1;
							flag = true;
							goto IL_00cc;
						}
						break;
					}
				}
				finally
				{
					if (!flag)
					{
						((IDisposable)_003C_0024s_131_003E__1).Dispose();
					}
				}
				_0024PC = -1;
				goto default;
			default:
				{
					return false;
				}
				IL_00cc:
				return true;
			}
		}

		[DebuggerHidden]
		public void Dispose()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 1u:
				try
				{
					break;
				}
				finally
				{
					((IDisposable)_003C_0024s_131_003E__1).Dispose();
				}
			case 0u:
				break;
			}
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const int WalkToEyeWalkPersent = 20;

	private const int GLAD_SE_BEGIN = 0;

	private const int GLAD_SE_END = 5;

	[SerializeField]
	private TargetCameraType targetCameraType;

	private exSpriteAnimation spriteAnime;

	private exSprite sprite;

	private Character chara;

	private CharacterAccessoryManager accessoryManager;

	private CharacterLayer characterLayer;

	private Character.DIRECTION beforeDirection = Character.DIRECTION.Right;

	private CharaAnime anime;

	private exSpriteAnimState animeState;

	private exSpriteAnimState accessoryAnimeState;

	private int animeRepeat = -1;

	private Action onPlayCompleted;

	private int beforeAnimeFrame = -1;

	private int beforeFrameCount = -1;

	private static readonly Dictionary<CharaAnime, string[]> anime2names;

	private Dictionary<CharaAnime, Dictionary<exSpriteAnimation, string[]>> optionAnimeTable = new Dictionary<CharaAnime, Dictionary<exSpriteAnimation, string[]>>();

	private Dictionary<exSpriteAnimation, List<CharaAnime>> obj2optionAnime = new Dictionary<exSpriteAnimation, List<CharaAnime>>();

	private static readonly Dictionary<string, List<KeyValuePair<CharaAnime, string[]>>> option2anime;

	private Dictionary<string, Color> toolColorSpecific = new Dictionary<string, Color>();

	private List<exSpriteAnimation> playingToolAnime = new List<exSpriteAnimation>();

	private static readonly Dictionary<CharaAnime, List<TOOL_ANIME_DEF>> anime2toolAnimeDef;

	private Dictionary<int, Action> callbackTable = new Dictionary<int, Action>();

	private static Dictionary<SyncSpecificPartKey, string> m_SyncSpecificPartsTable;

	private Dictionary<SyncSpecificPartKey, exSprite> m_CacheSyncSpecificSprite = new Dictionary<SyncSpecificPartKey, exSprite>(new SyncSpecificPartKeyComparer());

	[SerializeField]
	private exSprite nail;

	[SerializeField]
	private LegacyParticleEmitter jidandaParticle;

	[SerializeField]
	public GameObject shadow;

	[SerializeField]
	private exSprite mabuta;

	[SerializeField]
	private bool skipShadow;

	private static readonly Dictionary<CharaAnime, Dictionary<int, SoundManager.SE>> soundDefTable;

	public static bool PlayRunningSE;

	public CharaAnime CurrentAnime
	{
		get
		{
			return anime;
		}
	}

	public exSpriteAnimation exSpriteAnime
	{
		get
		{
			return spriteAnime;
		}
	}

	public Character.DIRECTION Direction
	{
		get
		{
			return chara.Direction;
		}
	}

	static CharacterAnimeManager()
	{
		anime2names = new Dictionary<CharaAnime, string[]>();
		option2anime = new Dictionary<string, List<KeyValuePair<CharaAnime, string[]>>>();
		anime2toolAnimeDef = new Dictionary<CharaAnime, List<TOOL_ANIME_DEF>>();
		m_SyncSpecificPartsTable = new Dictionary<SyncSpecificPartKey, string>(new SyncSpecificPartKeyComparer());
		soundDefTable = new Dictionary<CharaAnime, Dictionary<int, SoundManager.SE>>();
		PlayRunningSE = false;
		_RegisterAnime(CharaAnime.Wait, "waitflont", "waitback");
		_RegisterAnime(CharaAnime.Walk, "walk", "backwalk");
		_RegisterAnime(CharaAnime.EyeWalk, "eyewalk", "backwalk");
		_RegisterAnime(CharaAnime.Run, "runFront_01", "runBack_01");
		_RegisterAnime(CharaAnime.Tumble, "tumbleFront_00", "tumbleBack_00");
		_RegisterAnime(CharaAnime.Tumble1, "tumbleFront_01", "tumbleBack_01");
		_RegisterAnime(CharaAnime.Tumble2, "tumbleFront_02", "tumbleBack_02");
		_RegisterAnime(CharaAnime.SleepBegin, "sleepBegin_01");
		_RegisterAnime(CharaAnime.SleepEnd, "sleepEnd_01");
		_RegisterAnime(CharaAnime.SleepChairBegin, "sleepChairBegin_01");
		_RegisterAnime(CharaAnime.SleepChairEnd, "sleepChairEnd_01");
		_RegisterAnime(CharaAnime.Sleeping, "sleeping_01");
		_RegisterAnime(CharaAnime.FarmCare, "farmCare_01");
		_RegisterAnime(CharaAnime.Watering, "watering");
		_RegisterAnime(CharaAnime.WateringLong, "wateringlong");
		_RegisterAnime(CharaAnime.WateringRepeat, "wateringrepeat");
		_RegisterAnime(CharaAnime.Pickaxe, "destroy");
		_RegisterAnime(CharaAnime.PickaxeNoSE, "destroy");
		_RegisterAnime(CharaAnime.Kuwa, "destroy");
		_RegisterAnime(CharaAnime.Hammer, "build_02");
		_RegisterAnime(CharaAnime.Food, "foodbase");
		_RegisterAnime(CharaAnime.Chop, "chop_02");
		_RegisterAnime(CharaAnime.Glad, "glad_01");
		_RegisterAnime(CharaAnime.GladMute, "glad_01");
		_RegisterAnime(CharaAnime.Angry, "angry");
		_RegisterAnime(CharaAnime.ShortAngry, "shortangry");
		_RegisterAnime(CharaAnime.Surprise, "surprise_01");
		_RegisterAnime(CharaAnime.Jump1, "jumpFront01", "jumpBack01");
		_RegisterAnime(CharaAnime.Jump2, "jumpFront02", "jumpBack02");
		_RegisterAnime(CharaAnime.Jump3, "jumpFront03", "jumpBack03");
		_RegisterAnime(CharaAnime.Sit, "sit");
		_RegisterAnime(CharaAnime.Sitdown, "sitdown");
		_RegisterAnime(CharaAnime.Situp, "situp");
		_RegisterAnime(CharaAnime.Dive, "diveFront", "diveBack");
		_RegisterAnime(CharaAnime.Smoked, "smoked");
		_RegisterAnime(CharaAnime.FishingStart, "FishingStart");
		_RegisterAnime(CharaAnime.FishingWait, "FishingWait2");
		_RegisterAnime(CharaAnime.Fishing, "Fishing");
		_RegisterAnime(CharaAnime.Crouch, "crouch");
		_RegisterAnime(CharaAnime.SleepingOpenEye, "sleepingOpenEye_01");
		_RegisterAnime(CharaAnime.FishingFailed, "FishingFailed");
		_RegisterAnime(CharaAnime.FishingSuccess, "FishingSuccess");
		_RegisterAnime(CharaAnime.FishingSuccessWait, "FishingSuccessWait");
		_RegisterAnime(CharaAnime.FishingCatch, "FishingCatch");
		_RegisterAnime(CharaAnime.FishingCatch2, "FishingCatch2");
		_RegisterAnime(CharaAnime.FishingCatching, "FishingCatching");
		_RegisterAnime(CharaAnime.Drum, "drum_body");
		_RegisterAnime(CharaAnime.DrumNoTool, "drum_body");
		_RegisterAnime(CharaAnime.DrumSet_HH, "drumset_hh_body");
		_RegisterAnime(CharaAnime.DrumSet_HHSN, "drumset_hhsn_body");
		_RegisterAnime(CharaAnime.DrumSet_Move, "drumset_move_body");
		_RegisterAnime(CharaAnime.DrumSet_Fill, "drumset_Fill_body");
		_RegisterAnime(CharaAnime.DrumSet_Flam, "drumset_Flam_body");
		_RegisterAnime(CharaAnime.DrumSet_Pause, "drumset_Pause_body");
		_RegisterAnime(CharaAnime.RepairRod, "repair");
		_RegisterAnime(CharaAnime.FishWait, "fishWait");
		_RegisterAnime(CharaAnime.Heartbroken, "waitflont");
		_RegisterAnime(CharaAnime.HalfSitting, "halfSittingFront", "halfSittingBack");
		_RegisterAnime(CharaAnime.Turn, "turn");
		_RegisterAnime(CharaAnime.Sit2, "sit", "sitback");
		_RegisterAnime(CharaAnime.Sitdown2, "sitdown", "sitdownback");
		_RegisterAnime(CharaAnime.Situp2, "situp", "situpback");
		_RegisterAnime(CharaAnime.GladMute2, "glad_01", "glad_back_01");
		_RegisterAnime(CharaAnime.Gathering, "gathering");
		_RegisterAnime(CharaAnime.GatheringFast, "gathering_fast");
		_RegisterAnime(CharaAnime.HammerNoTool, "build_02");
		_RegisterAnime(CharaAnime.HeartbrokenWalk, "walk", "backwalk");
		_RegisterAnime(CharaAnime.Kine, "kine");
		_RegisterAnime(CharaAnime.Kone, "pickupAndPut");
		_RegisterAnime(CharaAnime.FastDrumNoTool, "drum_body_fast");
		_RegisterAnime(CharaAnime.FastTurn, "turn_fast");
		_RegisterAnime(CharaAnime.Touch, "touch");
		_RegisterAnime(CharaAnime.Dance, "dance");
		_RegisterAnime(CharaAnime.FastDance, "dance_fast");
		_RegisterAnime(CharaAnime.Sing, "sing");
		_RegisterAnime(CharaAnime.Piano, "piano");
		_RegisterAnime(CharaAnime.Heartbroken2, "waitflont", "waitback");
		_RegisterAnime(CharaAnime.SurpriseMute, "surprise_01");
		_RegisterAnime(CharaAnime.SitFront, "sit_front");
		_RegisterAnime(CharaAnime.SitBack, "sit_back");
		_RegisterAnime(CharaAnime.SitSide, "sit_side");
		_RegisterAnime(CharaAnime.Sit3, "sit_front", "sit_back");
		_RegisterAnime(CharaAnime.HalloweenPan, "facility00body");
		_RegisterAnime(CharaAnime.SitSide_ShakeHand, "sit_side_shake_hand");
		_RegisterAnime(CharaAnime.SitSide_WithoutTail, "sit_side");
		_RegisterAnime(CharaAnime.SitSide_ShakeHandWithoutTail, "sit_side_shake_hand");
		_RegisterAnime(CharaAnime.Tamaire, "tamaire_body");
		_RegisterAnime(CharaAnime.GladPose, "glad_pose");
		_RegisterAnime(CharaAnime.SwingDownArms, "swingDownArmFront", "swingDownArmBack");
		_RegisterAnime(CharaAnime.KeepSwingUpArms, "KeepSwingUpArmsFront", "KeepSwingUpArmsBack");
		_RegisterAnime(CharaAnime.TeaPourBegin, "tea_pour_body_begin");
		_RegisterAnime(CharaAnime.TeaPourMiddle, "tea_pour_body_middle");
		_RegisterAnime(CharaAnime.TeaPourEnd, "tea_pour_body_end");
		_RegisterAnime(CharaAnime.SigPose, "sig_pose");
		_RegisterAnime(CharaAnime.SigPoseReserve, "sig_pose_reserve");
		_RegisterAnime(CharaAnime.SitShake, "tea_shake_body");
		_RegisterAnime(CharaAnime.Paint, "paint_back");
		_RegisterAnime(CharaAnime.EatBegin, "eat_body_front_begin");
		_RegisterAnime(CharaAnime.EatMiddle, "eat_body_front_middle");
		_RegisterAnime(CharaAnime.EatEnd, "eat_body_front_end");
		_RegisterAnime(CharaAnime.EatWait, "eat_body_front_wait");
		_RegisterAnime(CharaAnime.BackFlip, "backflip");
		_RegisterAnime(CharaAnime.ShopStop, "shopstop");
		_RegisterAnime(CharaAnime.EatFood, "bbqbaseNonLoop");
		_RegisterAnime(CharaAnime.EatFoodWait, "bbqbaseNonLoop");
		_RegisterAnime(CharaAnime.Ride, "ride");
		_RegisterAnime(CharaAnime.RingBell, "joya");
		_RegisterAnime(CharaAnime.Lay, "lay", "layBack");
		_RegisterAnime(CharaAnime.SwingWoodenHammerBegin, "joyaBegin");
		_RegisterAnime(CharaAnime.SwingWoodenHammer, "joya_pre");
		_RegisterAnime(CharaAnime.SwingWoodenHammerAct, "joya_performance");
		_RegisterAnime(CharaAnime.Rickshaw, "rickshaw_anim");
		_RegisterAnime(CharaAnime.Standby_Rickshaw, "standby_rickshaw");
		_RegisterAnime(CharaAnime.LieProne, "lieprone");
		_RegisterAnime(CharaAnime.Pickup, "pickup");
		_RegisterAnime(CharaAnime.Put, "put");
		_RegisterAnime(CharaAnime.SkiTurnLeft, "ski_turn");
		_RegisterAnime(CharaAnime.SkiTurnRight, "ski_turn");
		_RegisterAnime(CharaAnime.SkiJump, "SkiJump");
		_RegisterAnime(CharaAnime.CrawlFront, "crawlFront");
		_RegisterAnime(CharaAnime.CrawlBack, "crawlBack");
		_RegisterAnime(CharaAnime.TumbleNow, "tumbleNow");
		_RegisterAnime(CharaAnime.SkiLeft, "ski_left");
		_RegisterAnime(CharaAnime.SkiRight, "ski_left");
		_RegisterAnime(CharaAnime.RopeClimbing, "ropeClimbing");
		_RegisterAnime(CharaAnime.TruckThrow, "truck_Base");
		_RegisterAnime(CharaAnime.TruckBegin, "truck_Base_Begin");
		_RegisterAnime(CharaAnime.TruckEnd, "truck_Base_End");
		_RegisterAnime(CharaAnime.JumpWithScoop1, "jumpFront01", "jumpBack01");
		_RegisterAnime(CharaAnime.JumpWithScoop2, "jumpFront02", "jumpBack02");
		_RegisterAnime(CharaAnime.JumpWithScoop3, "jumpFront03", "jumpBack03");
		_RegisterAnime(CharaAnime.ReflectionWaitFront, "waitflont");
		_RegisterAnime(CharaAnime.ReflectionWaitBack, "waitback");
		_RegisterAnime(CharaAnime.ReflectionWalkFront, "walk");
		_RegisterAnime(CharaAnime.ReflectionWalkBack, "backwalk");
		_RegisterAnime(CharaAnime.ReflectionGlad, "glad_01");
		_RegisterAnime(CharaAnime.ReflectionCrouch, "crouch");
		_RegisterAnime(CharaAnime.ReflectionSleepBegin, "sleepBegin_01");
		_RegisterAnime(CharaAnime.ReflectionSleepEnd, "sleepEnd_01");
		_RegisterAnime(CharaAnime.ReflectionSleeping, "sleeping_01");
		_RegisterAnime(CharaAnime.ReflectionSigPose, "sig_pose");
		_RegisterAnime(CharaAnime.ReflectionSigPoseReserve, "sig_pose_reserve");
		_RegisterAnime(CharaAnime.ReflectionJumpFront1, "jumpFront01");
		_RegisterAnime(CharaAnime.ReflectionJumpBack1, "jumpBack01");
		_RegisterAnime(CharaAnime.ReflectionJumpFront2, "jumpFront02");
		_RegisterAnime(CharaAnime.ReflectionJumpBack2, "jumpBack02");
		_RegisterAnime(CharaAnime.ReflectionJumpFront3, "jumpFront03");
		_RegisterAnime(CharaAnime.ReflectionJumpBack3, "jumpBack03");
		_RegisterAnime(CharaAnime.ReflectionHalfSittingBack, "halfSittingBack");
		_RegisterAnime(CharaAnime.FunassyiWaitFront, "FunassyiWaitFront");
		_RegisterAnime(CharaAnime.FunassyiWaitFront_Turn, "FunassyiWaitFrontTurn");
		_RegisterAnime(CharaAnime.FunassyiWaitBack, "FunassyiWaitBack");
		_RegisterAnime(CharaAnime.FunassyiWaitBack_Turn, "FunassyiWaitBackTurn");
		_RegisterAnime(CharaAnime.FunassyiWalkFront, "FunassyiWalkFront");
		_RegisterAnime(CharaAnime.FunassyiWalkFront_Turn, "FunassyiWalkFrontTurn");
		_RegisterAnime(CharaAnime.FunassyiWalkBack, "FunassyiWalkBack");
		_RegisterAnime(CharaAnime.FunassyiWalkBack_Turn, "FunassyiWalkBackTurn");
		_RegisterAnime(CharaAnime.FunassyiRunFront, "FunassyiRunFront");
		_RegisterAnime(CharaAnime.FunassyiRunFront_Turn, "FunassyiRunFrontTurn");
		_RegisterAnime(CharaAnime.FunassyiRunBack, "FunassyiRunBack");
		_RegisterAnime(CharaAnime.FunassyiRunBack_Turn, "FunassyiRunBackTurn");
		_RegisterAnime(CharaAnime.FunassyiJump, "FunassyiJump");
		_RegisterAnime(CharaAnime.FunassyiJump_Turn, "FunassyiJumpTurn");
		_RegisterAnime(CharaAnime.FunassyiPose, "FunassyiPose");
		_RegisterAnime(CharaAnime.FunassyiPose_Turn, "FunassyiPoseTurn");
		_RegisterAnime(CharaAnime.FunassyiHeadBanging, "FunassyiHeadBanging");
		_RegisterAnime(CharaAnime.FunassyiHeadBanging_Turn, "FunassyiHeadBangingTurn");
		_RegisterAnime(CharaAnime.FunassyiJumpNyanko, "FunassyiJumpNyanko");
		_RegisterAnime(CharaAnime.FunassyiPoseNyanko, "FunassyiPoseNyanko");
		_RegisterAnime(CharaAnime.FunassyiHeadBangingNyanko, "FunassyiHeadBangingNyanko");
		_RegisterAnime(CharaAnime.FunassyiJumpNyankoSequence, "FunassyiJumpNyankoSequence");
		_RegisterAnime(CharaAnime.BrideBow, "BrideBow");
		_RegisterAnime(CharaAnime.CatPlay, "catPlay");
		_RegisterAnime(CharaAnime.RainCoat, "raincort");
		_RegisterAnime(CharaAnime.Orihiko, "orihiko");
		_RegisterAnime(CharaAnime.GachaMukPose, "Gachamuku");
		_RegisterAnime(CharaAnime.GachaMukCossack, "Cossack");
		_RegisterAnime(CharaAnime.GachaMukHandclap, "Handclap");
		_RegisterAnime(CharaAnime.Balloon, "balloonCat");
		_RegisterAnime(CharaAnime.HipDance, "HipDance");
		_RegisterAnime(CharaAnime.Facility_BAKERY, "bekary");
		_RegisterAnime(CharaAnime.Facility_DAIRY, "facility00body");
		_RegisterAnime(CharaAnime.Facility_FRYER, "flyer");
		_RegisterAnime(CharaAnime.Facility_FRYERStart, "flyerStart");
		_RegisterAnime(CharaAnime.Facility_SMOKING, "smoked");
		_RegisterAnime(CharaAnime.Facility_GRILL, "grill");
		_RegisterAnime(CharaAnime.Facility_BLENDER, "mixer");
		_RegisterAnime(CharaAnime.Facility_POT, "stewpan");
		_RegisterAnime(CharaAnime.Facility_ICECREAMMAKER, "ice");
		_RegisterAnime(CharaAnime.Facility_ICECREAMMAKERStart, "iceStart");
		_RegisterAnime(CharaAnime.Facility_KITCHEN, "cookingbase");
		_RegisterAnime(CharaAnime.Facility_CAKEOVEN, "ice");
		_RegisterAnime(CharaAnime.Facility_CAKEOVENStart, "iceStart");
		_RegisterAnime(CharaAnime.Facility_TOFUFACTORY, "tofu_main");
		_RegisterAnime(CharaAnime.Facility_STEAMER, "destroy_steamer");
		_RegisterAnime(CharaAnime.Facility_HAMBURGERSHOP, "humMain");
		_RegisterAnime(CharaAnime.Facility_PANCAKESHOP, "pancake");
		_RegisterAnime(CharaAnime.Facility_SMOOTHIE, "smoothie");
		_RegisterAnime(CharaAnime.Facility_FISHBAITFACTORY, "lure");
		_RegisterAnime(CharaAnime.Facility_BREADFACTORY, "breadfactory_nyan");
		_RegisterAnime(CharaAnime.Facility_BBQGRILL, "bbqbase");
		_RegisterAnime(CharaAnime.Facility_SUSHISHOP, "sushi");
		_RegisterAnime(CharaAnime.Facility_SANDWICHFACTORY, "sandwich");
		_RegisterAnime(CharaAnime.Facility_ODENSTAND, "oden");
		_RegisterAnime(CharaAnime.Facility_CHOCOLATEFACTORY, "ChoclateFondueBody");
		_RegisterAnime(CharaAnime.Facility_FLORIST, "floristMain");
		_RegisterAnime(CharaAnime.Facility_SCOOPFACTORY, "breadfactory_nyan");
		_RegisterAnime(CharaAnime.Facility_JEWELRYSTUDIO, "jewelry_studio");
		_RegisterAnime(CharaAnime.Facility_RYOTEI, "Ryoutei");
		_RegisterToolAnime(CharaAnime.Wait, "HandFrontRight", "waitFrontHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Wait, "HandMask", "waitFrontHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.ShopStop, "HandFrontRight", "shopstopHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.ShopStop, "HandMask", "shopstopHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Wait, "HandFrontRight", "waitBackHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Wait, "HandMask", "waitBackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Wait, "Tail", "waitBackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Walk, "HandFrontRight", "walkHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Walk, "HandMask", "walkHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Walk, "HandFrontRight", "backwalkHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Walk, "HandMask", "backwalkHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Walk, "Tail", "backwalkTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.EyeWalk, "HandFrontRight", "walkHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.EyeWalk, "HandMask", "walkHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.EyeWalk, "HandFrontRight", "backwalkHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.EyeWalk, "HandMask", "backwalkHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.EyeWalk, "Tail", "backwalkTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Run, "HandFrontRight", "runFrontHand", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Run, "HandBackLeft", "runFrontHandBackFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Run, "HandMask", "runFrontHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Run, "HandFrontRight", "runBackHand", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Run, "HandMask", "runBackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Run, "Tail", "runBackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "HandBackLeft", "tumbleFrontHandLeft_00", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble, "HandFrontRight", "tumbleFrontHandRight_00", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble, "LegFrontRight", "tumbleFrontLegRight_00", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble, "Head", "tumbleFrontHeadFront_00", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble, "Tail", "tumbleFrontTail_00", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble1, "HandBackLeft", "tumbleFrontHandLeft_01", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble1, "HandFrontRight", "tumbleFrontHandRight_01", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble1, "LegFrontRight", "tumbleFrontLegRight_01", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble1, "Head", "tumbleFrontHeadFront_01", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble1, "Tail", "tumbleFrontTail_01", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble2, "HandBackLeft", "tumbleFrontHandLeft_02", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble2, "HandFrontRight", "tumbleFrontHandRight_02", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble2, "LegFrontRight", "tumbleFrontLegRight_02", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble2, "Head", "tumbleFrontHeadFront_02", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble2, "Tail", "tumbleFrontTail_02", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Tumble, "HandBackLeft", "tumbleBackHandLeft_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "HandFrontRight", "tumbleBackHandRight_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "LegFrontRight", "tumbleBackLegRight_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "HeadBack", "tumbleBackHeadFront_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "Tail", "tumbleBackTail_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble, "HandMask", "tumbleBack_HandBackMask_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "LegMask", "tumbleBackHeadMask_00", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "HandBackLeft", "tumbleBackHandLeft_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "HandFrontRight", "tumbleBackHandRight_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "LegFrontRight", "tumbleBackLegRight_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "HeadBack", "tumbleBackHeadFront_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "Tail", "tumbleBackTail_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble1, "HandMask", "tumbleBack_HandBackMask_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "LegMask", "tumbleBackHeadMask_01", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "HandBackLeft", "tumbleBackHandLeft_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "HandFrontRight", "tumbleBackHandRight_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "LegFrontRight", "tumbleBackLegRight_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "HeadBack", "tumbleBackHeadFront_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "Tail", "tumbleBackTail_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Tumble2, "LegMask", "tumbleBackHeadMask_02", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.SleepBegin, "HandFrontLeft", "sleepHandLeftBegin");
		_RegisterToolAnime(CharaAnime.SleepBegin, "HandFrontRight", "sleepHandRightBegin");
		_RegisterToolAnime(CharaAnime.SleepBegin, "LegFrontLeft", "sleepLegLeftBegin");
		_RegisterToolAnime(CharaAnime.SleepBegin, "LegFrontRight", "sleepLegRightBegin");
		_RegisterToolAnime(CharaAnime.SleepBegin, "HandMask", "sleepBeginHandBackMask_01");
		_RegisterToolAnime(CharaAnime.SleepEnd, "HandFrontLeft", "sleepHandLeftEnd");
		_RegisterToolAnime(CharaAnime.SleepEnd, "HandFrontRight", "sleepHandRightEnd");
		_RegisterToolAnime(CharaAnime.SleepEnd, "LegFrontLeft", "sleepLegLeftEnd");
		_RegisterToolAnime(CharaAnime.SleepEnd, "LegFrontRight", "sleepLegRightEnd");
		_RegisterToolAnime(CharaAnime.SleepEnd, "HandMask", "sleepEndHandBackMask_01");
		_RegisterToolAnime(CharaAnime.SleepChairBegin, "HandFrontLeft", "sleepHandLeftChairBegin");
		_RegisterToolAnime(CharaAnime.SleepChairBegin, "HandFrontRight", "sleepHandRightChairBegin");
		_RegisterToolAnime(CharaAnime.SleepChairBegin, "LegFrontLeft", "sleepLegLeftChairBegin");
		_RegisterToolAnime(CharaAnime.SleepChairBegin, "LegFrontRight", "sleepLegRightChairBegin");
		_RegisterToolAnime(CharaAnime.SleepChairBegin, "HandMask", "sleepChairBeginHandBackMask_01");
		_RegisterToolAnime(CharaAnime.SleepChairEnd, "HandFrontLeft", "sleepHandLeftChairEnd");
		_RegisterToolAnime(CharaAnime.SleepChairEnd, "HandFrontRight", "sleepHandRightChairEnd");
		_RegisterToolAnime(CharaAnime.SleepChairEnd, "LegFrontLeft", "sleepLegLeftChairEnd");
		_RegisterToolAnime(CharaAnime.SleepChairEnd, "LegFrontRight", "sleepLegRightChairEnd");
		_RegisterToolAnime(CharaAnime.SleepChairEnd, "HandMask", "sleepChairEndHandBackMask_01");
		_RegisterToolAnime(CharaAnime.Sleeping, "HandFrontLeft", "sleepingHandLeft");
		_RegisterToolAnime(CharaAnime.Sleeping, "LegFrontLeft", "sleepingLegLeft");
		_RegisterToolAnime(CharaAnime.Sleeping, "HandMask", "sleepingHandBackMask_01");
		_RegisterToolAnime(CharaAnime.SleepingOpenEye, "HandFrontLeft", "sleepingOpenEyeHandLeft");
		_RegisterToolAnime(CharaAnime.SleepingOpenEye, "LegFrontLeft", "sleepingOpenEyeLegLeft");
		_RegisterToolAnime(CharaAnime.SleepingOpenEye, "HandMask", "sleepingOpenEyeHandBackMask_01");
		_RegisterToolAnime(CharaAnime.FarmCare, "HandFrontRight", "farmCareHandFront");
		_RegisterToolAnime(CharaAnime.FarmCare, "HandMask", "farmCareHandBackMask");
		_RegisterToolAnime(CharaAnime.Watering, "HandMask", "wateringHandBackMask");
		_RegisterToolAnime(CharaAnime.Watering, "HandFrontRight", "wateringHandFront");
		_RegisterToolAnime(CharaAnime.Watering, "WateringCan", "wateringcan");
		_RegisterToolAnime(CharaAnime.WateringLong, "HandMask", "wateringlongHandBackMask");
		_RegisterToolAnime(CharaAnime.WateringLong, "HandFrontRight", "wateringlongHandFront");
		_RegisterToolAnime(CharaAnime.WateringLong, "WateringCan", "wateringcanlong");
		_RegisterToolAnime(CharaAnime.WateringRepeat, "HandMask", "wateringrepeatHandBackMask");
		_RegisterToolAnime(CharaAnime.WateringRepeat, "HandFrontRight", "wateringrepeatHandFront");
		_RegisterToolAnime(CharaAnime.WateringRepeat, "WateringCan", "wateringcanrepeat");
		_RegisterToolAnime(CharaAnime.Pickaxe, "DestroyHandRight", "destroyHandRight");
		_RegisterToolAnime(CharaAnime.Pickaxe, "DestroyHandLeft", "destroyHandLeft");
		_RegisterToolAnime(CharaAnime.Pickaxe, "pickax", "pickax");
		_RegisterToolAnime(CharaAnime.Kuwa, "kuwa", "kuwa");
		_RegisterToolAnime(CharaAnime.Kuwa, "DestroyHandRight", "destroyHandRight");
		_RegisterToolAnime(CharaAnime.Kuwa, "DestroyHandLeft", "destroyHandLeft");
		_RegisterToolAnime(CharaAnime.Kine, "HandFrontRight", "kine_HandRight");
		_RegisterToolAnime(CharaAnime.Kine, "HandFrontLeft", "kine_HandLeft");
		_RegisterToolAnime(CharaAnime.Kine, "kine", "kine");
		_RegisterToolAnime(CharaAnime.HeartbrokenWalk, "HandFrontRight", "walkHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.HeartbrokenWalk, "HandMask", "walkHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.HeartbrokenWalk, "HandFrontRight", "backwalkHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.HeartbrokenWalk, "HandMask", "backwalkHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.HeartbrokenWalk, "Tail", "backwalkTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Hammer, "HandFrontRight", "buildHand");
		_RegisterToolAnime(CharaAnime.Hammer, "hamme", "hamme");
		_RegisterToolAnime(CharaAnime.Food, "FoodHand", "foodhand");
		_RegisterToolAnime(CharaAnime.Food, "Food", "food");
		_RegisterToolAnime(CharaAnime.Food, "Rustling", "rustling");
		_RegisterToolAnime(CharaAnime.Chop, "ChopHandRight", "chopHandRight");
		_RegisterToolAnime(CharaAnime.Chop, "ChopHandLeft", "chopHandLeft");
		_RegisterToolAnime(CharaAnime.Chop, "HandMask", "chopHandLeftMask");
		_RegisterToolAnime(CharaAnime.Chop, "ax", "ax");
		_RegisterToolAnime(CharaAnime.Glad, "HandBackLeft", "gladHandLeft");
		_RegisterToolAnime(CharaAnime.Glad, "HandFrontRight", "gladHandRight");
		_RegisterToolAnime(CharaAnime.Glad, "HandMask", "gladHandBackMask");
		_RegisterToolAnime(CharaAnime.Glad, "LegBackLeft", "gladLegLeft");
		_RegisterToolAnime(CharaAnime.Glad, "LegFrontRight", "gladLegRight");
		_RegisterToolAnime(CharaAnime.GladMute, "HandBackLeft", "gladHandLeft");
		_RegisterToolAnime(CharaAnime.GladMute, "HandFrontRight", "gladHandRight");
		_RegisterToolAnime(CharaAnime.GladMute, "HandMask", "gladHandBackMask");
		_RegisterToolAnime(CharaAnime.GladMute, "LegBackLeft", "gladLegLeft");
		_RegisterToolAnime(CharaAnime.GladMute, "LegFrontRight", "gladLegRight");
		_RegisterToolAnime(CharaAnime.Surprise, "HandFrontLeft", "surpriseHandLeft");
		_RegisterToolAnime(CharaAnime.Surprise, "HandFrontRight", "surpriseHandRight");
		_RegisterToolAnime(CharaAnime.Surprise, "LegFrontRight", "surpriseLegRight");
		_RegisterToolAnime(CharaAnime.Jump1, "HandMask", "jumpFront01_HandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump1, "HandFrontRight", "jumpFront01_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump1, "HandBackLeft", "jumpFront01_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump1, "HandFrontRight", "jumpBack01_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump1, "HandBackLeft", "jumpBack01_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump1, "Tail", "jumpBack01_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump2, "HandMask", "jumpFront02_HandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump2, "HandBackLeft", "jumpFront02_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump2, "HandFrontRight", "jumpFront02_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump2, "LegBackLeft", "jumpFront02_LegLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump2, "LegFrontRight", "jumpFront02_LegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump2, "HandFrontRight", "jumpBack02_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump2, "HandBackLeft", "jumpBack02_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump2, "Tail", "jumpBack02_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump3, "HandMask", "jumpFront03_HandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump3, "HandFrontRight", "jumpFront03_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Jump3, "HandFrontRight", "jumpBack03_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Jump3, "Tail", "jumpBack03_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown, "HandMask", "sitdownHandBackMask");
		_RegisterToolAnime(CharaAnime.Sitdown, "HandFrontRight", "sitdownHandFront");
		_RegisterToolAnime(CharaAnime.Sitdown, "LegFrontRight", "sitdownLegFront");
		_RegisterToolAnime(CharaAnime.Situp, "HandFrontRight", "situpHandFront");
		_RegisterToolAnime(CharaAnime.Situp, "LegFrontRight", "situpLegFront");
		_RegisterToolAnime(CharaAnime.Sit, "HandFrontRight", "sitHandFront");
		_RegisterToolAnime(CharaAnime.Sit, "LegFrontRight", "sitLegFront");
		_RegisterToolAnime(CharaAnime.Dive, "HandBackLeft", "diveFront_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Dive, "HandFrontRight", "diveFront_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Dive, "LegFrontRight", "diveFront_LegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Dive, "Head", "diveFront_HeadFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Dive, "Tail", "diveFront_Tail", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Dive, "HandBackLeft", "diveBack_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "HandFrontRight", "diveBack_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "LegFrontRight", "diveBack_LegRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "HeadBack", "diveBack_HeadFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "Tail", "diveBack_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "HandMask", "diveBack_HandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Dive, "LegMask", "diveBack_BackHeadMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Smoked, "Tail", "smokedTail");
		_RegisterToolAnime(CharaAnime.Smoked, "HandFrontRight", "smokedHandFront");
		_RegisterToolAnime(CharaAnime.Smoked, "smokedFan", "smokedFan");
		_RegisterToolAnime(CharaAnime.FishingStart, "FishingHand", "FishingStart_Hand");
		_RegisterToolAnime(CharaAnime.FishingStart, "HandFrontLeft", "FishingStart_HandLeft");
		_RegisterToolAnime(CharaAnime.Fishing, "FishingHand", "Fishing_HandL");
		_RegisterToolAnime(CharaAnime.FishingFailed, "FishingHand", "FishingFailed_HandL");
		_RegisterToolAnime(CharaAnime.FishingSuccess, "FishingHand", "FishingSuccess_Hand");
		_RegisterToolAnime(CharaAnime.FishingSuccessWait, "FishingHand", "FishingSuccessWait_Hand");
		_RegisterToolAnime(CharaAnime.FishingCatch, "FishingHand", "FishingCatch_HandL");
		_RegisterToolAnime(CharaAnime.FishingCatch2, "FishingHand", "FishingCatch2_HandL");
		_RegisterToolAnime(CharaAnime.FishingCatching, "FishingHand", "FishingCatching_HandL");
		_RegisterToolAnime(CharaAnime.Fishing, "FishingHandR", "Fishing_HandR");
		_RegisterToolAnime(CharaAnime.FishingFailed, "FishingHandR", "FishingFailed_HandR");
		_RegisterToolAnime(CharaAnime.FishingFailed, "LegFrontLeft", "FishingFailed_LegFront");
		_RegisterToolAnime(CharaAnime.FishingFailed, "LegBackRight", "FishingFailed_LegBack");
		_RegisterToolAnime(CharaAnime.FishingCatch, "FishingHandR", "FishingCatch_HandR");
		_RegisterToolAnime(CharaAnime.FishingCatch2, "FishingHandR", "FishingCatch2_HandR");
		_RegisterToolAnime(CharaAnime.FishingCatching, "FishingHandR", "FishingCatching_HandR");
		_RegisterToolAnime(CharaAnime.FishWait, "FishingHand", "fishWaitHandR");
		_RegisterToolAnime(CharaAnime.FishWait, "FishingHandR", "fishWaitHandL");
		_RegisterToolAnime(CharaAnime.Crouch, "HandFrontRight", "crouch_Hand");
		_RegisterToolAnime(CharaAnime.Drum, "BachiLeft", "BachiLeft");
		_RegisterToolAnime(CharaAnime.Drum, "BachiRight", "BachiRight");
		_RegisterToolAnime(CharaAnime.Drum, "HandFrontLeft", "drum_leftHand");
		_RegisterToolAnime(CharaAnime.Drum, "HandBackRight", "drum_rightHand");
		_RegisterToolAnime(CharaAnime.DrumNoTool, "HandFrontLeft", "drum_leftHand");
		_RegisterToolAnime(CharaAnime.DrumNoTool, "HandBackRight", "drum_rightHand");
		_RegisterToolAnime(CharaAnime.RepairRod, "FishingHand", "repairLeftHand");
		_RegisterToolAnime(CharaAnime.RepairRod, "FishingHandR", "repairRightHand");
		_RegisterToolAnime(CharaAnime.RepairRod, "repairRod", "repairPole");
		_RegisterToolAnime(CharaAnime.Heartbroken, "HandMask", "waitFrontHandBackMask");
		_RegisterToolAnime(CharaAnime.Heartbroken, "HandFrontRight", "waitFrontHandFront");
		_RegisterToolAnime(CharaAnime.HalfSitting, "HandFrontRight", "halfSittingFrontHandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.HalfSitting, "LegFrontRight", "halfSittingFrontLegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.HalfSitting, "Tail", "halfSittingBackShippo", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Turn, "HandFrontRight", "turn_HandFront");
		_RegisterToolAnime(CharaAnime.FastTurn, "HandFrontRight", "turn_fast_HandFront");
		_RegisterToolAnime(CharaAnime.Sit2, "HandFrontRight", "sitHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sit2, "LegFrontRight", "sitLegFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sit2, "HandFrontRight", "sitbackHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sit2, "LegFrontRight", "sitbackLegFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sit2, "Tail", "sitbackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sit2, "HandMask", "sitbackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown2, "HandMask", "sitdownbackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown2, "LegFrontRight", "sitdownbackLegFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown2, "HandFrontRight", "sitdownbackHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown2, "Tail", "sitdownbackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sitdown2, "HandFrontRight", "sitdownHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sitdown2, "LegFrontRight", "sitdownLegFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Situp2, "HandMask", "situpbackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Situp2, "LegFrontRight", "situpbackLegFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Situp2, "HandFrontRight", "situpbackHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Situp2, "Tail", "situpbackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Situp2, "HandMask", "situpbackHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Situp2, "HandFrontRight", "situpHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Situp2, "LegFrontRight", "situpLegFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandBackLeft", "gladHandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandFrontRight", "gladHandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandMask", "gladHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "LegBackLeft", "gladLegLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "LegFrontRight", "gladLegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandBackLeft", "glad_back_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandFrontRight", "glad_back_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.GladMute2, "HandMask", "glad_back_Mask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.GladMute2, "Tail", "glad_back_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Gathering, "kumade", "kumade", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Gathering, "kumade", "kumade", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Gathering, "HandMask", "sand_kumaHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Gathering, "HandMask", "sand_kumaHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Gathering, "LegFrontRight", "sand_kumaLegFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Gathering, "LegFrontRight", "sand_kumaLegFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Gathering, "HandFrontRight", "sand_te", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Gathering, "HandFrontRight", "sand_te", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.GatheringFast, "kumade", "kumade_fast", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GatheringFast, "kumade", "kumade_fast", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.GatheringFast, "HandFrontRight", "sand_te_fast", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.GatheringFast, "HandFrontRight", "sand_te_fast", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.HammerNoTool, "HandFrontRight", "buildHand");
		_RegisterToolAnime(CharaAnime.Kone, "HandFrontRight", "koneHandFront");
		_RegisterToolAnime(CharaAnime.Kone, "Tail", "koneTail");
		_RegisterToolAnime(CharaAnime.Touch, "HandFrontRight", "touch_HandFront");
		_RegisterToolAnime(CharaAnime.Touch, "Tail", "touch_Tail");
		_RegisterToolAnime(CharaAnime.FastDrumNoTool, "HandFrontLeft", "drum_leftHand_fast");
		_RegisterToolAnime(CharaAnime.FastDrumNoTool, "HandBackRight", "drum_rightHand_fast");
		_RegisterToolAnime(CharaAnime.Dance, "HandFrontLeft", "dance_handback");
		_RegisterToolAnime(CharaAnime.Dance, "HandFrontRight", "dance_handfront");
		_RegisterToolAnime(CharaAnime.FastDance, "HandFrontLeft", "dance_fast_handback");
		_RegisterToolAnime(CharaAnime.FastDance, "HandFrontRight", "dance_fast_handfront");
		_RegisterToolAnime(CharaAnime.Sing, "HandFrontLeft", "singHandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sing, "HandFrontLeft", "singHandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sing, "HandFrontRight", "singHandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sing, "HandFrontRight", "singHandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Piano, "HandFrontRight", "pianoHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Piano, "HandFrontRight", "pianoHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Piano, "Tail", "pianoTail", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Piano, "Tail", "pianoTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Heartbroken2, "HandMask", "waitFrontHandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Heartbroken2, "HandFrontRight", "waitFrontHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Heartbroken2, "HandMask", "waitBackHandBackMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Heartbroken2, "HandFrontRight", "waitBackHandFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Heartbroken2, "Tail", "waitBackTail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.DrumSet_HH, "LegFrontLeft", "drumset_hh_legfront");
		_RegisterToolAnime(CharaAnime.DrumSet_HH, "DrumSetStickLeft", "drumset_hh_stl");
		_RegisterToolAnime(CharaAnime.DrumSet_HH, "DrumSetStickRight", "drumset_hh_str");
		_RegisterToolAnime(CharaAnime.DrumSet_HH, "HandFrontLeft", "drumset_hh_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_HH, "HandBackRight", "drumset_hh_ter");
		_RegisterToolAnime(CharaAnime.DrumSet_HHSN, "DrumSetStickLeft", "drumset_hhsn_stl");
		_RegisterToolAnime(CharaAnime.DrumSet_HHSN, "DrumSetStickRight", "drumset_hhsn_str");
		_RegisterToolAnime(CharaAnime.DrumSet_HHSN, "HandFrontLeft", "drumset_hhsn_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_HHSN, "HandBackRight", "drumset_hhsn_ter");
		_RegisterToolAnime(CharaAnime.DrumSet_Move, "DrumSetStickLeft", "drumset_move_stl");
		_RegisterToolAnime(CharaAnime.DrumSet_Move, "DrumSetStickRight", "drumset_move_str");
		_RegisterToolAnime(CharaAnime.DrumSet_Move, "HandFrontLeft", "drumset_move_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_Move, "HandBackRight", "drumset_move_ter");
		_RegisterToolAnime(CharaAnime.DrumSet_Fill, "HandMask", "drumset_Fill_Mask");
		_RegisterToolAnime(CharaAnime.DrumSet_Fill, "DrumSetStickRight", "drumset_Fill_str");
		_RegisterToolAnime(CharaAnime.DrumSet_Fill, "HandFrontLeft", "drumset_Fill_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_Fill, "HandBackRight", "drumset_Fill_ter");
		_RegisterToolAnime(CharaAnime.DrumSet_Fill, "DrumSetStickLeft", "drumset_Fill_stl");
		_RegisterToolAnime(CharaAnime.DrumSet_Flam, "HandMask", "drumset_Flam_Mask");
		_RegisterToolAnime(CharaAnime.DrumSet_Flam, "DrumSetStickRight", "drumset_Flam_str");
		_RegisterToolAnime(CharaAnime.DrumSet_Flam, "HandFrontLeft", "drumset_Flam_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_Flam, "HandBackRight", "drumset_Flam_ter");
		_RegisterToolAnime(CharaAnime.DrumSet_Flam, "DrumSetStickLeft", "drumset_Flam_stl");
		_RegisterToolAnime(CharaAnime.SurpriseMute, "HandFrontLeft", "surpriseHandLeft");
		_RegisterToolAnime(CharaAnime.SurpriseMute, "HandFrontRight", "surpriseHandRight");
		_RegisterToolAnime(CharaAnime.SurpriseMute, "LegFrontRight", "surpriseLegRight");
		_RegisterToolAnime(CharaAnime.DrumSet_Pause, "DrumSetStickLeft", "drumset_Pause_stl");
		_RegisterToolAnime(CharaAnime.DrumSet_Pause, "DrumSetStickRight", "drumset_Pause_str");
		_RegisterToolAnime(CharaAnime.DrumSet_Pause, "HandFrontLeft", "drumset_Pause_tel");
		_RegisterToolAnime(CharaAnime.DrumSet_Pause, "HandBackRight", "drumset_Pause_ter");
		_RegisterToolAnime(CharaAnime.SitFront, "LegFrontLeft", "sit_front_leg_left");
		_RegisterToolAnime(CharaAnime.SitFront, "LegFrontRight", "sit_front_leg_right");
		_RegisterToolAnime(CharaAnime.SitFront, "HandFrontLeft", "sit_frontBodyHandFront");
		_RegisterToolAnime(CharaAnime.SitBack, "Body", "sit_back_body");
		_RegisterToolAnime(CharaAnime.SitBack, "Tail", "sit_back_tail");
		_RegisterToolAnime(CharaAnime.SitSide, "HandFrontRight", "sit_side_hand");
		_RegisterToolAnime(CharaAnime.SitSide, "LegFrontRight", "sit_side_leg");
		_RegisterToolAnime(CharaAnime.SitSide, "LegBackLeft", "sit_side_leg_back");
		_RegisterToolAnime(CharaAnime.SitSide, "Tail", "sit_side_tail");
		_RegisterToolAnime(CharaAnime.Sit3, "LegFrontLeft", "sit_front_leg_left", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sit3, "LegFrontRight", "sit_front_leg_right", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sit3, "HandFrontLeft", "sit_frontBodyHandFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Sit3, "Body", "sit_back_body", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Sit3, "Tail", "sit_back_tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.HalloweenPan, "HandFrontLeft", "facility00hand");
		_RegisterToolAnime(CharaAnime.HalloweenPan, "HandBackLeft", "facility00HandBack");
		_RegisterToolAnime(CharaAnime.HalloweenPan, "HandMask", "facility00handBackMask");
		_RegisterToolAnime(CharaAnime.HalloweenPan, "HandFrontRight", "facility00HandFront");
		_RegisterToolAnime(CharaAnime.PickaxeNoSE, "DestroyHandRight", "destroyHandRight");
		_RegisterToolAnime(CharaAnime.PickaxeNoSE, "DestroyHandLeft", "destroyHandLeft");
		_RegisterToolAnime(CharaAnime.PickaxeNoSE, "pickax", "pickax");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHand, "HandFrontRight", "sit_side_hand_shake");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHand, "LegBackLeft", "sit_side_leg_back_shake");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHand, "LegFrontRight", "sit_side_leg_shake");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHand, "Tail", "sit_side_tail_shake");
		_RegisterToolAnime(CharaAnime.SitSide_WithoutTail, "HandFrontRight", "sit_side_hand");
		_RegisterToolAnime(CharaAnime.SitSide_WithoutTail, "LegFrontRight", "sit_side_leg");
		_RegisterToolAnime(CharaAnime.SitSide_WithoutTail, "LegBackLeft", "sit_side_leg_back");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHandWithoutTail, "HandFrontRight", "sit_side_hand_shake");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHandWithoutTail, "LegFrontRight", "sit_side_leg_shake");
		_RegisterToolAnime(CharaAnime.SitSide_ShakeHandWithoutTail, "LegBackLeft", "sit_side_leg_back_shake");
		_RegisterToolAnime(CharaAnime.Tamaire, "LegFrontRight", "tamaire_legfront");
		_RegisterToolAnime(CharaAnime.Tamaire, "HandMask", "tamaire_mask");
		_RegisterToolAnime(CharaAnime.Tamaire, "HandFrontLeft", "tamaire_tel");
		_RegisterToolAnime(CharaAnime.Tamaire, "HandFrontRight", "tamaire_ter");
		_RegisterToolAnime(CharaAnime.Tamaire, "TamaireTama", "tamaire_tm");
		_RegisterToolAnime(CharaAnime.GladPose, "HandBackLeft", "glad_pose_HandLeft");
		_RegisterToolAnime(CharaAnime.GladPose, "HandFrontRight", "glad_pose_HandRight");
		_RegisterToolAnime(CharaAnime.GladPose, "HandMask", "glad_pose_HandBackMask");
		_RegisterToolAnime(CharaAnime.GladPose, "LegBackLeft", "glad_pose_LegLeft");
		_RegisterToolAnime(CharaAnime.GladPose, "LegFrontRight", "glad_pose_LegRight");
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandBackLeft", "swingDownArmFront_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandFrontRight", "swingDownArmFront_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandMask", "swingDownArmFront_HandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandBackLeft", "swingDownArmBack_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandFrontRight", "swingDownArmBack_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "HandMask", "swingDownArmBack_Mask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.SwingDownArms, "Tail", "swingDownArmBack_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandBackLeft", "KeepSwingUpArmsFront_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandFrontRight", "KeepSwingUpArmsFront_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandMask", "KeepSwingUpArmsFront_HandBackMask", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandBackLeft", "KeepSwingUpArmsBack_HandLeft", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandFrontRight", "KeepSwingUpArmsBack_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "HandMask", "KeepSwingUpArmsBack_Mask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.KeepSwingUpArms, "Tail", "KeepSwingUpArmsBack_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.TeaPourBegin, "HandFrontRight", "tea_pour_ter_begin");
		_RegisterToolAnime(CharaAnime.TeaPourBegin, "HandFrontLeft", "tea_pour_tel_begin");
		_RegisterToolAnime(CharaAnime.TeaPourBegin, "HandMask", "tea_mask_body_begin");
		_RegisterToolAnime(CharaAnime.TeaPourMiddle, "HandFrontRight", "tea_pour_ter_middle");
		_RegisterToolAnime(CharaAnime.TeaPourMiddle, "HandFrontLeft", "tea_pour_tel_middle");
		_RegisterToolAnime(CharaAnime.TeaPourEnd, "HandFrontRight", "tea_pour_ter_end");
		_RegisterToolAnime(CharaAnime.TeaPourEnd, "HandFrontLeft", "tea_pour_tel_end");
		_RegisterToolAnime(CharaAnime.TeaPourEnd, "HandMask", "tea_mask_body_end");
		_RegisterToolAnime(CharaAnime.SigPose, "HandFrontRight", "sig_pose_front");
		_RegisterToolAnime(CharaAnime.SigPose, "HandBackLeft", "sig_pose_back");
		_RegisterToolAnime(CharaAnime.SigPose, "HandMask", "sig_pose_mask");
		_RegisterToolAnime(CharaAnime.SigPoseReserve, "HandFrontRight", "sig_pose_reserve_front");
		_RegisterToolAnime(CharaAnime.SigPoseReserve, "HandBackLeft", "sig_pose_reserve_back");
		_RegisterToolAnime(CharaAnime.SitShake, "HandFrontLeft", "tea_shake_tel");
		_RegisterToolAnime(CharaAnime.SitShake, "HandFrontRight", "tea_shake_ter");
		_RegisterToolAnime(CharaAnime.SitShake, "HandMask", "tea_shake_mask");
		_RegisterToolAnime(CharaAnime.Paint, "PaintBrush", "paint_back_brush");
		_RegisterToolAnime(CharaAnime.Paint, "HandFrontRight", "paint_back_hand");
		_RegisterToolAnime(CharaAnime.Paint, "Tail", "paint_back_tail");
		_RegisterToolAnime(CharaAnime.EatBegin, "HandFrontRight", "eat_ter_front_begin");
		_RegisterToolAnime(CharaAnime.EatBegin, "HandFrontLeft", "eat_tel_front_begin");
		_RegisterToolAnime(CharaAnime.EatBegin, "HandMask", "eat_mask_front_begin");
		_RegisterToolAnime(CharaAnime.EatEnd, "HandFrontRight", "eat_ter_front_end");
		_RegisterToolAnime(CharaAnime.EatEnd, "HandMask", "eat_mask_front_end");
		_RegisterToolAnime(CharaAnime.EatMiddle, "HandFrontRight", "eat_ter_front_middle");
		_RegisterToolAnime(CharaAnime.EatMiddle, "HandFrontLeft", "eat_tel_front_middle");
		_RegisterToolAnime(CharaAnime.EatMiddle, "HandMask", "eat_mask_front_middle");
		_RegisterToolAnime(CharaAnime.EatWait, "HandFrontRight", "eat_ter_front_wait");
		_RegisterToolAnime(CharaAnime.EatWait, "HandMask", "eat_mask_front_wait");
		_RegisterToolAnime(CharaAnime.EatFood, "HandFrontRight", "bbqteNonLoop");
		_RegisterToolAnime(CharaAnime.EatFood, "Head", "bbqmeNonLoop");
		_RegisterToolAnime(CharaAnime.EatFoodWait, "HandFrontRight", "bbqteWait");
		_RegisterToolAnime(CharaAnime.Ride, "HandFrontLeft", "ride_hand_left");
		_RegisterToolAnime(CharaAnime.Ride, "HandFrontRight", "ride_hand_right");
		_RegisterToolAnime(CharaAnime.Lay, "HandBackLeft", "lay_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Lay, "HandFrontRight", "lay_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Lay, "LegFrontRight", "lay_LegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Lay, "Head", "lay_HeadFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Lay, "HandFrontRight", "layBack_HandRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Lay, "LegFrontRight", "layBack_LegRight", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Lay, "HeadBack", "layBack_HeadFront", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Lay, "Tail", "layBack_Tail", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Lay, "HandMask", "layBack_HeadMask", ToolAnimeType.Back);
		_RegisterToolAnime(CharaAnime.Rickshaw, "HandFrontRight", "rickshaw_handbackfront");
		_RegisterToolAnime(CharaAnime.Rickshaw, "LegFrontRight", "rickshaw_legfront");
		_RegisterToolAnime(CharaAnime.Rickshaw, "HandMask", "rickshaw_handbackmask");
		_RegisterToolAnime(CharaAnime.Standby_Rickshaw, "HandFrontRight", "standby_rickshaw_HandFront");
		_RegisterToolAnime(CharaAnime.Standby_Rickshaw, "LegFrontRight", "standby_rickshaw_LegFront");
		_RegisterToolAnime(CharaAnime.Standby_Rickshaw, "HandMask", "standby_rickshaw_HandBackMask");
		_RegisterToolAnime(CharaAnime.LieProne, "HandBackLeft", "lieprone_HandLeft", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.LieProne, "HandFrontRight", "lieprone_HandRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.LieProne, "LegFrontRight", "lieprone_LegRight", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.LieProne, "Head", "lieprone_HeadFront", ToolAnimeType.Front);
		_RegisterToolAnime(CharaAnime.Pickup, "HandFrontRight", "pickup_HandFront");
		_RegisterToolAnime(CharaAnime.Pickup, "Tail", "pickup_Tail");
		_RegisterToolAnime(CharaAnime.Put, "HandFrontRight", "put_HandFront");
		_RegisterToolAnime(CharaAnime.Put, "Tail", "put_Tail");
		_RegisterToolAnime(CharaAnime.CrawlFront, "HandFrontRight", "crawlFrontHand");
		_RegisterToolAnime(CharaAnime.CrawlFront, "Head", "crawlFrontHead");
		_RegisterToolAnime(CharaAnime.CrawlFront, "LegFrontRight", "crawlFrontLeg");
		_RegisterToolAnime(CharaAnime.CrawlBack, "HandFrontRight", "crawlBackHand");
		_RegisterToolAnime(CharaAnime.CrawlBack, "Tail", "crawlBackTail");
		_RegisterToolAnime(CharaAnime.CrawlBack, "LegFrontRight", "crawlBackLeg");
		_RegisterToolAnime(CharaAnime.RopeClimbing, "Body", "ropeClimbingBody");
		_RegisterToolAnime(CharaAnime.RopeClimbing, "HandBackRight", "ropeClimbingHandBack");
		_RegisterToolAnime(CharaAnime.RopeClimbing, "LegBackRight", "ropeClimbingLegBack");
		_RegisterToolAnime(CharaAnime.RopeClimbing, "Tail", "ropeClimbingTail");
		_RegisterToolAnime(CharaAnime.JumpWithScoop3, "TruckScoop", "truck_Scoop");
		_RegisterToolAnime(CharaAnime.ReflectionWaitFront, "HandFrontRight", "waitFrontHandFront");
		_RegisterToolAnime(CharaAnime.ReflectionWaitFront, "HandMask", "waitFrontHandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionWaitBack, "HandFrontRight", "waitBackHandFront");
		_RegisterToolAnime(CharaAnime.ReflectionWaitBack, "HandMask", "waitBackHandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionWaitBack, "Tail", "waitBackTail");
		_RegisterToolAnime(CharaAnime.ReflectionWalkFront, "HandFrontRight", "walkHandFront");
		_RegisterToolAnime(CharaAnime.ReflectionWalkFront, "HandMask", "walkHandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionWalkBack, "HandFrontRight", "backwalkHandFront");
		_RegisterToolAnime(CharaAnime.ReflectionWalkBack, "HandMask", "backwalkHandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionWalkBack, "Tail", "backwalkTail");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "HandBackLeft", "gladHandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "HandFrontRight", "gladHandRight");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "HandMask", "gladHandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "LegBackLeft", "gladLegLeft");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "LegFrontRight", "gladLegRight");
		_RegisterToolAnime(CharaAnime.ReflectionSleepBegin, "HandFrontLeft", "sleepHandLeftBegin");
		_RegisterToolAnime(CharaAnime.ReflectionSleepBegin, "HandFrontRight", "sleepHandRightBegin");
		_RegisterToolAnime(CharaAnime.ReflectionSleepBegin, "LegFrontLeft", "sleepLegLeftBegin");
		_RegisterToolAnime(CharaAnime.ReflectionSleepBegin, "LegFrontRight", "sleepLegRightBegin");
		_RegisterToolAnime(CharaAnime.ReflectionSleepEnd, "HandFrontLeft", "sleepHandLeftEnd");
		_RegisterToolAnime(CharaAnime.ReflectionSleepEnd, "HandFrontRight", "sleepHandRightEnd");
		_RegisterToolAnime(CharaAnime.ReflectionSleepEnd, "LegFrontLeft", "sleepLegLeftEnd");
		_RegisterToolAnime(CharaAnime.ReflectionSleepEnd, "LegFrontRight", "sleepLegRightEnd");
		_RegisterToolAnime(CharaAnime.ReflectionSleeping, "HandFrontLeft", "sleepingHandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionSleeping, "LegFrontLeft", "sleepingLegLeft");
		_RegisterToolAnime(CharaAnime.ReflectionSigPose, "HandFrontRight", "sig_pose_front");
		_RegisterToolAnime(CharaAnime.ReflectionSigPose, "HandBackLeft", "sig_pose_back");
		_RegisterToolAnime(CharaAnime.ReflectionSigPose, "HandMask", "sig_pose_mask");
		_RegisterToolAnime(CharaAnime.ReflectionSigPoseReserve, "HandFrontRight", "sig_pose_reserve_front");
		_RegisterToolAnime(CharaAnime.ReflectionSigPoseReserve, "HandBackLeft", "sig_pose_reserve_back");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront1, "HandMask", "jumpFront01_HandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront1, "HandFrontRight", "jumpFront01_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront1, "HandBackLeft", "jumpFront01_HandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack1, "HandFrontRight", "jumpBack01_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack1, "HandBackLeft", "jumpBack01_HandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack1, "Tail", "jumpBack01_Tail");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "HandMask", "jumpFront02_HandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "HandBackLeft", "jumpFront02_HandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "HandFrontRight", "jumpFront02_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "LegBackLeft", "jumpFront02_LegLeft");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "LegFrontRight", "jumpFront02_LegRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack2, "HandFrontRight", "jumpBack02_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack2, "HandBackLeft", "jumpBack02_HandLeft");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack2, "Tail", "jumpBack02_Tail");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront3, "HandMask", "jumpFront03_HandBackMask");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront3, "HandFrontRight", "jumpFront03_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack3, "HandFrontRight", "jumpBack03_HandRight");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack3, "Tail", "jumpBack03_Tail");
		_RegisterToolAnime(CharaAnime.ReflectionHalfSittingBack, "Tail", "halfSittingBackShippo");
		_RegisterToolAnime(CharaAnime.FunassyiJumpNyanko, "HandFrontRight", "FunassyiJumpNyankoFrontHand");
		_RegisterToolAnime(CharaAnime.FunassyiJumpNyanko, "LegFrontRight", "FunassyiJumpNyankoFrontLeg");
		_RegisterToolAnime(CharaAnime.FunassyiJumpNyanko, "Head", "FunassyiJumpNyankoHead");
		_RegisterToolAnime(CharaAnime.FunassyiPoseNyanko, "HandFrontRight", "FunassyiPoseNyankoFrontHand");
		_RegisterToolAnime(CharaAnime.FunassyiPoseNyanko, "HandFrontLeft", "FunassyiPoseNyankoBackHand");
		_RegisterToolAnime(CharaAnime.FunassyiPoseNyanko, "LegFrontRight", "FunassyiPoseNyankoFrontLeg");
		_RegisterToolAnime(CharaAnime.FunassyiHeadBangingNyanko, "HandBackLeft", "FunassyiHeadbangingNyankoBackHand");
		_RegisterToolAnime(CharaAnime.FunassyiHeadBangingNyanko, "HandFrontRight", "FunassyiHeadbangingNyankoFrontHand");
		_RegisterToolAnime(CharaAnime.FunassyiHeadBangingNyanko, "LegFrontRight", "FunassyiHeadbangingNyankoFrontLeg");
		_RegisterToolAnime(CharaAnime.FunassyiHeadBangingNyanko, "Head", "FunassyiHeadbangingNyankoHead");
		_RegisterToolAnime(CharaAnime.FunassyiJumpNyankoSequence, "HandFrontRight", "FunassyiJumpNyankoFrontHandSequence");
		_RegisterToolAnime(CharaAnime.FunassyiJumpNyankoSequence, "Head", "FunassyiJumpNyankoHeadSequence");
		_RegisterToolAnime(CharaAnime.BrideBow, "HandFrontRight", "BrideBow_HandFront");
		_RegisterToolAnime(CharaAnime.BrideBow, "HandFrontLeft", "BrideBow_HandBack");
		_RegisterToolAnime(CharaAnime.BrideBow, "LegFrontRight", "BrideBow_LegFront");
		_RegisterToolAnime(CharaAnime.CatPlay, "HandMask", "catPlayHandBackMask");
		_RegisterToolAnime(CharaAnime.CatPlay, "HandFrontRight", "catPlayHandFront");
		_RegisterToolAnime(CharaAnime.CatPlay, "LegFrontLeft", "catPlayLegFront");
		_RegisterToolAnime(CharaAnime.RainCoat, "HandMask", "raincortHandBackMask");
		_RegisterToolAnime(CharaAnime.RainCoat, "HandFrontRight", "raincortHandFront");
		_RegisterToolAnime(CharaAnime.RainCoat, "LegFrontRight", "raincortLegFront");
		_RegisterToolAnime(CharaAnime.RainCoat, "RAINCOAT0", "raincortUmbrellaColor");
		_RegisterToolAnime(CharaAnime.RainCoat, "RAINCOAT1", "raincortUmbrellaWhite");
		_RegisterToolAnime(CharaAnime.RainCoat, "HandFrontLeft", "raincortHandBack");
		_RegisterToolAnime(CharaAnime.Orihiko, "HandFrontRight", "orihikoHandBack");
		_RegisterToolAnime(CharaAnime.Orihiko, "HandMask", "orihikoHandBackMask");
		_RegisterToolAnime(CharaAnime.Orihiko, "HandFrontLeft", "orihikoHandFront");
		_RegisterToolAnime(CharaAnime.Orihiko, "Head", "orihikoKira");
		_RegisterToolAnime(CharaAnime.Orihiko, "LegFrontRight", "orihikoLegFront");
		_RegisterToolAnime(CharaAnime.Orihiko, "Head", "orihikoStar");
		_RegisterToolAnime(CharaAnime.FishingWait, "HandFrontRight", "waitFrontHandFront");
		_RegisterToolAnime(CharaAnime.GachaMukPose, "HandFrontLeft", "GachamukuArmBack");
		_RegisterToolAnime(CharaAnime.GachaMukPose, "HandFrontRight", "GachamukuArmFront");
		_RegisterToolAnime(CharaAnime.GachaMukPose, "Head", "GachamukuHead");
		_RegisterToolAnime(CharaAnime.GachaMukPose, "LegFrontRight", "GachamukuRegFront");
		_RegisterToolAnime(CharaAnime.GachaMukCossack, "HandFrontLeft", "CossackArmFront");
		_RegisterToolAnime(CharaAnime.GachaMukCossack, "Head", "CossackHead");
		_RegisterToolAnime(CharaAnime.GachaMukCossack, "LegFrontLeft", "CossackLegFront");
		_RegisterToolAnime(CharaAnime.GachaMukHandclap, "HandFrontLeft", "HandclapArmBack");
		_RegisterToolAnime(CharaAnime.GachaMukHandclap, "HandFrontRight", "HandclapArmFront");
		_RegisterToolAnime(CharaAnime.GachaMukHandclap, "LegFrontRight", "HandclapLegFront");
		_RegisterToolAnime(CharaAnime.Balloon, "HandFrontRight", "balloonHandRight");
		_RegisterToolAnime(CharaAnime.Balloon, "HandFrontLeft", "balloonHandLeft");
		_RegisterToolAnime(CharaAnime.HipDance, "HandFrontLeft", "HipDanceArmFront");
		_RegisterToolAnime(CharaAnime.HipDance, "Head", "HipDanceHead");
		_RegisterToolAnime(CharaAnime.HipDance, "LegFrontLeft", "HipDanceLegFront");
		_RegisterToolAnime(CharaAnime.HipDance, "Tail", "HipDanceTail");
		_RegisterToolAnime(CharaAnime.Facility_BAKERY, "HandFrontRight", "bekaryHandFront");
		_RegisterToolAnime(CharaAnime.Facility_BAKERY, "Tail", "bekaryTail");
		_RegisterToolAnime(CharaAnime.Facility_BAKERY, "BAKERY0", "bekaryPeel");
		_RegisterToolAnime(CharaAnime.Facility_DAIRY, "HandFrontLeft", "facility00hand");
		_RegisterToolAnime(CharaAnime.Facility_DAIRY, "HandBackLeft", "facility00HandBack");
		_RegisterToolAnime(CharaAnime.Facility_DAIRY, "HandMask", "facility00handBackMask");
		_RegisterToolAnime(CharaAnime.Facility_DAIRY, "HandFrontRight", "facility00HandFront");
		_RegisterToolAnime(CharaAnime.Facility_DAIRY, "DAIRY1", "facility00spatula");
		_RegisterToolAnime(CharaAnime.Facility_FRYER, "HandFrontRight", "flyerHandFront");
		_RegisterToolAnime(CharaAnime.Facility_FRYER, "HandFrontLeft", "flyerHandBack");
		_RegisterToolAnime(CharaAnime.Facility_FRYER, "FRYER0", "flyerNet");
		_RegisterToolAnime(CharaAnime.Facility_FRYERStart, "FRYER0", "flyerNetStart");
		_RegisterToolAnime(CharaAnime.Facility_FRYERStart, "HandFrontLeft", "flyerStartHand");
		_RegisterToolAnime(CharaAnime.Facility_SMOKING, "HandFrontRight", "smokedHandFront");
		_RegisterToolAnime(CharaAnime.Facility_SMOKING, "Tail", "smokedTail");
		_RegisterToolAnime(CharaAnime.Facility_SMOKING, "SMOKING0", "smokedFan");
		_RegisterToolAnime(CharaAnime.Facility_GRILL, "HandFrontLeft", "grillhand");
		_RegisterToolAnime(CharaAnime.Facility_GRILL, "HandMask", "grillhandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_GRILL, "GRILL0", "spatula");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "BlenderLegRight", "mixerFoot");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "HandFrontLeft", "mixerHandFront");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "BLENDER0", "mixerFoot");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "BLENDER1", "mixerPedal");
		_RegisterToolAnime(CharaAnime.Facility_POT, "HandMask", "stewpanHandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_POT, "HandFrontLeft", "stewpanHandFront");
		_RegisterToolAnime(CharaAnime.Facility_POT, "Tail", "stewpanTail");
		_RegisterToolAnime(CharaAnime.Facility_POT, "POT0", "wood");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKER, "ICECREAMMAKER0", "bowl");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKER, "ICECREAMMAKER1", "icehand");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKER, "HandMask", "icehandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKERStart, "ICECREAMMAKER0", "bowlStart");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKERStart, "HandFrontLeft", "icehandStart");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKERStart, "HandMask", "icehandStartBackMask");
		_RegisterToolAnime(CharaAnime.Facility_ICECREAMMAKERStart, "HandFrontRightStart", "icehandStart1");
		_RegisterToolAnime(CharaAnime.Facility_KITCHEN, "HandFrontLeft", "hand_left");
		_RegisterToolAnime(CharaAnime.Facility_KITCHEN, "HandFrontRight", "hand_right");
		_RegisterToolAnime(CharaAnime.Facility_KITCHEN, "KITCHEN2", "potato_back");
		_RegisterToolAnime(CharaAnime.Facility_KITCHEN, "KITCHEN3", "knife");
		_RegisterToolAnime(CharaAnime.Facility_KITCHEN, "KITCHEN4", "potato_flont");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVEN, "CAKEOVEN0", "bowl");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVEN, "CAKEOVEN1", "icehand");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVEN, "HandMask", "icehandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVENStart, "CAKEOVEN0", "bowlStart");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVENStart, "HandFrontLeft", "icehandStart");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVENStart, "HandMask", "icehandStartBackMask");
		_RegisterToolAnime(CharaAnime.Facility_CAKEOVENStart, "HandFrontRightStart", "icehandStart1");
		_RegisterToolAnime(CharaAnime.Facility_TOFUFACTORY, "TofuHandLeft", "tofu_mainHandLeft");
		_RegisterToolAnime(CharaAnime.Facility_TOFUFACTORY, "HandFrontRight", "tofu_mainHandRight");
		_RegisterToolAnime(CharaAnime.Facility_TOFUFACTORY, "LegFrontLeft", "tofu_mainLegLeft");
		_RegisterToolAnime(CharaAnime.Facility_TOFUFACTORY, "TOFUFACTORY0", "bar");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "HandFrontLeft", "destroy_steamer_HandLeft");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "HandFrontRight", "destroy_steamer_HandRight");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "STEAMER0", "kuwa_steamer");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "STEAMER1", "firewood_back");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "STEAMER2", "firewood_flont");
		_RegisterToolAnime(CharaAnime.Facility_STEAMER, "STEAMER3", "firewood_scum");
		_RegisterToolAnime(CharaAnime.Facility_HAMBURGERSHOP, "HAMBURGERSHOP0", "hb");
		_RegisterToolAnime(CharaAnime.Facility_HAMBURGERSHOP, "HAMBURGERSHOP1", "te");
		_RegisterToolAnime(CharaAnime.Facility_HAMBURGERSHOP, "HAMBURGERSHOP2", "hr");
		_RegisterToolAnime(CharaAnime.Facility_HAMBURGERSHOP, "HandFrontLeft", "te_left");
		_RegisterToolAnime(CharaAnime.Facility_PANCAKESHOP, "PANCAKESHOP0", "pancakete");
		_RegisterToolAnime(CharaAnime.Facility_PANCAKESHOP, "PANCAKESHOP0", "kaiten");
		_RegisterToolAnime(CharaAnime.Facility_PANCAKESHOP, "PANCAKESHOP1", "pancakete");
		_RegisterToolAnime(CharaAnime.Facility_PANCAKESHOP, "PANCAKESHOP2", "pancake_hera");
		_RegisterToolAnime(CharaAnime.Facility_SMOOTHIE, "SMOOTHIE0", "smoothie_right");
		_RegisterToolAnime(CharaAnime.Facility_SMOOTHIE, "SMOOTHIE1", "smoothie_left");
		_RegisterToolAnime(CharaAnime.Facility_SMOOTHIE, "SMOOTHIE2", "smoothieAnime");
		_RegisterToolAnime(CharaAnime.Facility_SMOOTHIE, "LegFrontRight", "smoothie_legfront");
		_RegisterToolAnime(CharaAnime.Facility_FISHBAITFACTORY, "HandFrontLeft", "lureHandFront");
		_RegisterToolAnime(CharaAnime.Facility_FISHBAITFACTORY, "Tail", "lureTail");
		_RegisterToolAnime(CharaAnime.Facility_FISHBAITFACTORY, "FISHBAITFACTORY0", "blush");
		_RegisterToolAnime(CharaAnime.Facility_BREADFACTORY, "BREADFACTORY0", "pan");
		_RegisterToolAnime(CharaAnime.Facility_BREADFACTORY, "BREADFACTORY1", "men");
		_RegisterToolAnime(CharaAnime.Facility_BREADFACTORY, "HandFrontRight", "breadfactory_right");
		_RegisterToolAnime(CharaAnime.Facility_BREADFACTORY, "HandFrontLeft", "breadfactory_left");
		_RegisterToolAnime(CharaAnime.Facility_BBQGRILL, "BBQGRILL0", "bbqte");
		_RegisterToolAnime(CharaAnime.Facility_BBQGRILL, "BBQGRILL1", "bbqme");
		_RegisterToolAnime(CharaAnime.Facility_BBQGRILL, "BBQGRILL2", "bbqbq");
		_RegisterToolAnime(CharaAnime.Facility_BBQGRILL, "HandMask", "bbqhandbackmask");
		_RegisterToolAnime(CharaAnime.Facility_SUSHISHOP, "SUSHISHOP0", "ter");
		_RegisterToolAnime(CharaAnime.Facility_SUSHISHOP, "SUSHISHOP1", "tel_Work");
		_RegisterToolAnime(CharaAnime.Facility_SUSHISHOP, "SUSHISHOP2", "net");
		_RegisterToolAnime(CharaAnime.Facility_SUSHISHOP, "SUSHISHOP3", "sya");
		_RegisterToolAnime(CharaAnime.Facility_SUSHISHOP, "SUSHISHOP4", "tel_Wait");
		_RegisterToolAnime(CharaAnime.Facility_SANDWICHFACTORY, "SANDWICHFACTORY0", "sandwich_cheese");
		_RegisterToolAnime(CharaAnime.Facility_SANDWICHFACTORY, "SANDWICHFACTORY1", "sandwich_cheeseBunch");
		_RegisterToolAnime(CharaAnime.Facility_SANDWICHFACTORY, "SANDWICHFACTORY2", "sandwich_handBack");
		_RegisterToolAnime(CharaAnime.Facility_SANDWICHFACTORY, "SANDWICHFACTORY3", "sandwich_handFront");
		_RegisterToolAnime(CharaAnime.Facility_ODENSTAND, "ODENSTAND0", "oden_chikuwa");
		_RegisterToolAnime(CharaAnime.Facility_ODENSTAND, "ODENSTAND1", "oden_chopsticks");
		_RegisterToolAnime(CharaAnime.Facility_ODENSTAND, "HandMask", "odenHandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_ODENSTAND, "HandFrontRight", "odenHandFront");
		_RegisterToolAnime(CharaAnime.Facility_ODENSTAND, "Head", "oden_eyes");
		_RegisterToolAnime(CharaAnime.Facility_CHOCOLATEFACTORY, "HandMask", "ChoclateFondueHandBackMask");
		_RegisterToolAnime(CharaAnime.Facility_CHOCOLATEFACTORY, "LegFrontRight", "ChoclateFondueLegFront");
		_RegisterToolAnime(CharaAnime.Facility_CHOCOLATEFACTORY, "CHOCOLATEFACTORY2", "ChocolateaFondueFork");
		_RegisterToolAnime(CharaAnime.Facility_CHOCOLATEFACTORY, "HandFrontRight", "ChocolateaFondueHandFront");
		_RegisterToolAnime(CharaAnime.Facility_FLORIST, "FLORIST0", "floristFlower");
		_RegisterToolAnime(CharaAnime.Facility_FLORIST, "HandFrontRight", "floristArmFront");
		_RegisterToolAnime(CharaAnime.Facility_FLORIST, "HandBackLeft", "floristArmBack");
		_RegisterToolAnime(CharaAnime.Facility_FLORIST, "LegFrontRight", "floristLegFront");
		_RegisterToolAnime(CharaAnime.Facility_SCOOPFACTORY, "SCOOPFACTORY0", "breadfactory_right");
		_RegisterToolAnime(CharaAnime.Facility_SCOOPFACTORY, "SCOOPFACTORY1", "breadfactory_left");
		_RegisterToolAnime(CharaAnime.Facility_SCOOPFACTORY, "SCOOPFACTORY2", "plane");
		_RegisterToolAnime(CharaAnime.Facility_SCOOPFACTORY, "SCOOPFACTORY3", "chip");
		_RegisterToolAnime(CharaAnime.Facility_JEWELRYSTUDIO, "hamme", "jewelry_hammer");
		_RegisterToolAnime(CharaAnime.Facility_JEWELRYSTUDIO, "HandFrontLeft", "hand_left");
		_RegisterToolAnime(CharaAnime.Facility_JEWELRYSTUDIO, "HandFrontRight", "jewelry_hand_right");
		_RegisterToolAnime(CharaAnime.Facility_RYOTEI, "RYOTEI1", "RyouteiSaucer");
		_RegisterToolAnime(CharaAnime.Facility_RYOTEI, "RYOTEI2", "RyouteiHand");
		_RegisterToolAnime(CharaAnime.Facility_RYOTEI, "RYOTEI3", "RyouteiSalt");
		_RegisterToolAnime(CharaAnime.Facility_RYOTEI, "RYOTEI4", "RyouteiArm");
		_RegisterToolAnime(CharaAnime.Watering, "Water", "water");
		_RegisterToolAnime(CharaAnime.WateringLong, "Water", "waterlong");
		_RegisterToolAnime(CharaAnime.WateringRepeat, "Water", "waterrepeat");
		_RegisterToolAnime(CharaAnime.Pickaxe, "pickax", "pickax");
		_RegisterToolAnime(CharaAnime.PickaxeNoSE, "pickax", "pickax");
		_RegisterToolAnime(CharaAnime.Kuwa, "kuwa", "kuwa");
		_RegisterToolAnime(CharaAnime.Hammer, "hamme", "hamme");
		_RegisterToolAnime(CharaAnime.Chop, "ax", "ax");
		_RegisterToolAnime(CharaAnime.Smoked, "smokedFan", "smokedFan");
		_RegisterToolAnime(CharaAnime.Gathering, "kumade", "kumade");
		_RegisterToolAnime(CharaAnime.GatheringFast, "kumade", "kumade_fast");
		_RegisterToolAnime(CharaAnime.HalloweenPan, "HALLOWEENPANROD", "facility00spatula");
		_RegisterToolAnime(CharaAnime.Paint, "PaintBrush", "paint_back_brush");
		_RegisterToolAnime(CharaAnime.Paint, "PaintHand", "paint_back_hand");
		_RegisterToolAnime(CharaAnime.RingBell, "HandRightFront", "joyaHandFront");
		_RegisterToolAnime(CharaAnime.RingBell, "HandLeftBack", "joyaHandBack");
		_RegisterToolAnime(CharaAnime.RingBell, "LegFront", "joyaLegFront");
		_RegisterToolAnime(CharaAnime.RingBell, "TailBack", "joyaTail");
		_RegisterToolAnime(CharaAnime.RingBell, "HandTool", "joyaRope");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerBegin, "HandRightFront", "joyaBeginHandFront");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerBegin, "LegFront", "joyaBeginLegFront");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerBegin, "TailBack", "joyaBeginTail");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerBegin, "HandTool", "joyaBeginRope");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammer, "HandRightFront", "joya_preHandFront");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammer, "HandLeftBack", "joya_preHandBack");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammer, "LegFront", "joya_preLegFront");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammer, "TailBack", "joya_preTail");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammer, "HandTool", "joya_preRope");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerAct, "HandRightFront", "joyaHandFront_performance");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerAct, "HandLeftBack", "joyaHandBack_performance");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerAct, "LegFront", "joyaLegFront_performance");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerAct, "TailBack", "joyaTail_performance");
		_RegisterToolAnime(CharaAnime.SwingWoodenHammerAct, "HandTool", "joyaRope_performance");
		_RegisterToolAnime(CharaAnime.SkiTurnLeft, "SkiPlate", "skiPlateLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnLeft, "SkiBoot", "skiBootLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnLeft, "SkiArmFront", "skiArmFrontLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnLeft, "SkiStickBack", "skiStickBackTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnLeft, "SkiStickFront", "skiStickFrontTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnRight, "SkiPlate", "skiPlateLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnRight, "SkiBoot", "skiBootLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnRight, "SkiArmFront", "skiArmFrontLeftTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnRight, "SkiStickBack", "skiStickBackTurn");
		_RegisterToolAnime(CharaAnime.SkiTurnRight, "SkiStickFront", "skiStickFrontTurn");
		_RegisterToolAnime(CharaAnime.SkiJump, "SkiPlate", "skiPlateJump");
		_RegisterToolAnime(CharaAnime.SkiJump, "SkiBoot", "skiBootJumpTurn");
		_RegisterToolAnime(CharaAnime.SkiJump, "SkiArmFront", "skiArmFrontJump");
		_RegisterToolAnime(CharaAnime.SkiJump, "SkiStickBack", "skiStickBackJump");
		_RegisterToolAnime(CharaAnime.SkiJump, "SkiStickFront", "skiStickFrontJump");
		_RegisterToolAnime(CharaAnime.SkiLeft, "SkiPlate", "skiPlateLeft");
		_RegisterToolAnime(CharaAnime.SkiLeft, "SkiBoot", "skiBootLeft");
		_RegisterToolAnime(CharaAnime.SkiLeft, "SkiArmFront", "skiArmFrontLeft");
		_RegisterToolAnime(CharaAnime.SkiLeft, "SkiStickBack", "skiStickBack");
		_RegisterToolAnime(CharaAnime.SkiLeft, "SkiStickFront", "skiStickFront");
		_RegisterToolAnime(CharaAnime.SkiRight, "SkiPlate", "skiPlateLeft");
		_RegisterToolAnime(CharaAnime.SkiRight, "SkiBoot", "skiBootLeft");
		_RegisterToolAnime(CharaAnime.SkiRight, "SkiArmFront", "skiArmFrontLeft");
		_RegisterToolAnime(CharaAnime.SkiRight, "SkiStickBack", "skiStickBack");
		_RegisterToolAnime(CharaAnime.SkiRight, "SkiStickFront", "skiStickFront");
		_RegisterToolAnime(CharaAnime.TruckThrow, "TruckHand", "truck_FrontHand");
		_RegisterToolAnime(CharaAnime.TruckThrow, "TruckLeg", "truck_FrontLeg");
		_RegisterToolAnime(CharaAnime.TruckThrow, "TruckTail", "truck_Tail");
		_RegisterToolAnime(CharaAnime.TruckThrow, "TruckEar", "truck_Ear");
		_RegisterToolAnime(CharaAnime.TruckBegin, "TruckHand", "truck_FrontHand_Begin");
		_RegisterToolAnime(CharaAnime.TruckBegin, "TruckLeg", "truck_FrontLeg_Begin");
		_RegisterToolAnime(CharaAnime.TruckBegin, "TruckTail", "truck_Tail_Begin");
		_RegisterToolAnime(CharaAnime.TruckBegin, "TruckEar", "truck_Ear_Begin");
		_RegisterToolAnime(CharaAnime.TruckEnd, "TruckHand", "truck_FrontHand_End");
		_RegisterToolAnime(CharaAnime.TruckEnd, "TruckLeg", "truck_FrontLeg_End");
		_RegisterToolAnime(CharaAnime.TruckEnd, "TruckEar", "truck_Ear_End");
		_RegisterToolAnime(CharaAnime.JumpWithScoop1, "TruckScoop", "truck_Scoop");
		_RegisterToolAnime(CharaAnime.JumpWithScoop2, "TruckScoop", "truck_Scoop");
		_RegisterToolAnime(CharaAnime.JumpWithScoop3, "TruckScoop", "truck_Scoop");
		_RegisterToolAnime(CharaAnime.ReflectionWaitFront, "Reflection", "waitflont");
		_RegisterToolAnime(CharaAnime.ReflectionWaitBack, "Reflection", "waitback");
		_RegisterToolAnime(CharaAnime.ReflectionWalkFront, "Reflection", "walk");
		_RegisterToolAnime(CharaAnime.ReflectionWalkBack, "Reflection", "backwalk");
		_RegisterToolAnime(CharaAnime.ReflectionGlad, "Reflection", "glad_reflection");
		_RegisterToolAnime(CharaAnime.ReflectionCrouch, "HandFrontRight", "crouch_Hand");
		_RegisterToolAnime(CharaAnime.ReflectionCrouch, "Reflection", "crouch_with_hand");
		_RegisterToolAnime(CharaAnime.ReflectionSleepBegin, "Reflection", "sleepBegin");
		_RegisterToolAnime(CharaAnime.ReflectionSleepEnd, "Reflection", "sleepEnd");
		_RegisterToolAnime(CharaAnime.ReflectionSleeping, "Reflection", "sleeping");
		_RegisterToolAnime(CharaAnime.ReflectionSigPose, "Reflection", "sig_pose");
		_RegisterToolAnime(CharaAnime.ReflectionSigPoseReserve, "Reflection", "sig_pose_reserve");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront1, "Reflection", "jumpfront1");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack1, "Reflection", "jumpback1");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront2, "Reflection", "jumpfront2");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack2, "Reflection", "jumpback2");
		_RegisterToolAnime(CharaAnime.ReflectionJumpFront3, "Reflection", "jumpfront3");
		_RegisterToolAnime(CharaAnime.ReflectionJumpBack3, "Reflection", "jumpback3");
		_RegisterToolAnime(CharaAnime.ReflectionHalfSittingBack, "Reflection", "halfSittingBack");
		_RegisterToolAnime(CharaAnime.Facility_SMOKING, "SMOKING0", "smokedFan");
		_RegisterToolAnime(CharaAnime.Facility_GRILL, "GRILL0", "spatula");
		_RegisterToolAnime(CharaAnime.Facility_GRILL, "GRILL1", "grillhand");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "BLENDER0", "mixerFoot");
		_RegisterToolAnime(CharaAnime.Facility_BLENDER, "BLENDER1", "mixerPedal");
		_RegisterToolAnime(CharaAnime.Facility_POT, "POT0", "wood");
		_RegisterPlaySound(CharaAnime.Angry, 0, SoundManager.SE.CatTapAngry);
		_RegisterPlaySound(CharaAnime.ShortAngry, 0, SoundManager.SE.CatTapAngry);
		_RegisterPlaySound(CharaAnime.Surprise, 0, SoundManager.SE.CatTap);
		_RegisterPlaySound(CharaAnime.Pickaxe, 6, SoundManager.SE.RockBreak);
		_RegisterPlaySound(CharaAnime.Chop, 3, SoundManager.SE.TreeRemove);
		_RegisterPlaySound(CharaAnime.Chop, 9, SoundManager.SE.TreeRemove);
		_RegisterPlaySound(CharaAnime.Chop, 15, SoundManager.SE.TreeRemove);
		_RegisterOptionAnime(CharaAnime.Wait, "Apron", "APRON_waitfront");
		_RegisterOptionAnime(CharaAnime.Run, "Apron", "APRON_runBack");
		_RegisterOptionAnime(CharaAnime.Glad, "Apron", "APRON_glad");
		_RegisterOptionAnime(CharaAnime.GladMute, "Apron", "APRON_glad");
		_RegisterAccessorySpecificSprite("repair", Accessory.SpecificPartType.LeftHand, "FishingHand");
		_RegisterAccessorySpecificSprite("repair", Accessory.SpecificPartType.RightHand, "FishingHandR");
		_RegisterAccessorySpecificSprite("sit_side_shake_hand", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("farmCare_01", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("build_02", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("foodBase", Accessory.SpecificPartType.RightHand, "FoodHand");
		_RegisterAccessorySpecificSprite("foodBase", Accessory.SpecificPartType.LeftHand, "FoodHand");
		_RegisterAccessorySpecificSprite("oden", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("ChoclateFondueBody", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("bbqbase", Accessory.SpecificPartType.RightHand, "BBQGRILL0");
		_RegisterAccessorySpecificSprite("bbqbaseNonLoop", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("cookingbase", Accessory.SpecificPartType.LeftHand, "HandFrontLeft");
		_RegisterAccessorySpecificSprite("cookingbase", Accessory.SpecificPartType.RightHand, "HandFrontRight");
		_RegisterAccessorySpecificSprite("jewelry_studio", Accessory.SpecificPartType.LeftHand, "HandFrontLeft");
		_RegisterAccessorySpecificSprite("jewelry_studio", Accessory.SpecificPartType.RightHand, "HandFrontRight");
	}

	public bool IsPlaying()
	{
		return spriteAnime.IsPlaying(string.Empty);
	}

	public static bool IsWalkAnime(CharaAnime anime)
	{
		return anime == CharaAnime.Walk || anime == CharaAnime.EyeWalk;
	}

	public bool Play(CharaAnime anime, Action completed = null, bool force = false)
	{
		return _Play(anime, 1, completed, null, force);
	}

	public bool PlayWithCallbacks(CharaAnime anime, Action completed = null, CALLBACK_INFO[] callbacks = null, bool force = false)
	{
		return _Play(anime, 1, completed, callbacks, force);
	}

	public bool PlayLoop(CharaAnime anime, bool force = false)
	{
		return _Play(anime, -1, null, null, force);
	}

	public bool Play(CharaAnime anime, int repeat, Action completed = null, bool force = false)
	{
		return _Play(anime, repeat, completed, null, force);
	}

	private bool _IsSameAnime(CharaAnime a, CharaAnime b)
	{
		return a == b || (a == CharaAnime.Walk && b == CharaAnime.EyeWalk) || (b == CharaAnime.Walk && a == CharaAnime.EyeWalk);
	}

	public float GetAnimeLength(CharaAnime anime)
	{
		return spriteAnime.GetAnimation(_GetAnimeName(anime, Direction)).length;
	}

	public int GetFrameCount(CharaAnime anime)
	{
		return spriteAnime.GetAnimation(_GetAnimeName(anime, Direction)).frameTimes.Count;
	}

	private bool _Play(CharaAnime anime, int repeat, Action completed, CALLBACK_INFO[] callbacks, bool force)
	{
		if (anime == CharaAnime.Walk && UnityEngine.Random.Range(0, 100) < 20)
		{
			anime = CharaAnime.EyeWalk;
		}
		if (!force && _IsSameAnime(this.anime, anime))
		{
			return false;
		}
		_CallOnPlayCompleted();
		_Clear();
		_SetCallbackTable(callbacks);
		_SetSpriteLR(sprite);
		this.anime = anime;
		animeRepeat = repeat;
		onPlayCompleted = completed;
		_SetAnime();
		return true;
	}

	public void UpdateImage()
	{
		_ChangeDirection();
		_UpdateAnimeControll();
		_SyncToolAnime();
	}

	public void Update()
	{
		UpdateImage();
		if (spriteAnime != null)
		{
			int curFrameIndex = spriteAnime.GetCurFrameIndex();
			if (beforeAnimeFrame != curFrameIndex)
			{
				if (beforeFrameCount + 1 == Time.frameCount)
				{
					_UpdateSound(curFrameIndex);
				}
				_UpdateGimik(curFrameIndex);
				beforeAnimeFrame = curFrameIndex;
			}
		}
		beforeFrameCount = Time.frameCount;
		if (anime == CharaAnime.Run)
		{
			_PlayRunningSE();
		}
	}

	private void _SyncToolAnime()
	{
		if (spriteAnime == null)
		{
			return;
		}
		exSpriteAnimState currentAnimation = spriteAnime.GetCurrentAnimation();
		if (currentAnimation == null)
		{
			return;
		}
		float time = currentAnimation.time;
		foreach (exSpriteAnimation item in playingToolAnime)
		{
			if (!(item == null))
			{
				currentAnimation = item.GetCurrentAnimation();
				if (currentAnimation != null)
				{
					currentAnimation.time = time;
				}
			}
		}
	}

	private void _ChangeDirection()
	{
		if (beforeDirection != Direction)
		{
			Character.DIRECTION b = beforeDirection;
			beforeDirection = Direction;
			if (!Character.IsEqualFrontBack(Direction, b))
			{
				_SetAnime();
			}
			if (!Character.IsEqualLeftRight(Direction, b))
			{
				_SetSpriteLR(sprite);
				_SetOtherAnimeLR();
			}
		}
	}

	private void _SetSpriteLR(exSprite sprite)
	{
		Vector2 scale = sprite.scale;
		if (Character.IsLeft(Direction) ^ (scale.x < 0f))
		{
			sprite.HFlip();
		}
	}

	private void _SetTransformPositionLR(Transform trans)
	{
		Vector3 localPosition = trans.localPosition;
		if (Character.IsLeft(Direction) ^ (localPosition.x < 0f))
		{
			trans.localPosition = Vector3.Scale(localPosition, new Vector3(-1f, 1f, 1f));
		}
	}

	private void Awake()
	{
		spriteAnime = GetComponent<exSpriteAnimation>();
		sprite = GetComponent<exSprite>();
		chara = GetComponent<Character>();
		accessoryManager = GetComponent<CharacterAccessoryManager>();
		characterLayer = new CharacterLayer();
		beforeDirection = Character.DIRECTION.Right;
		switch (targetCameraType)
		{
		case TargetCameraType.UI:
			sprite.renderCamera = UICamera.Get();
			break;
		case TargetCameraType.Game:
			sprite.renderCamera = GameCamera.Get();
			break;
		}
	}

	public void SetFrame(CharaAnime anime, int frame)
	{
		_Stop();
		string text = _GetAnimeName(anime, Direction);
		_SetOptionZindex(anime, Direction);
		spriteAnime.SetFrame(text, frame);
		_SetToolAnimeFrame(anime, frame);
		_SetOptionAnimeFrame(anime, frame);
		animeState = null;
	}

	private void _SetAnime()
	{
		CharaAnime charaAnime = anime;
		string text = _GetAnimeName(charaAnime, Direction);
		_SetOptionZindex(charaAnime, Direction);
		_StopOtherAnime();
		_PlayOtherAnime();
		if (text != null)
		{
			spriteAnime.Play(text);
			animeState = spriteAnime.GetAnimation(text);
			accessoryAnimeState = animeState;
		}
	}

	private void _UpdateAnimeControll()
	{
		if (spriteAnime == null || animeState == null || spriteAnime.IsPlaying(string.Empty))
		{
			return;
		}
		if (animeRepeat < 0)
		{
			if (anime == CharaAnime.EyeWalk)
			{
				PlayLoop(CharaAnime.Walk, true);
				return;
			}
			if (anime == CharaAnime.Walk && UnityEngine.Random.Range(0, 100) < 20)
			{
				PlayLoop(CharaAnime.EyeWalk, true);
				return;
			}
			if (anime == CharaAnime.Glad)
			{
				PlayLoop(CharaAnime.GladMute, true);
				return;
			}
			_StopOtherAnime();
			spriteAnime.Play(animeState.name);
			_PlayOtherAnime();
			return;
		}
		animeRepeat--;
		if (animeRepeat > 0)
		{
			if (anime == CharaAnime.Glad)
			{
				anime = CharaAnime.GladMute;
			}
			_StopOtherAnime();
			spriteAnime.Play(animeState.name);
			_PlayOtherAnime();
		}
		else if (animeRepeat == 0)
		{
			_Stop();
		}
	}

	private void _SetOptionZindex(CharaAnime anime, Character.DIRECTION direction)
	{
		if (anime == CharaAnime.None)
		{
			return;
		}
		CharaAnimeOptionParam.InnerClass[] param = GameController.sInstance.m_CharaAnimeOptionParam.Param;
		CharaAnimeOptionParam.InnerClass innerClass = null;
		string[] array = anime2names[anime];
		if (direction == Character.DIRECTION.Left)
		{
			if (array.Length > 1)
			{
				string text = anime.ToString() + "_Front";
				CharaAnimeOptionParam.InnerClass[] array2 = param;
				foreach (CharaAnimeOptionParam.InnerClass innerClass2 in array2)
				{
					if (innerClass2.AnimeName == text)
					{
						innerClass = innerClass2;
						break;
					}
				}
			}
			else
			{
				string text2 = anime.ToString() + "_Both";
				CharaAnimeOptionParam.InnerClass[] array3 = param;
				foreach (CharaAnimeOptionParam.InnerClass innerClass3 in array3)
				{
					if (innerClass3.AnimeName == text2)
					{
						innerClass = innerClass3;
						break;
					}
				}
			}
		}
		else if (array.Length > 1)
		{
			string text3 = anime.ToString() + "_Back";
			CharaAnimeOptionParam.InnerClass[] array4 = param;
			foreach (CharaAnimeOptionParam.InnerClass innerClass4 in array4)
			{
				if (innerClass4.AnimeName == text3)
				{
					innerClass = innerClass4;
					break;
				}
			}
		}
		else
		{
			string text4 = anime.ToString() + "_Both";
			CharaAnimeOptionParam.InnerClass[] array5 = param;
			foreach (CharaAnimeOptionParam.InnerClass innerClass5 in array5)
			{
				if (innerClass5.AnimeName == text4)
				{
					innerClass = innerClass5;
					break;
				}
			}
		}
		if (innerClass == null)
		{
			return;
		}
		foreach (CharaAnimeOptionParam.OptionParts optionPart in innerClass.OptionParts)
		{
			if (optionPart != null && optionPart.OptionName.Length > 0 && IsBaseOptionParts(optionPart.OptionName))
			{
				base.transform.Find(optionPart.OptionName).transform.localPosition = new Vector3(0f, 0f, characterLayer.GetOptionZValue(optionPart.OptionOrderIndex));
			}
		}
	}

	private bool IsBaseOptionParts(string partsName)
	{
		switch (partsName)
		{
		case "HandFrontLeft":
		case "HandFrontRight":
		case "LegFrontLeft":
		case "LegFrontRight":
		case "HandBackLeft":
		case "HandBackRight":
		case "LegBackLeft":
		case "LegBackRight":
		case "Tail":
		case "Body":
		case "Head":
		case "HeadBack":
		case "HandMask":
		case "LegMask":
			return true;
		default:
			return false;
		}
	}

	private void _Stop()
	{
		spriteAnime.Stop();
		_StopOtherAnime();
		anime = CharaAnime.None;
		_Clear();
		_CallOnPlayCompleted();
	}

	private void _Clear()
	{
		beforeAnimeFrame = -1;
		callbackTable.Clear();
	}

	private void _CallOnPlayCompleted()
	{
		if (onPlayCompleted != null)
		{
			Action action = onPlayCompleted;
			onPlayCompleted = null;
			action();
		}
	}

	private static void _RegisterAnime(CharaAnime anime, string animeName)
	{
		anime2names.Add(anime, new string[1] { animeName });
	}

	private static void _RegisterAnime(CharaAnime anime, string animeName1, string animeName2)
	{
		anime2names.Add(anime, new string[2] { animeName1, animeName2 });
	}

	public static string GetAnimeName(CharaAnime anime, Character.DIRECTION direction)
	{
		if (anime == CharaAnime.None)
		{
			return null;
		}
		string[] array = anime2names[anime];
		if (array.Length == 1)
		{
			return array[0];
		}
		return array[(!Character.IsFront(direction)) ? 1u : 0u];
	}

	private static string _GetAnimeName(CharaAnime anime, Character.DIRECTION direction)
	{
		if (anime == CharaAnime.None)
		{
			return null;
		}
		string[] array = anime2names[anime];
		if (array.Length == 1)
		{
			return array[0];
		}
		return array[(!Character.IsFront(direction)) ? 1u : 0u];
	}

	public void ActiveOption(CharaOption option)
	{
		string key = option.ToString();
		Transform transform = base.transform.Find(key);
		if (transform == null)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		gameObject.SetActive(true);
		exSpriteAnimation component = gameObject.GetComponent<exSpriteAnimation>();
		List<KeyValuePair<CharaAnime, string[]>> value;
		if (component == null || !option2anime.TryGetValue(key, out value))
		{
			return;
		}
		foreach (KeyValuePair<CharaAnime, string[]> item in value)
		{
			Dictionary<exSpriteAnimation, string[]> value2;
			if (!optionAnimeTable.TryGetValue(item.Key, out value2))
			{
				value2 = new Dictionary<exSpriteAnimation, string[]>();
				optionAnimeTable.Add(item.Key, value2);
			}
			value2.Add(component, item.Value);
			List<CharaAnime> value3;
			if (!obj2optionAnime.TryGetValue(component, out value3))
			{
				value3 = new List<CharaAnime>();
				obj2optionAnime.Add(component, value3);
			}
			value3.Add(item.Key);
		}
	}

	public void DeactiveOption(CharaOption option)
	{
		Transform transform = base.transform.Find(option.ToString());
		if (transform == null)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		gameObject.SetActive(false);
		exSpriteAnimation component = gameObject.GetComponent<exSpriteAnimation>();
		List<CharaAnime> value;
		if (!obj2optionAnime.TryGetValue(component, out value))
		{
			return;
		}
		foreach (CharaAnime item in value)
		{
			Dictionary<exSpriteAnimation, string[]> value2;
			if (optionAnimeTable.TryGetValue(item, out value2))
			{
				value2.Remove(component);
				if (value2.Count == 0)
				{
					optionAnimeTable.Remove(item);
				}
			}
		}
		obj2optionAnime.Remove(component);
	}

	private static void _RegisterOptionAnime(CharaAnime anime, string obj, string animeName)
	{
		_RegisterOptionAnime(anime, obj, new string[1] { animeName });
	}

	private static void _RegisterOptionAnime(CharaAnime anime, string obj, string animeName1, string animeName2)
	{
		_RegisterOptionAnime(anime, obj, new string[2] { animeName1, animeName2 });
	}

	private static void _RegisterOptionAnime(CharaAnime anime, string obj, string[] playAnime)
	{
		List<KeyValuePair<CharaAnime, string[]>> value;
		if (!option2anime.TryGetValue(obj, out value))
		{
			value = new List<KeyValuePair<CharaAnime, string[]>>();
			option2anime.Add(obj, value);
		}
		value.Add(new KeyValuePair<CharaAnime, string[]>(anime, playAnime));
	}

	[DebuggerHidden]
	private IEnumerable<KeyValuePair<exSpriteAnimation, string[]>> _GetOptionAnimeInfo(CharaAnime anime)
	{
		//yield-return decompiler failed: Could not find currentField
		_003C_GetOptionAnimeInfo_003Ec__Iterator3E obj = new _003C_GetOptionAnimeInfo_003Ec__Iterator3E();
		obj.anime = anime;
		obj._003C_0024_003Eanime = anime;
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	private void _PlayOptionAnime()
	{
		foreach (KeyValuePair<exSpriteAnimation, string[]> item in _GetOptionAnimeInfo(anime))
		{
			exSpriteAnimation key = item.Key;
			string[] value = item.Value;
			key.Play(value[(value.Length >= 2 && Character.IsBack(Direction)) ? 1 : 0]);
		}
	}

	private void _StopOptionAnime()
	{
		foreach (KeyValuePair<exSpriteAnimation, string[]> item in _GetOptionAnimeInfo(anime))
		{
			exSpriteAnimation key = item.Key;
			key.Stop();
		}
	}

	private void _SetOptionAnimeFrame(CharaAnime anime, int frame)
	{
		foreach (KeyValuePair<exSpriteAnimation, string[]> item in _GetOptionAnimeInfo(anime))
		{
			exSpriteAnimation key = item.Key;
			string[] value = item.Value;
			string text = value[(value.Length >= 2 && Character.IsBack(Direction)) ? 1 : 0];
			key.SetFrame(text, frame);
		}
	}

	private void _PlayOtherAnime()
	{
		_PlayToolAnime();
		_PlayOptionAnime();
	}

	private void _StopOtherAnime()
	{
		_StopToolAnime();
	}

	private void _SetOtherAnimeLR()
	{
		foreach (exSpriteAnimation item in playingToolAnime)
		{
			_SetSpriteLR(item.GetComponent<exSprite>());
		}
		foreach (exSpriteAnimation key in obj2optionAnime.Keys)
		{
			_SetSpriteLR(key.GetComponent<exSprite>());
		}
	}

	public void SetToolColor(CharaAnime anime, string toolName, Color color)
	{
		if (toolColorSpecific.ContainsKey(toolName))
		{
			toolColorSpecific[toolName] = color;
		}
		else
		{
			toolColorSpecific.Add(toolName, color);
		}
	}

	private void _PlayToolAnime()
	{
		foreach (KeyValuePair<TOOL_ANIME_DEF, Transform> item in _GetToolAnimeDefs(anime))
		{
			TOOL_ANIME_DEF key = item.Key;
			Transform value = item.Value;
			GameObject gameObject = value.gameObject;
			exSpriteAnimation component = gameObject.GetComponent<exSpriteAnimation>();
			exSprite component2 = component.GetComponent<exSprite>();
			Color value2;
			if (toolColorSpecific.TryGetValue(key.ToolName, out value2))
			{
				component2.color = value2;
			}
			gameObject.SetActive(true);
			_SetSpriteLR(component2);
			component.Play(key.AnimeName);
			playingToolAnime.Add(component);
		}
	}

	private IEnumerable<KeyValuePair<TOOL_ANIME_DEF, Transform>> _GetToolAnimeDefs(CharaAnime anime)
	{
		List<TOOL_ANIME_DEF> animeDefList;
		if (!anime2toolAnimeDef.TryGetValue(anime, out animeDefList))
		{
			yield break;
		}
		ToolAnimeType type = ((!Character.IsFront(Direction)) ? ToolAnimeType.Back : ToolAnimeType.Front);
		foreach (TOOL_ANIME_DEF toolAnimeDef in animeDefList)
		{
			Transform toolTransform = base.transform.Find(toolAnimeDef.ToolName);
			if (!(toolTransform == null) && (toolAnimeDef.Type == ToolAnimeType.Both || toolAnimeDef.Type == type))
			{
				yield return new KeyValuePair<TOOL_ANIME_DEF, Transform>(toolAnimeDef, toolTransform);
			}
		}
	}

	private void _SetToolAnimeFrame(CharaAnime anime, int frame)
	{
		foreach (KeyValuePair<TOOL_ANIME_DEF, Transform> item in _GetToolAnimeDefs(anime))
		{
			TOOL_ANIME_DEF key = item.Key;
			Transform value = item.Value;
			GameObject gameObject = value.gameObject;
			exSpriteAnimation component = gameObject.GetComponent<exSpriteAnimation>();
			gameObject.SetActive(true);
			_SetSpriteLR(component.GetComponent<exSprite>());
			component.SetFrame(key.AnimeName, frame);
			playingToolAnime.Add(component);
		}
	}

	private exSpriteAnimation _GetToolAnimation(string name)
	{
		exSpriteAnimation[] array = playingToolAnime.Where((exSpriteAnimation anime) => anime.name == name).ToArray();
		return (array.Length == 0) ? null : array[0];
	}

	private void _StopToolAnime()
	{
		foreach (exSpriteAnimation item in playingToolAnime)
		{
			if (item.gameObject.activeSelf)
			{
				item.Stop();
				item.gameObject.SetActive(false);
			}
		}
		playingToolAnime.Clear();
	}

	private static void _RegisterToolAnime(CharaAnime anime, string toolObjName, string animeName, ToolAnimeType type = ToolAnimeType.Both)
	{
		List<TOOL_ANIME_DEF> value;
		if (!anime2toolAnimeDef.TryGetValue(anime, out value))
		{
			value = new List<TOOL_ANIME_DEF>();
			anime2toolAnimeDef.Add(anime, value);
		}
		value.Add(new TOOL_ANIME_DEF(toolObjName, animeName, type));
	}

	private void _SetCallbackTable(CALLBACK_INFO[] callbacks)
	{
		if (callbacks != null)
		{
			foreach (CALLBACK_INFO cALLBACK_INFO in callbacks)
			{
				callbackTable.Add(cALLBACK_INFO.animeFrame, cALLBACK_INFO.action);
			}
		}
	}

	private void AnimeEvent(int frame)
	{
		_UpdateCallback(frame);
	}

	private void _UpdateCallback(int frame)
	{
		Action value;
		if (callbackTable.TryGetValue(frame, out value))
		{
			value();
		}
	}

	public void SyncAccessoryAnime(bool force = false)
	{
		List<Accessory> accessoryList = accessoryManager.GetAccessoryList();
		if (accessoryList.Count <= 0)
		{
			return;
		}
		foreach (Accessory item in accessoryList)
		{
			AccessoryTransform.FrameKey frameKey = GetFrameKey(item.specificPartType);
			if (!(frameKey.spriteName == "sleep05") || !(accessoryAnimeState.clip.name == "sleeping_01"))
			{
				item.SetFrame(frameKey, force);
			}
		}
	}

	protected static void _RegisterAccessorySpecificSprite(string spriteAnimeName, Accessory.SpecificPartType type, string targetObjectName)
	{
		m_SyncSpecificPartsTable.Add(new SyncSpecificPartKey
		{
			spriteAnimeName = spriteAnimeName,
			partType = type
		}, targetObjectName);
	}

	public AccessoryTransform.FrameKey GetFrameKey(Accessory.SpecificPartType partType)
	{
		AccessoryTransform.FrameKey frameKey = new AccessoryTransform.FrameKey();
		frameKey.atlas = sprite.atlas;
		exSprite value = sprite;
		if (accessoryAnimeState != null)
		{
			SyncSpecificPartKey key = new SyncSpecificPartKey
			{
				spriteAnimeName = accessoryAnimeState.clip.name,
				partType = partType
			};
			string value2;
			if (m_SyncSpecificPartsTable.TryGetValue(key, out value2))
			{
				if (!m_CacheSyncSpecificSprite.TryGetValue(key, out value))
				{
					Transform transform = base.transform.Find(value2);
					if (transform != null)
					{
						value = transform.GetComponent<exSprite>();
					}
					m_CacheSyncSpecificSprite.Add(key, value);
				}
				if (value == null)
				{
					Debug.LogError(string.Concat("親スプライトの指定が入ってるのに、対象のスプライトが見つかりません.", value, " ", partType, " ", key.spriteAnimeName));
					value = sprite;
				}
			}
		}
		frameKey.spriteName = value.textureName;
		frameKey.turn = Character.IsLeft(Direction);
		return frameKey;
	}

	public void SetActiveShadow(bool flag)
	{
		shadow.SetActive(flag);
		skipShadow = !flag;
	}

	private void _UpdateGimik(int frame)
	{
		switch (anime)
		{
		case CharaAnime.Sitdown:
		case CharaAnime.Situp:
		case CharaAnime.Sit:
		case CharaAnime.Sitdown2:
		case CharaAnime.Situp2:
		case CharaAnime.Sit2:
		case CharaAnime.DrumSet_HH:
		case CharaAnime.DrumSet_HHSN:
		case CharaAnime.DrumSet_Move:
		case CharaAnime.DrumSet_Fill:
		case CharaAnime.DrumSet_Flam:
		case CharaAnime.DrumSet_Pause:
		case CharaAnime.SitFront:
		case CharaAnime.SitBack:
		case CharaAnime.SitSide:
		case CharaAnime.Sit3:
		case CharaAnime.SitSide_ShakeHand:
		case CharaAnime.SitSide_WithoutTail:
		case CharaAnime.SitSide_ShakeHandWithoutTail:
		case CharaAnime.TeaPourBegin:
		case CharaAnime.TeaPourMiddle:
		case CharaAnime.TeaPourEnd:
		case CharaAnime.SitShake:
			shadow.SetActive(false);
			return;
		case CharaAnime.Heartbroken:
		case CharaAnime.HeartbrokenWalk:
		case CharaAnime.Heartbroken2:
			mabuta.gameObject.SetActive(true);
			_SetSpriteLR(mabuta);
			return;
		case CharaAnime.Hammer:
			if (frame <= 25)
			{
				if (!nail.gameObject.activeSelf)
				{
					nail.gameObject.SetActive(true);
				}
				_SetSpriteLR(nail);
			}
			else if (nail.gameObject.activeSelf)
			{
				nail.gameObject.SetActive(false);
			}
			return;
		case CharaAnime.Angry:
			if (frame == 0 && !jidandaParticle.emit)
			{
				_SetTransformPositionLR(jidandaParticle.transform);
				jidandaParticle.gameObject.SetActive(true);
				jidandaParticle.emit = true;
			}
			else if (frame == 14)
			{
				jidandaParticle.emit = false;
				jidandaParticle.ClearParticles();
				jidandaParticle.gameObject.SetActive(false);
			}
			return;
		}
		if (shadow != null && !shadow.activeSelf && !skipShadow)
		{
			shadow.SetActive(true);
		}
		if (nail != null && nail.gameObject.activeSelf)
		{
			nail.gameObject.SetActive(false);
		}
		if (jidandaParticle != null && jidandaParticle.gameObject.activeSelf)
		{
			jidandaParticle.ClearParticles();
			jidandaParticle.gameObject.SetActive(false);
		}
		if (mabuta != null && mabuta.gameObject.activeSelf)
		{
			mabuta.gameObject.SetActive(false);
		}
	}

	private static void _RegisterPlaySound(CharaAnime anime, int frame, SoundManager.SE se)
	{
		Dictionary<int, SoundManager.SE> value;
		if (!soundDefTable.TryGetValue(anime, out value))
		{
			value = new Dictionary<int, SoundManager.SE>();
			soundDefTable.Add(anime, value);
		}
		value.Add(frame, se);
	}

	private void _UpdateSound(int frame)
	{
		Dictionary<int, SoundManager.SE> value;
		SoundManager.SE value2;
		if (soundDefTable.TryGetValue(anime, out value) && value.TryGetValue(frame, out value2))
		{
			PlaySE(value2);
		}
		CharaAnime charaAnime = anime;
		if (charaAnime == CharaAnime.Glad && frame == 0)
		{
			PlayGladSE();
		}
	}

	private void _PlayRunningSE()
	{
		if (!chara.Mute)
		{
			PlayRunningSE = true;
		}
	}

	public void PlayGladSE()
	{
		int se = UnityEngine.Random.Range(0, 5);
		PlaySE((SoundManager.SE)se);
	}

	protected bool IsPlayingSE(SoundManager.SE se)
	{
		return EL_Singleton<SoundManager>.GetInstance().IsPlayingSE(se);
	}

	public static bool IsEnabledPlaySE()
	{
		return !TutorialUtility.IsOpeningShopDialog() && BootController.QuitBootScene && CatController.EnabledSE;
	}

	protected void PlaySE(SoundManager.SE se, bool overlap = false)
	{
		if (!chara.Mute && (overlap || !IsPlayingSE(se)) && IsEnabledPlaySE())
		{
			EL_Singleton<SoundManager>.GetInstance().Play(se);
		}
	}

	protected void StopSE()
	{
		EL_Singleton<SoundManager>.GetInstance().StopSE(chara.m_NId);
	}
}
