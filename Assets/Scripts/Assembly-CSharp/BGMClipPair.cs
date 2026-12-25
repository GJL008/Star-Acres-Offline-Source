public class BGMClipPair
{
	public BGMClips main;

	public BGMClips fall_back;

	public bool is_builtin;

	public int version;

	public static BGMClipPair[] TABLE = new BGMClipPair[15]
	{
		new BGMClipPair(BGMClips.BGM_Game, BGMClips.BGM_Game, true),
		new BGMClipPair(BGMClips.BGM_Opening, BGMClips.BGM_Opening, true),
		new BGMClipPair(BGMClips.BGM_MainTitle, BGMClips.BGM_MainTitle, true),
		new BGMClipPair(BGMClips.BGM_FriendIsland, BGMClips.BGM_FriendIsland, true),
		new BGMClipPair(BGMClips.BGM_Dummy, BGMClips.BGM_Dummy, true),
		new BGMClipPair(BGMClips.BGM_Fishing, BGMClips.BGM_Fishing, true),
		new BGMClipPair(BGMClips.BGM_FishFight, BGMClips.BGM_FishFight, true),
		new BGMClipPair(BGMClips.BGM_FishDictionary, BGMClips.BGM_FishDictionary, true),
		new BGMClipPair(BGMClips.BGM_Fishing_DL, BGMClips.BGM_Fishing, false),
		new BGMClipPair(BGMClips.BGM_FishFight_DL, BGMClips.BGM_FishFight, false),
		new BGMClipPair(BGMClips.BGM_FishDictionary_DL, BGMClips.BGM_FishDictionary, false),
		new BGMClipPair(BGMClips.BGM_FriendIsland_DL, BGMClips.BGM_FriendIsland, false),
		new BGMClipPair(BGMClips.BGM_Game_DL, BGMClips.BGM_Game, false),
		new BGMClipPair(BGMClips.BGM_AccessoryShop, BGMClips.BGM_AccessoryShop, true),
		new BGMClipPair(BGMClips.BGM_AccessoryShop_DL, BGMClips.BGM_AccessoryShop, false)
	};

	public BGMClipPair(BGMClips _main, BGMClips _fallback, bool builtin)
	{
		main = _main;
		fall_back = _fallback;
		is_builtin = builtin;
		version = 0;
	}
}
