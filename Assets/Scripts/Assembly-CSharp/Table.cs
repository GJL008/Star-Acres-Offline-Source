using System;
using UnityEngine;

public class Table : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3 sitStartPoint;

		public int sitPointIndex;
	}

	[Serializable]
	public class RoutineParam
	{
		public bool teaPourFlag;

		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public Vector3 lookPoint;

		public int index;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Route[] routes;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] sitLookPoints;

	[SerializeField]
	public float sittingTime = 0.6f;

	[SerializeField]
	public float minSitTime = 20f;

	[SerializeField]
	public float maxSitTime = 40f;

	[SerializeField]
	public bool teaPourFlag;

	[SerializeField]
	public GameObject teapotL;

	[SerializeField]
	public GameObject teapotR;

	[SerializeField]
	public GameObject[] teaParents;

	private Vector3 m_teapotDefaultPositionL;

	private Vector3 m_teapotDefaultPositionR;

	private Animation m_TeapotAnimationL;

	private Animation m_TeapotAnimationR;

	private Animation[] m_TeaAnimations = new Animation[4];

	private int busyBit;

	private int allBusy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return busyBit != 0;
	}

	public override bool IsAllBusy()
	{
		return busyBit == allBusy;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << routes[entryPointIndex].sitPointIndex) & busyBit) != 0;
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		allBusy = (1 << sitPoints.Length) - 1;
		if (teaPourFlag)
		{
			m_teapotDefaultPositionL = teapotL.transform.localPosition;
			m_teapotDefaultPositionR = teapotR.transform.localPosition;
			m_TeapotAnimationL = teapotL.GetComponent<Animation>();
			m_TeapotAnimationR = teapotR.GetComponent<Animation>();
			for (int i = 0; i < teaParents.Length; i++)
			{
				m_TeaAnimations[i] = teaParents[i].GetComponent<Animation>();
			}
		}
	}

	public void Finish(RoutineParam param)
	{
		busyBit &= ~(1 << param.index);
		if (teaPourFlag)
		{
			if (m_TeapotAnimationL.isPlaying)
			{
				m_TeapotAnimationL.Stop();
			}
			teapotL.transform.localPosition = m_teapotDefaultPositionL;
			teapotL.transform.localEulerAngles = Vector3.zero;
			if (m_TeapotAnimationR.isPlaying)
			{
				m_TeapotAnimationR.Stop();
			}
			teapotR.transform.localPosition = m_teapotDefaultPositionR;
			teapotR.transform.localEulerAngles = Vector3.zero;
			if (m_TeaAnimations[param.index].isPlaying)
			{
				m_TeaAnimations[param.index].Stop();
			}
			PlayTeaAnimationDefault(param.index);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				Route route = routes[i];
				int num = 1 << route.sitPointIndex;
				if ((busyBit & num) == 0)
				{
					busyBit |= num;
					RoutineParam routineParam = new RoutineParam();
					routineParam.teaPourFlag = teaPourFlag;
					routineParam.entryPoint = TransformPoint(vector2);
					routineParam.sitStartPoint = TransformPoint(route.sitStartPoint);
					routineParam.sitPoint = TransformPoint(sitPoints[route.sitPointIndex]);
					routineParam.lookPoint = TransformPoint(sitLookPoints[route.sitPointIndex]);
					routineParam.index = route.sitPointIndex;
					return CreateParam(CharacterState.Decoparts_Table, routineParam);
				}
			}
		}
		return null;
	}

	public void PlayTeapotBeginAnimationL()
	{
		if (!m_TeapotAnimationL.IsPlaying("L_Teapot_Begin") || !m_TeapotAnimationL.IsPlaying("L_Teapot_Begin___turn"))
		{
			if (!objManager.TurnFlag)
			{
				m_TeapotAnimationL.Play("L_Teapot_Begin___turn");
			}
			else
			{
				m_TeapotAnimationL.Play("L_Teapot_Begin");
			}
		}
	}

	public void PlayTeapotMiddleAnimationL()
	{
		if (!m_TeapotAnimationL.IsPlaying("L_Teapot_Middle") || !m_TeapotAnimationL.IsPlaying("L_Teapot_Middle___turn"))
		{
			if (objManager.TurnFlag)
			{
				m_TeapotAnimationL.Play("L_Teapot_Middle___turn");
			}
			else
			{
				m_TeapotAnimationL.Play("L_Teapot_Middle");
			}
		}
	}

	public void PlayTeapotEndAnimationL()
	{
		if (!m_TeapotAnimationL.IsPlaying("L_Teapot_End") || !m_TeapotAnimationL.IsPlaying("L_Teapot_End___turn"))
		{
			if (objManager.TurnFlag)
			{
				m_TeapotAnimationL.Play("L_Teapot_End___turn");
			}
			else
			{
				m_TeapotAnimationL.Play("L_Teapot_End");
			}
		}
	}

	public void PlayTeapotBeginAnimationR()
	{
		if (!m_TeapotAnimationL.IsPlaying("R_Teapot_Begin") || !m_TeapotAnimationR.IsPlaying("R_Teapot_Begin___turn"))
		{
			if (objManager.TurnFlag)
			{
				m_TeapotAnimationR.Play("R_Teapot_Begin___turn");
			}
			else
			{
				m_TeapotAnimationR.Play("R_Teapot_Begin");
			}
		}
	}

	public void PlayTeapotMiddleAnimationR()
	{
		if (!m_TeapotAnimationL.IsPlaying("R_Teapot_Middle") || !m_TeapotAnimationR.IsPlaying("R_Teapot_Middle___turn"))
		{
			if (objManager.TurnFlag)
			{
				m_TeapotAnimationR.Play("R_Teapot_Middle___turn");
			}
			else
			{
				m_TeapotAnimationR.Play("R_Teapot_Middle");
			}
		}
	}

	public void PlayTeapotEndAnimationR()
	{
		if (!m_TeapotAnimationL.IsPlaying("R_Teapot_End") || !m_TeapotAnimationR.IsPlaying("R_Teapot_End___turn"))
		{
			if (objManager.TurnFlag)
			{
				m_TeapotAnimationR.Play("R_Teapot_End___turn");
			}
			else
			{
				m_TeapotAnimationR.Play("R_Teapot_End");
			}
		}
	}

	public void PlayTeaAnimationBegin(int index)
	{
		if (!m_TeaAnimations[index].IsPlaying("TeaAnimation_Begin" + index))
		{
			if (objManager.TurnFlag)
			{
				m_TeaAnimations[index].Play("TeaAnimation_Begin" + index + "___turn");
			}
			else
			{
				m_TeaAnimations[index].Play("TeaAnimation_Begin" + index);
			}
		}
	}

	public void PlayTeaAnimationDefault(int index)
	{
		if (!m_TeaAnimations[index].IsPlaying("TeaAnimation_Default" + index))
		{
			m_TeaAnimations[index].Play("TeaAnimation_Default" + index);
		}
	}

	public void PlayTeaAnimationEnd(int index)
	{
		if (!m_TeaAnimations[index].IsPlaying("TeaAnimation_End" + index))
		{
			if (objManager.TurnFlag)
			{
				m_TeaAnimations[index].Play("TeaAnimation_End" + index + "___turn");
			}
			else
			{
				m_TeaAnimations[index].Play("TeaAnimation_End" + index);
			}
		}
	}
}
