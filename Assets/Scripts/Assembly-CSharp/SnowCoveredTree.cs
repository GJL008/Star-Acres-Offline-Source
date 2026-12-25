using System;
using UnityEngine;

public class SnowCoveredTree : DecopartsManager
{
	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 exitPoint;

		public Vector3 middlePoint;

		public int rootNumber;
	}

	[SerializeField]
	public Vector3[] tapActionPoints;

	[SerializeField]
	public GameObject sandParticle;

	[SerializeField]
	public GameObject fallParticle;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SnowCoveredTree;

	private bool busy;

	public override bool IsBusy()
	{
		return busy;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
	}

	public void Finish()
	{
		busy = false;
	}

	public override void TapAction()
	{
		int num = UnityEngine.Random.Range(0, tapActionPoints.Length);
		InstantiateFallParticle(tapActionPoints[num]);
	}

	public void InstantiateFallParticle(Vector3 p)
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BallPool);
		GameObject gameObject = UnityEngine.Object.Instantiate(fallParticle);
		gameObject.SetParent(base.transform);
		gameObject.transform.localPosition = p;
	}

	public void InstantiateSandParticle(Vector3 p)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(sandParticle);
		gameObject.SetParent(base.transform);
		gameObject.transform.localPosition = p;
	}
}
