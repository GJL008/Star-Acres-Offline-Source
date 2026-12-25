using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnowMan2 : CharacterState_DecopartsBase
{
	private SnowMan2 snowman;

	private SnowMan2.RoutineParam param;

	public CharacterState_Decoparts_SnowMan2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnowMan2)
	{
	}

	public override void OnFinished()
	{
		if (snowman != null)
		{
			snowman.Finish();
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		snowman.Finish();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (SnowMan2.RoutineParam)param_;
		snowman = (SnowMan2)decoparts;
		snowman.m_DeltaTime = 0f;
		GotoRunningLinerNoNormalize(param.actionPoint);
		yield return null;
		SetLookDirection(param.actionPoint);
		int term_count = Random.Range(snowman.minTermCount, snowman.maxTermCount);
		int term_playCount = 0;
		while (term_playCount < term_count && !RequestingAbort())
		{
			SetLookDirection(decoparts.GetCenter());
			PlayAnimeAsync(CharaAnime.Pickup);
			yield return null;
			int action_count = Random.Range(snowman.minActionCount, snowman.maxActionCount);
			for (int action_playCount = 0; action_playCount < action_count; action_playCount++)
			{
				if (RequestingAbort())
				{
					break;
				}
				SetLookDirection(decoparts.GetCenter());
				PlayAnimeAsync(CharaAnime.Put);
				yield return null;
			}
			term_playCount++;
			if (snowman.m_IsMelt && term_playCount == term_count - 1)
			{
				snowman.SnowManCreate();
			}
		}
		GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		snowman.Finish();
	}
}
