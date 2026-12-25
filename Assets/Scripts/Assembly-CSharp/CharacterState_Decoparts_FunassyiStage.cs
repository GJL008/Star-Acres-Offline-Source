using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiStage : CharacterState_DecopartsBase
{
	private FunassyiStage stage;

	private FunassyiStage.RoutineParam param;

	private FunassyiStage.Visitor visitor;

	private FunassyiStage.VisitorAction action;

	private long period;

	private bool quit;

	public CharacterState_Decoparts_FunassyiStage(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiStage)
	{
	}

	public override void OnFinished()
	{
		playing = false;
		if (stage != null)
		{
			stage.ReleaseVisitor(visitor);
		}
		SetNormalizePosition();
		base.OnFinished();
	}

	public void Action(FunassyiStage.VisitorAction action_, long period_ = -1)
	{
		if (period == -1)
		{
			period = GameController.GetAfterTime(0.5f);
		}
		action = action_;
		period = period_;
	}

	private Vector3 _TransformPoint(Vector3 p)
	{
		return stage.TransformPoint(p);
	}

	public void Quit()
	{
		quit = true;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		stage = (FunassyiStage)decoparts;
		param = (FunassyiStage.RoutineParam)param_;
		visitor = stage.AssignVisitor(character, this);
		if (visitor == null)
		{
			PlayAnimeAsync(CharaAnime.Angry);
			yield return null;
			QuitCurrentState();
			yield return null;
		}
		float actionInterval = Random.Range(stage.minVisitorActionInterval, stage.maxVisitorActionInterval);
		playing = true;
		while (!RequestingAbort() && !stage.IsPerformerAbort() && !quit)
		{
			Vector3 target = stage.GetVisitorPosition(visitor);
			if ((target - GetPosition()).sqrMagnitude < 0.001f)
			{
				if (action != FunassyiStage.VisitorAction.None)
				{
					if (GameController.GetNowTime() < period)
					{
						RunAsyncAndBlockedResume(_Action());
						yield return null;
					}
					action = FunassyiStage.VisitorAction.None;
				}
				else if (stage.EntryPerformer)
				{
					stage.PlayCheerSE();
					PlayAnimeAsync(CharaAnime.GladMute2, Random.Range(1, 4));
					yield return null;
					WaitAsync(Random.Range(0.1f, 0.4f));
					yield return null;
				}
				else
				{
					actionInterval -= Time.deltaTime;
					if (stage.NowPerformance && actionInterval < 0f)
					{
						actionInterval = Random.Range(stage.minVisitorActionInterval, stage.maxVisitorActionInterval);
						PlayAnimeAsync(CharaAnime.GladMute2);
						yield return null;
						PlayLoop(CharaAnime.Wait);
					}
				}
				WaitAsync(Random.Range(0.1f, 0.4f), false);
				yield return null;
			}
			else
			{
				GotoRunningLinerNoNormalize(target);
				yield return null;
				SetLookDirection(stage.GetLookPoint());
				animeManager.PlayLoop(CharaAnime.Wait);
			}
		}
		playing = false;
		if (stage.IsPerformerAbort())
		{
			int random = Random.Range(0, 100);
			if (random < 80)
			{
				PlayAnimeAsync(CharaAnime.Heartbroken, 8);
				yield return null;
			}
			else if (random < 90)
			{
				PlayAnimeAsync(CharaAnime.Angry);
				yield return null;
			}
		}
		RunAsyncAndBlockedResume(_Exit());
		yield return null;
	}

	private IEnumerator _Action()
	{
		switch (action)
		{
		case FunassyiStage.VisitorAction.Glad:
			PlayAnimeAsync(CharaAnime.GladMute2, Random.Range(2, 4));
			yield return null;
			break;
		case FunassyiStage.VisitorAction.AngryOrHeartBroken:
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
			break;
		}
		PlayLoop(CharaAnime.Wait);
	}

	private IEnumerator _Exit()
	{
		Vector3 decoBasePosition = decoparts.transform.localPosition;
		Vector2 charaPosition = stage.RevisionTurn(GetPosition() - decoBasePosition);
		Vector2[] d = new Vector2[3]
		{
			new Vector2(0.5f, 1f),
			new Vector2(0.5f, -1f),
			new Vector2(0.5f, 1f)
		};
		float[] t = new float[3] { 0f, 0f, 6f };
		float eps = 0.001f;
		float[,] limit = new float[3, 2]
		{
			{
				0f - eps,
				2.5f + eps
			},
			{
				-6f - eps,
				0f + eps
			},
			{
				-6f - eps,
				-4.5f + eps
			}
		};
		float[,] c = new float[3, 2]
		{
			{ 0.5f, 0f },
			{ -0.5f, 0f },
			{ 0.5f, 6f }
		};
		Vector2 nearExitPoint = Vector3.zero;
		float distance = float.MaxValue;
		for (int i = 0; i < d.Length; i++)
		{
			float x = Vector2.Dot(d[i], charaPosition) + t[i];
			if (!(x < limit[i, 0]) && !(limit[i, 1] < x))
			{
				float y = c[i, 0] * x + c[i, 1];
				Vector2 p = new Vector2(x, y);
				float newDistance = (p - charaPosition).sqrMagnitude;
				if (!(newDistance > distance))
				{
					nearExitPoint = p;
					distance = newDistance;
				}
			}
		}
		Vector3 exitPoint = stage.RevisionTurn(nearExitPoint);
		exitPoint += decoBasePosition;
		exitPoint.z = exitPoint.y - 0.2f;
		GotoRunningOrWalkNoNormalizeIfAbort(exitPoint);
		yield return null;
	}
}
