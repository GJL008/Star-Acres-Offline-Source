using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_MerryGoround : CharacterState_DecopartsBase
{
	private MerryGoround merryGoround;

	private MerryGoround.RoutineParam param;

	private bool getOff;

	private bool getOn;

	public bool DoesGetOn
	{
		get
		{
			return getOn;
		}
	}

	public CharacterState_Decoparts_MerryGoround(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_MerryGoround)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (merryGoround != null)
		{
			merryGoround.Release(this);
		}
		base.OnFinished();
		playing = false;
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetRotate(0f);
		return base.OnDecopartsMoving();
	}

	public MerryGoroundHorse GetHorse()
	{
		return param.horse;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		merryGoround = (MerryGoround)decoparts;
		param = merryGoround.Assign(this);
		if (param != null)
		{
			playing = true;
			animeManager.PlayLoop(CharaAnime.Sit2);
			RunAsyncAndBlockedResume(_GetOn());
			yield return null;
			bool change = false;
			while (!getOff && !RequestingAbort())
			{
				CharaTransform trans = param.horse.GetCharaTransform();
				CharaAnime anime = param.horse.GetCharaAnime();
				CharaAnime current = animeManager.CurrentAnime;
				if (change && anime == CharaAnime.SitSide)
				{
					if (Random.Range(0, 100) < 50)
					{
						anime = CharaAnime.SitSide_ShakeHand;
					}
					change = false;
				}
				if (current != anime && (current != CharaAnime.SitSide_ShakeHand || anime != CharaAnime.SitSide))
				{
					animeManager.PlayLoop(anime);
				}
				if (!change && anime == CharaAnime.SitFront)
				{
					change = true;
				}
				SetTransform(trans);
				animeManager.UpdateImage();
				yield return null;
			}
			RunAsyncAndBlockedResume(_GetOff());
			yield return null;
			if (!RequestingAbort())
			{
				PlayAnimeAsync(CharaAnime.GladMute, Random.Range(2, 5));
				yield return null;
			}
			else
			{
				PlayAngryOrHeartBrokenAnimeAsync();
				yield return null;
			}
			playing = false;
		}
		else
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		yield return null;
	}

	private Vector3 _GetHorsePosition()
	{
		return param.horse.GetCharaTransform().position;
	}

	private IEnumerator _GetOff()
	{
		animeManager.SetActiveShadow(true);
		merryGoround.Release(this);
		Vector3 p = _GetNearExitPoint();
		SetLookDirection(p);
		PlayJumpMotionToGroundAsync(p, _GetHorsePosition, merryGoround.situpOffset, 7.2f, 0.2f);
		yield return null;
	}

	public void GetOff()
	{
		getOff = true;
	}

	private Vector3 _GetNearExitPoint()
	{
		Vector3 p = decoparts.RevisionTurn(param.horse.transform.localPosition);
		Vector3 nearPoint = Util.GetNearPoint(p, merryGoround.exitPoints);
		return TransformPoint(nearPoint);
	}

	private IEnumerator _GetOn()
	{
		MovePathAsync(merryGoround.GetGetOnPath(param.horse));
		yield return null;
		animeManager.SetActiveShadow(false);
		Vector3 p = _GetHorsePosition() + merryGoround.situpOffset;
		SetLookDirection(p);
		PlayJumpMotionAsync(p);
		yield return null;
		getOn = true;
	}
}
