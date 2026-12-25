using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_GateNyan : CharacterStateBase
{
	public new class Param
	{
		public ExtendBuildingObject extendBuildingObject;

		public int extendCharacterId;

		public Vector3[] toCheckPoints;

		public Vector3[] workPoints;

		public Vector3[] backCheckPoints;

		public Character.DIRECTION lookDirection;

		public CharaAnime charaAnime;
	}

	private bool m_HasReachedWorkPosition;

	private Param m_Param;

	public CharacterState_GateNyan(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.GateNyan, CharacterStateType.Free)
	{
		RegisterInterrupt(_IsQuit, _GoBack);
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		m_Param = (Param)param_;
		SetPosition(CharacterStateBase.NormalizePosition(GetPosition()));
		List<Vector3> _tmp = new List<Vector3>();
		_tmp.AddRange(m_Param.toCheckPoints);
		_tmp.Add(m_Param.workPoints[m_Param.extendCharacterId]);
		Vector3[] path = _tmp.ToArray();
		for (int i = 0; i < path.Length; i++)
		{
			path[i] = CharacterStateBase.NormalizePosition(path[i]);
		}
		if (!resumed)
		{
			GotoRunningLiner(path, false, false);
			yield return null;
		}
		else
		{
			SetPosition(path[path.Length - 1]);
			WaitAsync(Random.value);
			yield return null;
		}
		switch (m_Param.lookDirection)
		{
		case Character.DIRECTION.Back:
			character.SetBack();
			character.SetLeft();
			break;
		case Character.DIRECTION.BackRight:
			character.SetBack();
			character.SetRight();
			break;
		case Character.DIRECTION.Left:
			character.SetFront();
			character.SetLeft();
			break;
		case Character.DIRECTION.Right:
			character.SetFront();
			character.SetRight();
			break;
		}
		m_HasReachedWorkPosition = true;
		while (true)
		{
			PlayAnimeAsync(m_Param.charaAnime, Random.Range(5, 15));
			yield return null;
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}

	private bool _IsQuit()
	{
		if (m_Param == null || m_Param.extendBuildingObject == null)
		{
			return false;
		}
		return m_HasReachedWorkPosition && m_Param.extendBuildingObject.HasExtended();
	}

	private IEnumerator _GoBack()
	{
		PlayAnimeAsync(CharaAnime.GladMute, 3);
		yield return null;
		Vector3[] path = m_Param.backCheckPoints;
		for (int i = 0; i < path.Length; i++)
		{
			path[i] = CharacterStateBase.NormalizePosition(path[i]);
		}
		GotoRunningLiner(path, false, false);
		yield return null;
		character.Destroy();
	}
}
