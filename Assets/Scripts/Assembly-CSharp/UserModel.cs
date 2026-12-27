using System;

[Serializable]
public class UserModel
{
	public int id;

	public string name = string.Empty;

	public int lv;

	public int money;

	// Older local saves have no balance. Zero is a valid balance after a purchase.
	public int rubies = -1;

	public int all_use_money;

	public int all_get_money;

	public int exp;

	public int next_exp;

	public int all_cat;

	public int[] itemcount = new int[1623];

	public string delta_time = "0";

	public string starrock_create_time = "0";
}
