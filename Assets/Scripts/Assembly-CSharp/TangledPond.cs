using System.Collections.Generic;
using UnityEngine;

public class TangledPond : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpStartPoint;

		public Vector3[] jumpPoint = new Vector3[3];

		public Vector3 jumpFinishPoint;

		public Vector3 exitPoint;

		public Vector3 sitPoint;

		public Vector3 landingPoint;

		public float minSitTime;

		public float maxSitTime;

		public int sitPro;

		public int useFlag;

		public bool isSit;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private Vector3[] entryPoint;

	[SerializeField]
	private Vector3[] jumpStartPoint;

	[SerializeField]
	private Vector3[] jumpPoint;

	[SerializeField]
	private Vector3[] jumpFinishPoint;

	[SerializeField]
	private Vector3[] exitPoint;

	[SerializeField]
	private Vector3 landingPoint;

	[SerializeField]
	private Vector3 sitPoint;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private Animation boat;

	[SerializeField]
	private GameObject ripple;

	[SerializeField]
	private Vector3[] ripplePosition;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_TangledPond;

	private List<bool> entry = new List<bool>();

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoint);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoint.Length) - 1);
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoint.Length; i++)
		{
			Vector3 vector2 = GetEntryPoints()[i];
			Vector3 vector3 = RevisionTurn(jumpStartPoint[i]);
			Vector3 vector4 = RevisionTurn(jumpFinishPoint[i]);
			Vector3 vector5 = RevisionTurn(exitPoint[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.jumpStartPoint = vector3;
				for (int j = 0; j < jumpPoint.Length; j++)
				{
					routineParam.jumpPoint[j] = RevisionTurn(jumpPoint[j]);
				}
				routineParam.jumpFinishPoint = vector4;
				routineParam.exitPoint = vector5;
				routineParam.sitPoint = RevisionTurn(sitPoint);
				routineParam.landingPoint = RevisionTurn(landingPoint);
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				if (i == 0)
				{
					routineParam.isSit = false;
				}
				else
				{
					routineParam.isSit = true;
				}
				routineParam.useFlag = num;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void LandingAnimation()
	{
		boat.Play("Boat_Landing");
	}

	public void StayAnimation()
	{
		boat.Play("Boat_Staying");
	}

	public void BoatAnimationStop()
	{
		boat.Stop();
		boat.transform.localPosition = new Vector3(0f, 0f, -0.01f);
	}

	public void PlayRipple()
	{
		if (!(ripple == null))
		{
			for (int i = 0; i < ripplePosition.Length; i++)
			{
				GameObject gameObject = Object.Instantiate(ripple);
				gameObject.transform.parent = base.transform;
				gameObject.transform.localPosition = RevisionTurn(ripplePosition[i]);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
	}
}
