using System;
using System.Reflection;

public class UISEParameter : SEParameter
{
	public string Error;

	public string Click;

	public string Ok;

	public string Cancel;

	public string TitleStart;

	public string Flash;

	public string Gacha01;

	public string Gacha02;

	public string GouseiCollision;

	public string GouseiMagicalPowder;

	public string GouseiGreatSuccess;

	public string GouseiLevelUp;

	public string GouseiLevelMax;

	public string GouseiEvolve;

	public string GouseiEvolveEnd;

	public string Gacha_Slime;

	public string Gacha_Slime_runstart;

	public string Gacha_Door_Open;

	public string Gacha_Door_Close;

	public string Gacha_WhiteOut;

	public string Gacha_GetLegend;

	public string Gacha_GetSS;

	public string Gacha_GetA;

	public string Recipe_Get;

	public string Recipe_Comp;

	public string Get_Reward;

	public string SellItem;

	public string BalloonUnlock;

	public string DungeonOpen;

	public string EqiupOn;

	public string EqiupOff;

	public string GachaCarBreak;

	public string GachaCarOpen;

	public string RewardNotice;

	public string RewardGet;

	public string LobbyMatching;

	public string m1_try;

	public string m2_try;

	public string m3_try;

	public string f1_try;

	public string f2_try;

	public string f3_try;

	public override string RESOURCE_BASE_PATH
	{
		get
		{
			return "SE";
		}
	}

	public string GetSEPath(string field_name)
	{
		Type type = GetType();
		FieldInfo field = type.GetField(field_name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField | BindingFlags.SetField);
		if (field != null)
		{
			return field.GetValue(this) as string;
		}
		Debug.LogError("Sound Key Not Found : " + field_name);
		return string.Empty;
	}
}
