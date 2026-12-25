using System.Collections.Generic;
using UnityEngine;

public class FunassyiArch : Woodgate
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
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
	}
}
