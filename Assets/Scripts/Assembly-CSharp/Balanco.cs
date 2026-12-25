using System;
using System.Collections.Generic;
using UnityEngine;

public class Balanco : DecopartsManager
{
	[Serializable]
	public class RoutineParam : ICloneable
	{
		public Vector3 entryPoint;

		public List<ThreshouldAction> threshouldActions;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public float sitTime;

		public bool isFunassyi;

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			RoutineParam routineParam2 = new RoutineParam();
			routineParam2.entryPoint = routineParam.entryPoint;
			routineParam2.threshouldActions = new List<ThreshouldAction>();
			for (int i = 0; i < routineParam.threshouldActions.Count; i++)
			{
				ThreshouldAction threshouldAction = new ThreshouldAction();
				threshouldAction.point = routineParam.threshouldActions[i].point;
				threshouldAction.anime = routineParam.threshouldActions[i].anime;
				routineParam2.threshouldActions.Add(threshouldAction);
			}
			routineParam2.sitStartPoint = routineParam.sitStartPoint;
			routineParam2.sitPoint = routineParam.sitPoint;
			routineParam2.sitTime = routineParam.sitTime;
			routineParam2.isFunassyi = isFunassyi;
			return routineParam2;
		}
	}

	[Serializable]
	public class ThreshouldAction
	{
		public Vector3 point;

		public CharaAnime anime;
	}

	private BalancoView view;

	private bool busy;

	[SerializeField]
	public RoutineParam param;

	[SerializeField]
	public bool isFunassyi;

	[SerializeField]
	public float timeScale = 0.5f;

	[SerializeField]
	public float angularForce = 0.1f;

	[SerializeField]
	public float maxAngularSpeed = 20f;

	[SerializeField]
	public float startAngularSpeed = 60f;

	[SerializeField]
	public float acceleForceMultipier = 3f;

	[SerializeField]
	public float deceleForceMultipier = 2f;

	[SerializeField]
	public float minSwingTime = 1f;

	[SerializeField]
	public float maxSwingTime = 3f;

	[SerializeField]
	public float exitAngularSpeed = 5f;

	[SerializeField]
	public float exitAngular = 3f;

	[SerializeField]
	public float flyKickAngle = -30f;

	[SerializeField]
	public float flyLimitAngularSpeed = 200f;

	[SerializeField]
	public float flyCharaRotateReivion = 20f;

	[SerializeField]
	public float jumpDecelerate;

	[SerializeField]
	public Vector3 situpOffset;

	[SerializeField]
	public float flySpeed;

	[SerializeField]
	public float minFlyLength = 2f;

	[SerializeField]
	public float maxFlyLength = 4f;

	[SerializeField]
	public float jumpHeightCoeff = 1.2f;

	[SerializeField]
	public float flyPersent = 70f;

	[SerializeField]
	public float tapCoeff = 1.5f;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	protected List<SoundManager.SE> swingSE;

	[SerializeField]
	private Renderer objectRenderer;

	private bool deceleate;

	private float angle;

	private float angularSpeed;

	private event Action onStop;

	protected override void Awake()
	{
		base.Awake();
		view = GetComponent<BalancoView>();
	}

	public override Vector3[] GetEntryPoints()
	{
		return new Vector3[1] { RevisionTurn(param.entryPoint) };
	}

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

	public void Finish()
	{
		busy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (busy)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(param.entryPoint);
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		RoutineParam routineParam = (RoutineParam)param.Clone();
		routineParam.entryPoint = TransformPoint(routineParam.entryPoint);
		routineParam.sitStartPoint = TransformPoint(routineParam.sitStartPoint);
		routineParam.sitPoint = TransformPoint(routineParam.sitPoint);
		routineParam.isFunassyi = isFunassyi;
		for (int i = 0; i < routineParam.threshouldActions.Count; i++)
		{
			routineParam.threshouldActions[i].point = TransformPoint(routineParam.threshouldActions[i].point);
		}
		busy = true;
		return CreateParam(CharacterState.Decoparts_Balanco, routineParam);
	}

	public BalancoView.CharaPosition SetBoardAngle(float angle)
	{
		return view.SetSitBoardTransform(angle);
	}

	public override void TapAction()
	{
		if (isFunassyi)
		{
			int index = UnityEngine.Random.Range(0, tapSE.Count);
			EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
		}
	}

	public void PlayActionSE()
	{
		if (isFunassyi && objectRenderer.isVisible)
		{
			int index = UnityEngine.Random.Range(0, actionSE.Count);
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
	}

	public void PlaySwingSE()
	{
		if (isFunassyi && objectRenderer.isVisible)
		{
			int index = UnityEngine.Random.Range(0, swingSE.Count);
			if (!EL_Singleton<SoundManager>.GetInstance().IsPlayingSE(swingSE[index]))
			{
				EL_Singleton<SoundManager>.GetInstance().Play(swingSE[index]);
			}
		}
	}

	public Vector3 GetSitupOffset()
	{
		return RevisionTurn(situpOffset);
	}

	public void SetParam(float angle, float angularSpeed)
	{
		this.angle = angle;
		this.angularSpeed = angularSpeed;
	}

	public bool IsStoped()
	{
		return angle == 0f && angularSpeed == 0f;
	}

	public void Deceleate(Action onStop = null)
	{
		deceleate = true;
		if (onStop != null)
		{
			this.onStop = (Action)Delegate.Combine(this.onStop, onStop);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!deceleate)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		int num = 8;
		deltaTime = deltaTime / (float)num * timeScale;
		bool flag = false;
		if (Mathf.Abs(angle) < exitAngular && Mathf.Abs(angularSpeed) < exitAngularSpeed)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				angle += angularSpeed * deltaTime;
				float num2 = ((!(angle > 0f)) ? angularForce : (0f - angularForce));
				if (angularSpeed * num2 < 0f)
				{
					num2 *= deceleForceMultipier;
				}
				angularSpeed += num2 * deltaTime;
				angularSpeed = Mathf.Clamp(angularSpeed, 0f - maxAngularSpeed, maxAngularSpeed);
			}
		}
		SetBoardAngle(angle);
		if (flag)
		{
			angle = 0f;
			angularSpeed = 0f;
			deceleate = false;
			if (onStop != null)
			{
				onStop();
			}
		}
	}
}
