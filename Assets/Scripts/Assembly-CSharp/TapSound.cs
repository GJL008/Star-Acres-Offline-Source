using System.Collections.Generic;
using UnityEngine;

public class TapSound : DecopartsManager
{
	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
		if (GetComponent<Animation>().GetClip("DecopartsTap2") != null && !GetComponent<Animation>().isPlaying)
		{
			GetComponent<Animation>().Play("DecopartsTap2");
		}
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
	}

	public void PlaySE(int no)
	{
		if (actionSE.Count <= no)
		{
			Debug.LogError("PlaySE() index over!! no = " + no + ", max=" + (actionSE.Count - 1));
		}
		else
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[no]);
		}
	}

	public void PlayForceRandomSE()
	{
		int index = Random.Range(0, actionSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
	}
}
