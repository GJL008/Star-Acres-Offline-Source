public class PlantSEParameter : AssetBundleSEParameter
{
	public string Plant_Idle;

	public string Plant_Damage;

	public string Plant_Die;

	public string Plant_Eat;

	public override string CHARA_NAME
	{
		get
		{
			return "Plant";
		}
	}
}
