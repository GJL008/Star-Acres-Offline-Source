using UnityEngine;

public class Koboshi : DecopartsManager
{
	public override void TapAction()
	{
		if (GetComponent<Animation>().isPlaying)
		{
			GetComponent<Animation>().Stop();
		}
		if (objManager.TurnFlag)
		{
			GetComponent<Animation>().Play("KoboshiTap___turn");
		}
		else
		{
			GetComponent<Animation>().Play("KoboshiTap");
		}
	}
}
