using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_MortarAndMallet : CharacterState_DecopartsBase
{
	private MortarAndMallet mam;

	private MortarAndMallet.RoutineParam param;

	private bool abort;

	private bool quit;

	private bool playAnime;

	public CharacterState_Decoparts_MortarAndMallet(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_MortarAndMallet)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (mam != null)
		{
			if (param.type == MortarAndMallet.ActionType.Mallet)
			{
				mam.SetMalletActive(true);
			}
			mam.Release(this, param);
			mam.Finish(param);
		}
	}

	private CharacterState_Decoparts_MortarAndMallet _GetPartner()
	{
		return mam.GetPartner(param);
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = mam.maxWaitTime;
		while (_GetPartner() == null && !RequestingAbort() && limit > 0f)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 1);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				actionTimer = mam.waitActionInterval;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		if (_GetPartner() == null)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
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
		param = (MortarAndMallet.RoutineParam)_param;
		mam = (MortarAndMallet)decoparts;
		playing = true;
		mam.Assign(this, param);
		_RevisionZ();
		if (_GetPartner() == null)
		{
			mam.PlayAnimeMochiReset();
		}
		KeepGotoNoNormalize(param.actionPoint);
		yield return null;
		RunAsyncAndBlockedResume(_Wait());
		yield return null;
		if (!RequestingAbort() && _GetPartner() != null)
		{
			RunAsyncAndBlockedResume(_MainAction(param.type));
			yield return null;
		}
		mam.Release(this, param);
		playing = false;
		_RevisionZ();
		GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		yield return null;
	}

	private void _KickPartnerAnime()
	{
		CharacterState_Decoparts_MortarAndMallet characterState_Decoparts_MortarAndMallet = _GetPartner();
		if (characterState_Decoparts_MortarAndMallet != null)
		{
			characterState_Decoparts_MortarAndMallet.playAnime = true;
		}
	}

	private IEnumerator _MainAction(MortarAndMallet.ActionType type)
	{
		CharacterState_Decoparts_MortarAndMallet partner = null;
		if (type == MortarAndMallet.ActionType.Mallet)
		{
			mam.SetMalletActive(false);
			animeManager.PlayLoop(CharaAnime.Wait);
			while (!playAnime && _GetPartner() != null && !RequestingAbort())
			{
				yield return null;
			}
		}
		if (type == MortarAndMallet.ActionType.Mortar)
		{
			_KickPartnerAnime();
		}
		CharacterAnimeManager.CALLBACK_INFO callback = new CharacterAnimeManager.CALLBACK_INFO(0, _KickPartnerAnime);
		CharacterAnimeManager.CALLBACK_INFO[] callbacks = new CharacterAnimeManager.CALLBACK_INFO[1] { callback };
		SetLookDirection(mam.GetCenter());
		int actionCount = Random.Range(mam.minActionCount, mam.maxActionCount);
		while (true)
		{
			CharacterState_Decoparts_MortarAndMallet characterState_Decoparts_MortarAndMallet;
			partner = (characterState_Decoparts_MortarAndMallet = _GetPartner());
			if (characterState_Decoparts_MortarAndMallet == null || partner.quit)
			{
				break;
			}
			if (RequestingAbort())
			{
				abort = true;
				break;
			}
			if (type == MortarAndMallet.ActionType.Mallet)
			{
				PlayAnimeAsync(CharaAnime.Kine, callbacks);
				yield return null;
				if (actionCount == 4)
				{
					mam.PlayAnimeMochi0();
				}
				if (actionCount == 2)
				{
					mam.PlayAnimeMochi1();
				}
				if (actionCount == 0)
				{
					mam.PlayAnimeMochi2();
				}
				int num;
				actionCount = (num = actionCount - 1);
				if (num < 0)
				{
					quit = true;
					break;
				}
			}
			else
			{
				animeManager.PlayLoop(CharaAnime.Wait);
				while (!playAnime && !RequestingAbort() && _GetPartner() != null)
				{
					yield return null;
				}
				playAnime = false;
				if (!RequestingAbort() && _GetPartner() != null)
				{
					PlayAnimeAsync(CharaAnime.Kone);
					yield return null;
				}
			}
		}
		if (type == MortarAndMallet.ActionType.Mallet)
		{
			mam.SetMalletActive(true);
		}
		if (RequestingAbort() || partner == null || partner.abort)
		{
			PlayAngryOrHeartBrokenAnimeAsync();
			yield return null;
		}
		else if (Random.Range(0, 100) < 60)
		{
			PlayAnimeAsync(CharaAnime.GladMute, 3);
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
	}
}
