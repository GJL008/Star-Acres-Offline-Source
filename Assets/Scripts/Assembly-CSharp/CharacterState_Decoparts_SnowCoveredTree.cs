using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnowCoveredTree : CharacterState_DecopartsBase
{
	private SnowCoveredTree snowCoveredTree;

	private SnowCoveredTree.RoutineParam param;

	public CharacterState_Decoparts_SnowCoveredTree(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnowCoveredTree)
	{
	}

	public override void OnFinished()
	{
		if (snowCoveredTree != null)
		{
			snowCoveredTree.Finish();
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		snowCoveredTree.Finish();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (SnowCoveredTree.RoutineParam)param_;
		snowCoveredTree = (SnowCoveredTree)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		KeepGotoNoNormalize(param.middlePoint + basePosition);
		yield return null;
		if (param.rootNumber == 0)
		{
			snowCoveredTree.InstantiateFallParticle(snowCoveredTree.tapActionPoints[3]);
		}
		else if (param.rootNumber == 1)
		{
			snowCoveredTree.InstantiateFallParticle(snowCoveredTree.tapActionPoints[1]);
		}
		KeepGotoNoNormalize(param.exitPoint + basePosition);
		yield return null;
		if (param.rootNumber == 0)
		{
			snowCoveredTree.InstantiateFallParticle(snowCoveredTree.tapActionPoints[4]);
		}
		else if (param.rootNumber == 1)
		{
			snowCoveredTree.InstantiateFallParticle(snowCoveredTree.tapActionPoints[2]);
		}
		snowCoveredTree.Finish();
	}
}
