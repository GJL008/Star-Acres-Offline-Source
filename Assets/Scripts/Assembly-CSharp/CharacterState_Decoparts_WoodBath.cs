using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WoodBath : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private int sitIndex = -1;

	public CharacterState_Decoparts_WoodBath(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WoodBath)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		base.OnFinished();
		((WoodBath)decoparts).Finish(sitIndex);
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		if (decoparts != null)
		{
			((WoodBath)decoparts).Finish(sitIndex);
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		WoodBath.RoutineParam routineParam = (WoodBath.RoutineParam)param_;
		sitIndex = routineParam.index;
		WoodBath pool = (WoodBath)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 stairPosition = decoparts.transform.localPosition + routineParam.stairPoint;
		Vector3 jumpPosition = decoparts.transform.localPosition + routineParam.sitPoint + new Vector3(0f, 0.6f, 0f);
		Vector3 stayPosition = decoparts.transform.localPosition + routineParam.sitPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Vector3 ripplePosition = decoparts.transform.localPosition + routineParam.ripplePoint;
		Vector3 ripplePosition2 = decoparts.transform.localPosition + routineParam.ripplePoint1;
		GameObject rippleeffect = routineParam.ripple;
		playing = true;
		animeManager.SetActiveShadow(false);
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + stairPosition) * 0.5f + Character.JumpVector * 2f, stairPosition);
		Character.DIRECTION EntryDirection = (Character.DIRECTION)(((entryPosition.x < stairPosition.x) ? 1 : 0) | 2);
		character.Direction = EntryDirection;
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Jump2);
		float time = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t = 0f;
		while (animeManager.IsPlaying())
		{
			float a = Mathf.Clamp01(t / time);
			SetPosition(bezier.GetPointAtTime(a));
			t += Time.deltaTime;
			yield return null;
		}
		bezier = new Bezier2(stairPosition, (stairPosition + jumpPosition) * 0.5f + Character.JumpVector * 2f, jumpPosition);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Jump2);
		time = animeManager.GetAnimeLength(CharaAnime.Jump2);
		t = 0f;
		while (animeManager.IsPlaying())
		{
			float a2 = Mathf.Clamp01(t / time);
			SetPosition(bezier.GetPointAtTime(a2));
			t += Time.deltaTime;
			yield return null;
		}
		GameObject ripple = Object.Instantiate(rippleeffect);
		GameObject ripple2 = Object.Instantiate(rippleeffect);
		ripple.SetParent(decoparts.transform);
		ripple2.SetParent(decoparts.transform);
		ripple.transform.position = ripplePosition;
		ripple2.transform.position = ripplePosition2;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		SetPosition(jumpPosition);
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		playing = true;
		Character.DIRECTION SitDirection = Character.DIRECTION.Left;
		SitDirection = (Character.DIRECTION)((sitIndex != 2) ? (((!(entryPosition.x < jumpPosition.x)) ? 1 : 0) | 0) : (((entryPosition.x < jumpPosition.x) ? 1 : 0) | 0));
		character.Direction = SitDirection;
		animeManager.Play(CharaAnime.Sitdown);
		character.transform.position = stayPosition;
		float sitt = 0f;
		float sittime = 30f;
		while (sitt < sittime)
		{
			sitt += Time.deltaTime;
			SetPosition(stayPosition);
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit);
		yield return null;
		if (sitIndex == 2)
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x < jumpPosition.x)) ? 1 : 0) | 0);
		}
		SetPosition(stayPosition + new Vector3(0f, 0.6f, 0f));
		animeManager.Play(CharaAnime.Situp);
		yield return null;
		PlayAnimeAsync(CharaAnime.FarmCare);
		yield return null;
		playing = false;
		yield return null;
		Bezier2 bezier_a = new Bezier2(jumpPosition, (jumpPosition + exitPosition) * 0.5f + Character.JumpVector * 2f, exitPosition);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Jump2);
		float time_a = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t_a = 0f;
		while (animeManager.IsPlaying())
		{
			float a3 = Mathf.Clamp01(t_a / time_a);
			SetPosition(bezier_a.GetPointAtTime(a3));
			t_a += Time.deltaTime;
			yield return null;
		}
		SetPosition(exitPosition);
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			((WoodBath)decoparts).Finish(sitIndex);
		}
		animeManager.SetActiveShadow(true);
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}
}
