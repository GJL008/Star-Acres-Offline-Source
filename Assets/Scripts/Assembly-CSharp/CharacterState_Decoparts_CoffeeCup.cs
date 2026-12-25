using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CoffeeCup : CharacterState_DecopartsBase
{
	private CoffeeCup.RoutineParam param;

	private CoffeeCup coffeecup;

	private Cup cup;

	private bool getoff;

	public bool DoesGetOn { get; private set; }

	public CharacterState_Decoparts_CoffeeCup(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CoffeeCup)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		playing = false;
		_ResetCharaSize();
		if (coffeecup != null)
		{
			coffeecup.Release(param);
		}
		if (cup != null)
		{
			cup.Leave(param);
		}
		RestoreShadow();
	}

	private void _ResetCharaSize()
	{
		character.transform.localScale = Vector3.one;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		DoesGetOn = false;
		coffeecup = (CoffeeCup)decoparts;
		param = coffeecup.Assign(this);
		if (param == null)
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
			QuitCurrentState();
			yield break;
		}
		cup = param.cup;
		playing = true;
		RunAsyncAndBlockedResume(_GetOn());
		yield return null;
		RunAsyncAndBlockedResume(_Sit());
		yield return null;
		if (!RequestingAbort())
		{
			RunAsyncAndBlockedResume(_GetOff());
			yield return null;
			coffeecup.Release(param);
		}
		else
		{
			coffeecup.Release(param);
			_ResetCharaSize();
			PlayJumpMotionToGroundAsync(_GetExitPoint, _GetPositionOnCup, new Vector3(0f, 0.5f, 0f));
			yield return null;
		}
	}

	public void GetOff()
	{
		getoff = true;
	}

	private IEnumerator _GetOn()
	{
		MovePathAsync(coffeecup.GetGetOnPath(param), 0.7f);
		yield return null;
		cup.Enter(param);
		character.transform.localScale = Vector3.one * coffeecup.charaScaleInCup;
		Cup.CharaInfo info = cup.GetCharaInfo(param);
		SetLookDirection(info.position);
		Vector3 p = info.position;
		p = _RevisionToCupCenter(p) + new Vector3(0f, 0.3f, 0f);
		PlayJumpMotionAsync(p, 7.2f, 1.5f);
		yield return null;
		DoesGetOn = true;
	}

	private Vector3 _RevisionToCupCenter(Vector3 p)
	{
		Vector3 vector = cup.GetCupCenter() - p;
		vector.z = 0f;
		p += vector.normalized * 0.2f;
		return p;
	}

	private IEnumerator _Tumble()
	{
		animeManager.Play(CharaAnime.Tumble1);
		WaitForSecond(Random.Range(1f, 2f));
		yield return null;
		PlayAnimeAsync(CharaAnime.Tumble2);
		yield return null;
	}

	private IEnumerator _GetOff()
	{
		MovePath path = coffeecup.GetGetOffPath(param);
		WaitForSecond(Random.Range(0f, 1f));
		yield return null;
		SetLookDirection(path.points[0].position);
		_ResetCharaSize();
		Vector3 p = _RevisionToCupCenter(GetPosition()) + new Vector3(0f, 0.3f, 0f);
		SetPosition(p);
		PlayJumpMotionAsync(path.points[0].position, 7.2f, 1.5f);
		yield return null;
		cup.Leave(param);
		bool tumble = Mathf.Abs(cup.velocity) >= 120f;
		if ((tumble && Util.Percent(70)) || Util.Percent(20))
		{
			RunAsyncAndBlockedResume(_Tumble());
			yield return null;
		}
		if (!RequestingAbort())
		{
			PlayAnimeAsync(CharaAnime.GladMute, Random.Range(3, 5));
			yield return null;
		}
		if (!tumble || Util.Percent(10))
		{
			MovePathAsync(path, 0.7f);
			yield return null;
			yield break;
		}
		MovePath.Point[] points = path.points;
		foreach (MovePath.Point point in points)
		{
			Vector3 to = point.position;
			while (true)
			{
				Vector3 current = GetPosition();
				Vector3 move = to - current;
				float length = move.magnitude;
				if (length < 0.01f)
				{
					break;
				}
				Vector3 next = current + move * Mathf.Min(1f, 1f / length);
				GotoRunningLinerNoNormalize(next);
				yield return null;
				if (Util.Percent(30))
				{
					RunAsyncAndBlockedResume(_Tumble());
					yield return null;
				}
			}
		}
	}

	private IEnumerator _Sit()
	{
		bool handshake = cup.HandshakeEnable;
		bool judgedChangeAnime = false;
		while (!RequestingAbort() && !getoff)
		{
			Cup.CharaInfo info = cup.GetCharaInfo(param);
			Vector3 p = info.position;
			CharaAnime anime = info.anime;
			CharaAnime current = animeManager.CurrentAnime;
			if (handshake && anime == CharaAnime.SitSide_WithoutTail && decoparts.Working)
			{
				if (!judgedChangeAnime)
				{
					if (Random.Range(0, 100) < coffeecup.handShakePersent2)
					{
						current = CharaAnime.SitSide_ShakeHandWithoutTail;
					}
					judgedChangeAnime = true;
				}
				if (current == CharaAnime.SitSide_ShakeHandWithoutTail)
				{
					anime = CharaAnime.SitSide_ShakeHandWithoutTail;
				}
			}
			else
			{
				judgedChangeAnime = false;
			}
			PlayLoop(anime);
			SetPosition(p);
			SetLookDirection(cup.GetCupCenter());
			animeManager.UpdateImage();
			yield return null;
		}
	}

	private Vector3 _GetExitPoint()
	{
		return TransformPoint(Util.GetNearPoint(InverseTransformPoint(GetPosition()), coffeecup.exitPoints));
	}

	private Vector3 _GetPositionOnCup()
	{
		return cup.GetCharaInfo(param).position;
	}
}
