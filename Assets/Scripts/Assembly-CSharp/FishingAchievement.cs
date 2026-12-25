using UnityEngine;

public class FishingAchievement : MonoBehaviour
{
	public static FishingModel.FishRecord CheckAchievement(FishingModel.FishRecord record, FishListParam.InnerClass fishInfo, ItemList equipRod, int missCount)
	{
		if (record.achieve1_state == 0)
		{
			record.achieve1_state = _CheckAchievement(record, fishInfo.Achieve1, fishInfo.Achieve1Value, equipRod, missCount);
		}
		if (record.achieve2_state == 0)
		{
			record.achieve2_state = _CheckAchievement(record, fishInfo.Achieve2, fishInfo.Achieve2Value, equipRod, missCount);
		}
		if (record.achieve3_state == 0)
		{
			record.achieve3_state = _CheckAchievement(record, fishInfo.Achieve3, fishInfo.Achieve3Value, equipRod, missCount);
		}
		return record;
	}

	private static int _CheckAchievement(FishingModel.FishRecord record, FishingAchievementType type, string targetValue, ItemList equipRod, int missCount)
	{
		switch (type)
		{
		case FishingAchievementType.SCALE:
			if (record.size >= float.Parse(targetValue))
			{
				return 1;
			}
			break;
		case FishingAchievementType.COUNT:
			if (record.count >= int.Parse(targetValue))
			{
				return 1;
			}
			break;
		case FishingAchievementType.ROD:
			if (equipRod == GameController.GetItemNameByName(targetValue))
			{
				return 1;
			}
			break;
		case FishingAchievementType.NOMISS:
			if (missCount == 0)
			{
				return 1;
			}
			break;
		}
		return 0;
	}

	public static FishingModel.FishRecord CheckFisheryAchievement(FishingModel.FishRecord record, FishListParam.InnerClass fishInfo)
	{
		if (record.achieve1_state == 0)
		{
			record.achieve1_state = _CheckFisheryAchievement(record, fishInfo.Achieve1, fishInfo.Achieve1Value);
		}
		if (record.achieve2_state == 0)
		{
			record.achieve2_state = _CheckFisheryAchievement(record, fishInfo.Achieve2, fishInfo.Achieve2Value);
		}
		if (record.achieve3_state == 0)
		{
			record.achieve3_state = _CheckFisheryAchievement(record, fishInfo.Achieve3, fishInfo.Achieve3Value);
		}
		return record;
	}

	private static int _CheckFisheryAchievement(FishingModel.FishRecord record, FishingAchievementType type, string targetValue)
	{
		switch (type)
		{
		case FishingAchievementType.SCALE:
			if (record.size >= float.Parse(targetValue))
			{
				return 1;
			}
			break;
		case FishingAchievementType.COUNT:
			if (record.count >= int.Parse(targetValue))
			{
				return 1;
			}
			break;
		}
		return 0;
	}

	public static string GetAchievementText(ItemList fish, int achieveNum)
	{
		FishListParam.InnerClass fishParam = FishingController.GetFishParam(fish);
		FishingAchievementType num;
		switch (achieveNum)
		{
		case 1:
			num = fishParam.Achieve1;
			break;
		case 2:
			num = fishParam.Achieve2;
			break;
		default:
			num = fishParam.Achieve3;
			break;
		}
		FishingAchievementType fishingAchievementType = num;
		string text;
		switch (achieveNum)
		{
		case 1:
			text = fishParam.Achieve1Value;
			break;
		case 2:
			text = fishParam.Achieve2Value;
			break;
		default:
			text = fishParam.Achieve3Value;
			break;
		}
		string text2 = text;
		switch (fishingAchievementType)
		{
		case FishingAchievementType.SCALE:
			return string.Format(GameString.GetString("FISHING_ACHIEVE_1"), string.Format(GameString.GetString("Centimeter"), text2));
		case FishingAchievementType.COUNT:
			return string.Format(GameString.GetString("FISHING_ACHIEVE_2"), text2);
		case FishingAchievementType.ROD:
			return string.Format(GameString.GetString("FISHING_ACHIEVE_3"), GameString.GetString(text2));
		case FishingAchievementType.NOMISS:
			return GameString.GetString("FISHING_ACHIEVE_4");
		default:
			return GameString.GetString("QuestionMark_3");
		}
	}
}
