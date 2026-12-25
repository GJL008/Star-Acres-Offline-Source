using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Funassyi : CharacterStateBase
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

	private Param m_Param;

	public CharacterState_Funassyi(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Funassyi, CharacterStateType.Free)
	{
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
		while (true)
		{
			PlayAnimeAsync(m_Param.charaAnime, Random.Range(5, 15));
			yield return null;
			PlayAnimeAsync(CharaAnime.FunassyiHeadBanging);
			yield return null;
		}
	}
}
