using System.Collections.Generic;

public static class DecopartsBlackList
{
	public static HashSet<string> WearingBlackList = new HashSet<string>(new string[25]
	{
		ItemList.SKIGROUND.ToString(),
		ItemList.KAMINARIMON.ToString(),
		ItemList.NYANKOIGLOO.ToString(),
		ItemList.SALARDEUYUNI.ToString(),
		ItemList.FUNASSYIDOME.ToString(),
		ItemList.HALLOWEENCOFFIN.ToString(),
		ItemList.HEARTBOX.ToString(),
		ItemList.TEACUPRED.ToString(),
		ItemList.TEACUPBLUE.ToString(),
		ItemList.SNOOPYDOGHOUSE.ToString(),
		ItemList.HALLOWEENPUMPKINBOX.ToString(),
		ItemList.BALLPOOL.ToString(),
		ItemList.HINAPOOL.ToString(),
		ItemList.FLOWERBASKET.ToString(),
		ItemList.APPLEHOUSE.ToString(),
		ItemList.STARFESHOUSE.ToString(),
		ItemList.NORTHEUROHOUSE1.ToString(),
		ItemList.TANGLEDHOUSE.ToString(),
		ItemList.HYDRANGEAPOND.ToString(),
		ItemList.PONDANDBRIDGE.ToString(),
		ItemList.FROGSLIDE.ToString(),
		ItemList.CASTLEPLAYEQUIP2.ToString(),
		ItemList.SPIRALSLIDE.ToString(),
		ItemList.PUMPKINWAGON.ToString(),
		ItemList.PUMPKINWAGON2.ToString()
	});
}
