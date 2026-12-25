using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_VictoryStand : CharacterState_DecopartsBase
{
	private const int MAX_TOSS_COUNT = 3;

	private const float MAX_TOSS_TIME = 2f;

	private VictoryStand VicStand;

	private VictoryStand.RoutineParam param;

	private bool abort;

	private bool quit;

	private bool playAnime;

	private bool TossHasDone;

	public CharacterState_Decoparts_VictoryStand(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_VictoryStand)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		character.transform.rotation = Quaternion.Euler(Vector3.zero);
		animeManager.SetActiveShadow(true);
		if (VicStand != null)
		{
			VicStand.Release(this, param);
			VicStand.Finish(param);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetRotate(0f);
		return base.OnDecopartsMoving();
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		VicStand.isGetReady(param, true);
		float actionTimer = 0f;
		float limit = VicStand.maxWaitTime;
		while (!VicStand.IsAllGetReadyAction() && !RequestingAbort() && limit > 0f)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 4);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				actionTimer = VicStand.waitActionInterval;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		if (!VicStand.IsAllGetReadyAction())
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
		}
	}

	private IEnumerator _WaitForOthers()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = VicStand.maxWaitTime;
		while (!VicStand.IsAllGetReadyAction() && !RequestingAbort() && limit > 0f)
		{
			float dt = Time.deltaTime;
			limit -= dt;
			actionTimer -= dt;
			if (actionTimer < 0f)
			{
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				actionTimer = VicStand.waitActionInterval * 3f;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
	}

	private void _RevisionZ()
	{
		Vector3 position = GetPosition();
		float num = decoparts.transform.localPosition.z - (float)objManager.EdgeLength();
		if (position.z > num)
		{
			position.z = num - 0.1f;
			SetPosition(position);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (VictoryStand.RoutineParam)_param;
		VicStand = (VictoryStand)decoparts;
		playing = true;
		VicStand.Assign(this, param);
		_RevisionZ();
		if (param.type != VictoryStand.ActionType.Audience)
		{
			Vector3[] route = VicStand.getRoute(param);
			for (int i = 0; i < route.Length; i++)
			{
				KeepGotoNoNormalize(route[i]);
				yield return null;
			}
		}
		KeepGotoNoNormalize(param.actionPoint);
		yield return null;
		if (param.type == VictoryStand.ActionType.Audience)
		{
			RunAsyncAndBlockedResume(_AudienceRoutine());
			yield return null;
			yield break;
		}
		RunAsyncAndBlockedResume(_Wait());
		yield return null;
		RunAsyncAndBlockedResume(_PlayerRoutine());
		yield return null;
	}

	private IEnumerator _AudienceRoutine()
	{
		if (!playAnime && !RequestingAbort() && !quit)
		{
			RunAsyncAndBlockedResume(_WaitForOthers());
			yield return null;
		}
		if (VicStand.IsAllGetReadyAction() && !quit)
		{
			SetLookDirection(VicStand.getFirstPersonPosition());
			while (!playAnime && !RequestingAbort() && !quit)
			{
				yield return null;
			}
			playAnime = false;
			if (VicStand.IsSufficientAudienceNum() && !quit)
			{
				float t = 0f;
				int count = 0;
				while (count < 3 && !RequestingAbort() && !quit)
				{
					while (!playAnime && !RequestingAbort() && !quit)
					{
						yield return null;
					}
					playAnime = false;
					PlayAnimeAsync(CharaAnime.Jump1);
					yield return null;
					if (quit)
					{
						break;
					}
					t = 0f;
					animeManager.PlayLoop(CharaAnime.KeepSwingUpArms);
					while (t < 1.6f && !quit)
					{
						t += Time.deltaTime;
						yield return null;
					}
					PlayAnimeAsync(CharaAnime.SwingDownArms);
					yield return null;
					if (quit)
					{
						break;
					}
					animeManager.Play(CharaAnime.Wait);
					t = 0f;
					while (t < 0.4f && !quit)
					{
						t += Time.deltaTime;
						yield return null;
					}
					count++;
					if (quit)
					{
						break;
					}
				}
			}
		}
		else
		{
			PlayAnimeAsync(CharaAnime.Heartbroken2);
			yield return null;
		}
		_RevisionZ();
		GotoWalkLinerNoNormalize(param.landingPoint);
		VicStand.Release(this, param);
		playing = false;
		yield return null;
	}

	private void _HaltAudienceWaiting()
	{
		CharacterState_Decoparts_VictoryStand[] audience = VicStand.GetAudience();
		CharacterState_Decoparts_VictoryStand[] array = audience;
		foreach (CharacterState_Decoparts_VictoryStand characterState_Decoparts_VictoryStand in array)
		{
			if (characterState_Decoparts_VictoryStand != null)
			{
				characterState_Decoparts_VictoryStand.playAnime = true;
			}
		}
	}

	private void _ForceToQuitAudience()
	{
		CharacterState_Decoparts_VictoryStand[] audience = VicStand.GetAudience();
		CharacterState_Decoparts_VictoryStand[] array = audience;
		foreach (CharacterState_Decoparts_VictoryStand characterState_Decoparts_VictoryStand in array)
		{
			if (characterState_Decoparts_VictoryStand != null)
			{
				characterState_Decoparts_VictoryStand.quit = true;
			}
		}
	}

	private IEnumerator _PlayerRoutine()
	{
		if (!RequestingAbort() && VicStand.IsAllGetReadyAction())
		{
			SetLookDirection(param.landingPoint);
			PlayJumpMotionAsync(param.landingPoint);
			yield return null;
			RunAsyncAndBlockedResume(_MainAction(param.type));
			yield return null;
			VicStand.Release(this, param);
			playing = false;
			_RevisionZ();
			character.LastUseDecopartsTime = GameController.GetNowTime();
			SetLookDirection(param.entryPoint);
			if (param.type == VictoryStand.ActionType.First && TossHasDone)
			{
				SetLookDirection(param.landingPoint);
				PlayJumpMotionAsync(param.landingPoint, 10.8f, 2.6f);
				yield return null;
				character.Direction = (decoparts.IsTurned() ? Character.DIRECTION.Right : Character.DIRECTION.Left);
				PlayAnimeAsync(CharaAnime.Glad);
				yield return null;
			}
			Vector3 EndPos = VicStand.getEndPosition();
			SetLookDirection(EndPos);
			PlayJumpMotionAsync(EndPos, 10.8f, 2.6f);
			yield return null;
		}
		else
		{
			VicStand.Release(this, param);
			playing = false;
			_RevisionZ();
			character.LastUseDecopartsTime = GameController.GetNowTime();
			GotoRunningOrWalkNoNormalizeIfAbort(VicStand.getEndPosition());
			yield return null;
		}
	}

	private IEnumerator _MainAction(VictoryStand.ActionType type)
	{
		int probability = VicStand.ProbabilityGetAngry;
		bool AllSleep = ((VicStand.ProbabilityAllSleeping > Random.Range(0, 100)) ? true : false);
		switch (type)
		{
		case VictoryStand.ActionType.First:
			if (AllSleep)
			{
				RunAsyncAndBlockedResume(_Sleeping());
				yield return null;
				_HaltAudienceWaiting();
			}
			else
			{
				PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
				yield return null;
				character.Direction = ((!decoparts.IsTurned()) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
				PlayAnimeAsync(CharaAnime.DrumNoTool, 3);
				yield return null;
				PlayAnimeAsync(CharaAnime.Turn);
				yield return null;
				character.Direction = (decoparts.IsTurned() ? Character.DIRECTION.Right : Character.DIRECTION.Left);
				PlayAnimeAsync(CharaAnime.FishingSuccessWait);
				for (float t = 0f; t < 0.3f; t += Time.deltaTime)
				{
					yield return null;
				}
				if (VicStand.IsSufficientAudienceNum())
				{
					_HaltAudienceWaiting();
					Vector3 centerPosition = VicStand.getTossPosition();
					SetLookDirection(centerPosition);
					PlayJumpMotionAsync(centerPosition);
					yield return null;
					RunAsyncAndBlockedResume(_TossedAction());
					yield return null;
					TossHasDone = true;
				}
				else
				{
					_HaltAudienceWaiting();
				}
			}
			_ForceToQuitAudience();
			break;
		case VictoryStand.ActionType.Second:
			if (AllSleep)
			{
				RunAsyncAndBlockedResume(_Sleeping());
				yield return null;
			}
			else if (probability < Random.Range(0, 100))
			{
				if (50 < Random.Range(1, 100))
				{
					PlayAnimeAsync(CharaAnime.FarmCare);
					yield return null;
					break;
				}
				int Max_Count = 3;
				for (int count = 0; count < Max_Count; count++)
				{
					PlayAnimeAsync(CharaAnime.Glad);
					yield return null;
				}
			}
			else
			{
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
			}
			break;
		case VictoryStand.ActionType.Third:
			if (!AllSleep)
			{
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
			else
			{
				RunAsyncAndBlockedResume(_Sleeping());
				yield return null;
			}
			break;
		}
	}

	private IEnumerator _Sleeping()
	{
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		PlayAnimeAsync(CharaAnime.Sleeping);
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
	}

	private IEnumerator _TossedAction()
	{
		Vector3 calibratePosition;
		if (!VicStand.IsTurned())
		{
			character.transform.rotation = Quaternion.Euler(0f, 0f, 75f);
			calibratePosition = new Vector3(1.3f, 0.6f, -0.005f);
		}
		else
		{
			character.transform.rotation = Quaternion.Euler(0f, 0f, 110f);
			calibratePosition = new Vector3(1.08f, 1.15f, -0.005f);
		}
		Vector3 basePosition = character.transform.position;
		Vector3 height = Vector3.zero;
		character.transform.position = basePosition + height + calibratePosition;
		animeManager.PlayLoop(CharaAnime.GladPose);
		animeManager.SetActiveShadow(false);
		float t = 0f;
		for (int count = 0; count < 3; count++)
		{
			_HaltAudienceWaiting();
			t = 0f;
			float animeTime = animeManager.GetAnimeLength(CharaAnime.Jump1);
			while (t < animeTime)
			{
				t += Time.deltaTime;
				yield return null;
			}
			t = 0f;
			while (t < 2f)
			{
				height.y = calcHeight(1f, 2.5f, Mathf.Clamp01(t / 2f));
				character.transform.position = basePosition + height + calibratePosition;
				t += Time.deltaTime;
				yield return null;
			}
			t = 0f;
			animeTime = animeManager.GetAnimeLength(CharaAnime.SwingDownArms);
			while (t < animeTime)
			{
				t += Time.deltaTime;
				yield return null;
			}
		}
		character.transform.rotation = Quaternion.Euler(Vector3.zero);
		character.transform.position = basePosition;
		animeManager.SetActiveShadow(true);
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
