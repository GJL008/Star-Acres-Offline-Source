using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MortarAndMallet : DecopartsManager
{
	public enum ActionType
	{
		Mortar = 0,
		Mallet = 1
	}

	public class RoutineParam
	{
		public int characterIndex;

		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public ActionType type;
	}

	[SerializeField]
	private bool simultaneousUse = true;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	private ActionType[] types;

	private CharacterState_Decoparts_MortarAndMallet[] charas;

	[SerializeField]
	private GameObject mallet;

	private int used;

	[SerializeField]
	public float waitActionInterval = 0.5f;

	[SerializeField]
	public float maxWaitTime = 10f;

	[SerializeField]
	public int minActionCount = 20;

	[SerializeField]
	public int maxActionCount = 30;

	[SerializeField]
	private List<exSprite> deliverables;

	[SerializeField]
	private float clearDeliverablesSec = 0.2f;

	public void SetMalletActive(bool active)
	{
		mallet.SetActive(active);
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return used == (1 << entryPoints.Length) - 1;
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public void Finish(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		used &= ~(1 << characterIndex);
		charas[characterIndex] = null;
	}

	protected override void Awake()
	{
		base.Awake();
		charas = new CharacterState_Decoparts_MortarAndMallet[entryPoints.Length];
		used = 0;
	}

	public void Assign(CharacterState_Decoparts_MortarAndMallet chara, RoutineParam param)
	{
		charas[param.characterIndex] = chara;
	}

	public void Release(CharacterState_Decoparts_MortarAndMallet chara, RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		if (charas[characterIndex] == chara)
		{
			charas[characterIndex] = null;
		}
	}

	public CharacterState_Decoparts_MortarAndMallet GetPartner(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		return charas[1 - characterIndex];
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0 && !((entryPoints[i] - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				routineParam.characterIndex = i;
				routineParam.type = types[i];
				return CreateParam(CharacterState.Decoparts_MortarAndMallet, routineParam);
			}
		}
		return null;
	}

	public void PlayAnimeMochiReset()
	{
		if (deliverables != null)
		{
			deliverables.ForEach((exSprite s) =>
			{
				StartCoroutine(_PlayAnimeMochiReset(s));
			});
		}
	}

	private IEnumerator _PlayAnimeMochiReset(exSprite sprite)
	{
		GetComponent<Animation>().Stop();
		Color nowColor = sprite.color;
		Color toColor = new Color(1f, 1f, 1f, 0f);
		float nowSec = 0f;
		float endSec = clearDeliverablesSec;
		while (nowSec < endSec)
		{
			nowSec += Time.deltaTime;
			sprite.color = Color.Lerp(nowColor, toColor, nowSec / endSec);
			yield return null;
		}
		sprite.color = toColor;
	}

	public void PlayAnimeMochi0()
	{
		string animation = "MortAndMallet2_Mochi_Set0";
		if (GetComponent<Animation>().GetClip(animation) != null)
		{
			GetComponent<Animation>().Stop();
			GetComponent<Animation>().Play(animation);
		}
	}

	public void PlayAnimeMochi1()
	{
		string animation = "MortAndMallet2_Mochi_Set1";
		if (GetComponent<Animation>().GetClip(animation) != null)
		{
			GetComponent<Animation>().Stop();
			GetComponent<Animation>().Play(animation);
		}
	}

	public void PlayAnimeMochi2()
	{
		string animation = "MortAndMallet2_Mochi_Set2";
		if (GetComponent<Animation>().GetClip(animation) != null)
		{
			GetComponent<Animation>().Stop();
			GetComponent<Animation>().Play(animation);
		}
	}
}
