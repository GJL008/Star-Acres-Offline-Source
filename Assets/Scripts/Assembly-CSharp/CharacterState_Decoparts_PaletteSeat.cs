using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PaletteSeat : CharacterState_DecopartsBase
{
	private PaletteSeat paletteSeat;

	private PaletteSeat.RoutineParam routineParam;

	public CharacterState_Decoparts_PaletteSeat(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PaletteSeat)
	{
	}

	public override void OnFinished()
	{
		RestoreShadow();
		character.transform.rotation = Quaternion.Euler(Vector3.zero);
		base.OnFinished();
		if (decoparts != null)
		{
			((PaletteSeat)decoparts).Finish(routineParam.useFlag);
			animeManager.SetActiveShadow(true);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		character.transform.rotation = Quaternion.Euler(Vector3.zero);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		routineParam = (PaletteSeat.RoutineParam)_param;
		paletteSeat = (PaletteSeat)decoparts;
		Vector3 entryPosition = routineParam.entryPoint;
		Vector3 sitPosition = routineParam.actionPoint;
		Vector3 middlePosition = routineParam.middlePoint;
		Vector3 centerPosition = routineParam.centerPoint;
		Vector3 tumblePosition = routineParam.tumblePoint;
		Vector3 slipPosition = routineParam.slipPoint;
		Vector3 exitPosition = routineParam.exitPoint;
		playing = true;
		KeepGotoNoNormalize(entryPosition);
		yield return null;
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(entryPosition.x < sitPosition.x)) ? 1 : 0) | 0);
		character.Direction = sitDirection;
		animeManager.Play(CharaAnime.Sitdown);
		float Maxtime = 0.4f;
		for (float t = 0f; t < Maxtime; t += Time.deltaTime)
		{
			SetPosition(Vector3.Lerp(middlePosition, sitPosition, t / Maxtime));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		animeManager.Play(CharaAnime.Situp);
		for (float time = 0f; time < animeManager.GetAnimeLength(CharaAnime.Situp); time += Time.deltaTime)
		{
			yield return null;
		}
		if (routineParam.useFlag != 1)
		{
			if (Random.Range(0, 99) < 50)
			{
				KeepGotoNoNormalize(tumblePosition);
				yield return null;
				animeManager.Play(CharaAnime.Tumble);
				for (float time2 = 0f; time2 < animeManager.GetAnimeLength(CharaAnime.Tumble); time2 += Time.deltaTime)
				{
					yield return null;
				}
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
			else
			{
				KeepGotoNoNormalize(centerPosition);
				yield return null;
			}
		}
		if (Random.Range(0, 100) < 10 || 2 < paletteSeat.GetMixedColorCount())
		{
			SetLookDirection(exitPosition);
			PlayJumpMotionAsync(exitPosition);
			yield return null;
			GladOrFarmCare();
			yield return null;
			playing = false;
			yield break;
		}
		KeepGotoNoNormalize(slipPosition);
		yield return null;
		animeManager.SetActiveShadow(false);
		int index = Mathf.FloorToInt(Mathf.Log(routineParam.useFlag, 2f));
		RunAsyncAndBlockedResume(SlipMotion(index));
		yield return null;
		animeManager.SetActiveShadow(true);
		animeManager.Play(CharaAnime.Glad);
		for (float t2 = 0f; t2 < animeManager.GetAnimeLength(CharaAnime.Glad); t2 += Time.deltaTime)
		{
			if (RequestingAbort())
			{
				break;
			}
			yield return null;
		}
		playing = false;
		KeepGotoNoNormalize(exitPosition);
		yield return null;
	}

	private IEnumerator SlipMotion(int index)
	{
		Vector3 BaseRotation = character.transform.rotation.eulerAngles;
		Vector3 BasePosition = character.transform.position;
		character.Direction = Character.DIRECTION.Left;
		float SlipAngle = 15f;
		animeManager.PlayLoop(CharaAnime.Sit);
		float timeMax = 0.3f;
		for (float t = 0f; t < timeMax; t += Time.deltaTime)
		{
			character.transform.rotation = Quaternion.Euler(BaseRotation + new Vector3(0f, 0f, 0f - SlipAngle + t / timeMax));
			character.transform.position = BasePosition + new Vector3(-0.5f, -0.5f * t / timeMax, 0f);
			yield return null;
		}
		paletteSeat.SetPaint(index);
		Vector3 height = Vector3.zero;
		for (float t2 = 0f; t2 < timeMax; t2 += Time.deltaTime)
		{
			character.transform.rotation = Quaternion.Euler(BaseRotation + new Vector3(0f, 0f, 0f - SlipAngle + SlipAngle + t2 / timeMax));
			height.y = -0.5f + calcHeight(1f, 0.3f, Mathf.Clamp01(t2 / timeMax));
			character.transform.position = BasePosition + height;
			yield return null;
		}
		for (float t3 = 0f; t3 < timeMax; t3 += Time.deltaTime)
		{
			yield return null;
		}
		character.transform.position = BasePosition;
		character.transform.rotation = Quaternion.Euler(Vector3.zero);
	}

	private float calcHeight(float a, float q, float t)
	{
		if (a <= 0f || q <= 0f)
		{
			return 0f;
		}
		float num = Mathf.Sqrt(q / a);
		float num2 = 2f * num * t;
		return (0f - a) * Mathf.Pow(num2 - num, 2f) + q;
	}
}
